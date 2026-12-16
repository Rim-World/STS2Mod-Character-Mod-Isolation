using System.Collections;
using System.Reflection;
using HarmonyLib;
using Godot;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.Multiplayer;
using MegaCrit.Sts2.Core.Multiplayer.Connection;
using MegaCrit.Sts2.Core.Multiplayer.Game;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Debug.Multiplayer;
using MegaCrit.Sts2.Core.Runs;

namespace MultiplayerStateProbe;

internal static class EnetScenario
{
    private static string Role => System.Environment.GetEnvironmentVariable("CMI_MP_ROLE") ?? "host";
    private static ulong PeerId =>
        ulong.TryParse(System.Environment.GetEnvironmentVariable("CMI_MP_ID"), out var id) ? id : 1000;
    private static bool SteamMode => System.Environment.GetEnvironmentVariable("CMI_MP_STEAM") == "1";
    private static int ExpectedPlayers =>
        int.TryParse(System.Environment.GetEnvironmentVariable("CMI_MP_EXPECTED"), out var count)
            ? count
            : (SteamMode ? 2 : 3);
    private static int HoldAckMilliseconds =>
        int.TryParse(System.Environment.GetEnvironmentVariable("CMI_MP_HOLD_ACK_MS"), out var hold) ? hold : 0;
    private static int OpenDelaySeconds =>
        int.TryParse(System.Environment.GetEnvironmentVariable("CMI_MP_OPEN_DELAY_SECONDS"), out var delay)
            ? delay
            : (SteamMode ? 10 : 80);
    private static string JoinGateFile => System.Environment.GetEnvironmentVariable("CMI_MP_JOIN_GATE_FILE") ?? string.Empty;
    private static string ReadyGateFile => System.Environment.GetEnvironmentVariable("CMI_MP_READY_GATE_FILE") ?? string.Empty;
    private static string RejoinGateFile => System.Environment.GetEnvironmentVariable("CMI_MP_REJOIN_GATE_FILE") ?? string.Empty;
    private static bool RejoinMode => System.Environment.GetEnvironmentVariable("CMI_MP_REJOIN") == "1";
    private static ushort ConnectPort =>
        ushort.TryParse(System.Environment.GetEnvironmentVariable("CMI_MP_CONNECT_PORT"), out var port)
            ? port
            : (ushort)33771;
    private static NMultiplayerTest? _scene;
    private static INetClientGameService? _rejoinNet;
    private static bool _holdPending = true;

    public static void Init()
    {
        GD.Print($"[MPStateProbe] enet init role={Role} expected={ExpectedPlayers} hold_ack_ms={HoldAckMilliseconds} rejoin={RejoinMode}");
        _ = Task.Run(async () =>
        {
            for (var attempt = 0; attempt < 120; attempt++)
            {
                if (AppDomain.CurrentDomain.GetAssemblies()
                    .Any(assembly => assembly.GetName().Name == "CharacterModIsolation"))
                    break;
                await Task.Delay(500);
            }
            await Task.Delay(TimeSpan.FromSeconds(2));
            InstallAckDelay();
            Callable.From(ConfigureSettings).CallDeferred();
            await Task.Delay(TimeSpan.FromSeconds(2));
            await Task.Delay(TimeSpan.FromSeconds(OpenDelaySeconds));
            if (RejoinMode)
                Callable.From(() => _ = RejoinRunningAsync()).CallDeferred();
            else
                Callable.From(OpenScene).CallDeferred();
        });
        StartQuitFileWatcher();
    }

    private static void StartQuitFileWatcher()
    {
        var path = System.Environment.GetEnvironmentVariable("CMI_MP_QUIT_FILE");
        if (string.IsNullOrWhiteSpace(path))
            return;
        _ = Task.Run(async () =>
        {
            while (!File.Exists(path))
                await Task.Delay(250);
            GD.Print($"[MPStateProbe] quit-file observed role={Role}");
            Callable.From(() => NGame.Instance?.GetTree().Quit(0)).CallDeferred();
        });
    }

    private static void InstallAckDelay()
    {
        if (HoldAckMilliseconds <= 0)
            return;
        try
        {
            var cmi = AppDomain.CurrentDomain.GetAssemblies()
                .First(assembly => assembly.GetName().Name == "CharacterModIsolation");
            var service = cmi.GetType("CharacterModIsolation.MultiplayerPolicyService", true)!;
            var sendAck = service.GetMethod("SendAck", BindingFlags.NonPublic | BindingFlags.Static)
                ?? throw new MissingMethodException(service.FullName, "SendAck");
            var prefix = new HarmonyMethod(typeof(EnetScenario).GetMethod(nameof(MaybeHoldAck),
                BindingFlags.NonPublic | BindingFlags.Static)!);
            new Harmony("MultiplayerStateProbe.ack-delay").Patch(sendAck, prefix: prefix);
            GD.Print($"[MPStateProbe] ack-delay armed role={Role} ms={HoldAckMilliseconds}");
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[MPStateProbe] ack-delay install failed: {ex}");
        }
    }

    private static void MaybeHoldAck()
    {
        if (!_holdPending || HoldAckMilliseconds <= 0)
            return;
        _holdPending = false;
        GD.Print($"[MPStateProbe] ack-delay begin role={Role} ms={HoldAckMilliseconds}");
        Thread.Sleep(HoldAckMilliseconds);
        GD.Print($"[MPStateProbe] ack-delay end role={Role}");
    }

    private static void ConfigureSettings()
    {
        try
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            var cmi = assemblies.FirstOrDefault(assembly => assembly.GetName().Name == "CharacterModIsolation")
                      ?? throw new InvalidOperationException("CMI assembly not loaded");
            var ritsu = assemblies.FirstOrDefault(assembly => assembly.GetName().Name == "STS2-RitsuLib")
                        ?? throw new InvalidOperationException("RitsuLib assembly not loaded");
            var storeType = ritsu.GetType("STS2RitsuLib.Data.ModDataStore", true)!;
            var store = storeType.GetMethod("For", BindingFlags.Public | BindingFlags.Static)!
                .Invoke(null, new object[] { "CharacterModIsolation" })!;
            var modelType = cmi.GetType("CharacterModIsolation.SettingsModel", true)!;
            var sourceType = cmi.GetType("CharacterModIsolation.IsolationSource", true)!;
            var get = storeType.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .First(method => method.Name == "Get" && method.IsGenericMethodDefinition)
                .MakeGenericMethod(modelType);
            var model = get.Invoke(store, new object[] { "settings" })!;
            var host = string.Equals(Role, "host", StringComparison.OrdinalIgnoreCase);
            modelType.GetProperty("SchemaVersion")!.SetValue(model, 1);
            modelType.GetProperty("MasterEnabled")!.SetValue(model, true);
            modelType.GetProperty("MultiplayerEnabled")!.SetValue(model, host);
            modelType.GetProperty("Source")!.SetValue(model, Enum.ToObject(sourceType, host ? 1 : 0));
            modelType.GetProperty("ManualModIds")!.SetValue(model,
                host ? new List<string> { "PrismaticGemFilter" } : new List<string>());
            modelType.GetProperty("ManualOnlyDetected")!.SetValue(model, false);
            foreach (var name in new[]
                     {
                         "FilterCards", "FilterRelics", "FilterPotions", "FilterEvents", "FilterEncounters",
                         "FilterAncients", "FilterActs",
                     })
                modelType.GetProperty(name)!.SetValue(model, true);
            cmi.GetType("CharacterModIsolation.ModSettings", true)!
                .GetMethod("Invalidate", BindingFlags.NonPublic | BindingFlags.Static)!
                .Invoke(null, null);
            storeType.GetMethod("Save", new[] { typeof(string) })!.Invoke(store, new object[] { "settings" });
            GD.Print($"[MPStateProbe] settings role={Role} host={host}");
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[MPStateProbe] settings failed: {ex}");
        }
    }

    private static async void OpenScene()
    {
        try
        {
            GD.Print($"[MPStateProbe] opening test scene role={Role}");
            var game = NGame.Instance ?? throw new InvalidOperationException("NGame.Instance is not available");
            _scene = SceneHelper.Instantiate<NMultiplayerTest>("debug/multiplayer_test");
            game.RootSceneContainer.SetCurrentScene(_scene);
            _ = game.Transition.FadeIn();
            await Task.Delay(2000);
            if (string.Equals(Role, "host", StringComparison.OrdinalIgnoreCase))
            {
                await StartHost(_scene, SteamMode);
                SetCharacter(_scene, ModelDb.Character<Ironclad>());
                for (var index = 0; index < 120 && LobbyPlayerCount() < ExpectedPlayers; index++)
                    await Task.Delay(1000);
                GD.Print($"[MPStateProbe] host lobby players={LobbyPlayerCount()} expected={ExpectedPlayers}");
                if (LobbyPlayerCount() < ExpectedPlayers)
                {
                    GD.PrintErr($"[MPStateProbe] host did not see {ExpectedPlayers} players");
                    NGame.Instance.GetTree().Quit(1);
                    return;
                }
                await Task.Delay(3000);
                WatchHostDisconnects(_scene);
                PressReady(_scene);
                _ = Task.Run(WatchRunReady);
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(JoinGateFile))
                {
                    GD.Print($"[MPStateProbe] waiting for join gate role={Role}");
                    while (!File.Exists(JoinGateFile))
                        await Task.Delay(100);
                    GD.Print($"[MPStateProbe] join gate observed role={Role}");
                }
                await JoinHost(_scene);
                WatchClientDisconnects(_scene);
                SetCharacter(_scene,
                    string.Equals(Role, "client2", StringComparison.OrdinalIgnoreCase)
                        ? ModelDb.Character<Defect>()
                        : ModelDb.Character<Silent>());
                await Task.Delay(3000);
                if (!string.IsNullOrWhiteSpace(ReadyGateFile) &&
                    !string.Equals(Role, "host", StringComparison.OrdinalIgnoreCase))
                {
                    GD.Print($"[MPStateProbe] waiting for ready gate role={Role}");
                    while (!File.Exists(ReadyGateFile))
                        await Task.Delay(100);
                    GD.Print($"[MPStateProbe] ready gate observed role={Role}");
                }
                PressReady(_scene);
            }
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[MPStateProbe] scene failed: {ex}");
        }
    }

    private static async Task StartHost(NMultiplayerTest scene, bool steam)
    {
        var method = typeof(NMultiplayerTest).GetMethod("StartHost", BindingFlags.NonPublic | BindingFlags.Instance)!;
        var task = (Task<bool>)method.Invoke(scene, new object[] { steam })!;
        var ok = await task;
        GD.Print($"[MPStateProbe] host started steam={steam} ok={ok}");
    }

    private static async Task JoinHost(NMultiplayerTest scene)
    {
        IClientConnectionInitializer init;
        if (SteamMode)
        {
            var raw = System.Environment.GetEnvironmentVariable("CMI_MP_LOBBY")
                      ?? throw new InvalidOperationException("CMI_MP_LOBBY is required for Steam");
            init = SteamClientConnectionInitializer.FromLobby(ulong.Parse(raw));
        }
        else
        {
            init = new ENetClientConnectionInitializer(PeerId, "127.0.0.1", ConnectPort);
        }
        var method = typeof(NMultiplayerTest).GetMethod("JoinToHost", BindingFlags.Public | BindingFlags.Instance)!;
        await (Task)method.Invoke(scene, new object[] { init })!;
        GD.Print($"[MPStateProbe] client joined steam={SteamMode} id={PeerId}");
    }

    private static async Task RejoinRunningAsync()
    {
#if CMI_PROBE_111
        await Task.Yield();
        GD.PrintErr("[MPStateProbe] rejoin scenario skipped: the 0.115 JoinFlow API is not present in 0.111.1");
#else
        try
        {
            if (!string.IsNullOrWhiteSpace(RejoinGateFile))
            {
                GD.Print($"[MPStateProbe] waiting for rejoin gate id={PeerId}");
                while (!File.Exists(RejoinGateFile))
                    await Task.Delay(100);
                GD.Print($"[MPStateProbe] rejoin gate observed id={PeerId}");
            }
            await Task.Delay(500);
            var net = new NetClientGameService(PeerVersionInfo.LocalDefault());
            net.ConnectedToHost += () =>
            {
                try
                {
                    ObserveRitsuSidecar(net);
                }
                catch (Exception ex)
                {
                    GD.PrintErr($"[MPStateProbe] sidecar observe after connect failed: {ex}");
                }
            };
            var joinFlow = new JoinFlow(net, new ENetClientConnectionInitializer(PeerId, "127.0.0.1", ConnectPort));
            _rejoinNet = net;
            var game = NGame.Instance ?? throw new InvalidOperationException("NGame.Instance is not available");
            var result = await joinFlow.Begin(game.GetTree());
            GD.Print($"[MPStateProbe] rejoin result state={result.sessionState} has-response={result.rejoinResponse.HasValue}");
            if (result.rejoinResponse is { } response)
            {
                GD.Print($"[MPStateProbe] rejoin success id={PeerId} players={response.serializableRun.Players.Count} " +
                         $"game-mode={result.gameMode}");
            }
            else
            {
                GD.PrintErr($"[MPStateProbe] rejoin missing response state={result.sessionState}");
            }
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[MPStateProbe] rejoin failed id={PeerId}: {ex}");
        }
#endif
    }

    private static void ObserveRitsuSidecar(INetClientGameService net)
    {
        var type = AppDomain.CurrentDomain.GetAssemblies()
            .Select(assembly => assembly.GetType("STS2RitsuLib.Networking.Sidecar.RitsuLibSidecarSessionManager"))
            .FirstOrDefault(candidate => candidate is not null)
            ?? throw new TypeLoadException("RitsuLibSidecarSessionManager is not loaded");
        var observe = type.GetMethod("ObserveNetService", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
            ?? throw new MissingMethodException(type.FullName, "ObserveNetService");
        observe.Invoke(null, new object?[] { net });
        GD.Print("[MPStateProbe] rejoiner registered its client net service with RitsuLib sidecar");
    }

    private static void SetCharacter(NMultiplayerTest scene, CharacterModel character)
    {
        try
        {
            typeof(NMultiplayerTest).GetMethod("OnCharacterChanged", BindingFlags.NonPublic | BindingFlags.Instance)!
                .Invoke(scene, new object[] { character });
            GD.Print($"[MPStateProbe] character role={Role} id={character.Id}");
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[MPStateProbe] character failed: {ex}");
        }
    }

    private static void PressReady(NMultiplayerTest scene)
    {
        try
        {
            GD.Print($"[MPStateProbe] pressing ready role={Role}");
            typeof(NMultiplayerTest).GetMethod("ReadyButtonPressed", BindingFlags.NonPublic | BindingFlags.Instance)!
                .Invoke(scene, null);
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[MPStateProbe] ready failed: {ex}");
        }
    }

    private static object? GetLobby(NMultiplayerTest scene) =>
        typeof(NMultiplayerTest).GetField("_lobby", BindingFlags.NonPublic | BindingFlags.Instance)
            ?.GetValue(scene);

    private static void WatchHostDisconnects(NMultiplayerTest scene)
    {
        try
        {
            var lobby = GetLobby(scene);
            if (lobby?.GetType().GetProperty("NetService")?.GetValue(lobby) is not INetHostGameService net)
                return;
            net.ClientDisconnected += (peer, info) =>
                GD.Print($"[MPStateProbe] host observed client-disconnected peer={peer} reason={info.GetReason()}");
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[MPStateProbe] host disconnect observer failed: {ex}");
        }
    }

    private static void WatchClientDisconnects(NMultiplayerTest scene)
    {
        try
        {
            var lobby = GetLobby(scene);
            if (lobby?.GetType().GetProperty("NetService")?.GetValue(lobby) is not INetGameService net)
                return;
            net.Disconnected += info =>
                GD.Print($"[MPStateProbe] client observed disconnected reason={info.GetReason()} self={info.SelfInitiated}");
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[MPStateProbe] client disconnect observer failed: {ex}");
        }
    }

    private static async Task WatchRunReady()
    {
        for (var attempt = 0; attempt < 120; attempt++)
        {
            try
            {
                var state = RunManager.Instance?.DebugOnlyGetState();
                if (state?.CurrentRoom is { } room)
                {
                    GD.Print($"[MPStateProbe] host run-ready room={room.GetType().Name} floor={state.ActFloor}");
                    return;
                }
            }
            catch (Exception ex)
            {
                GD.PrintErr($"[MPStateProbe] run-ready observer failed: {ex.Message}");
                return;
            }
            await Task.Delay(500);
        }
        GD.PrintErr("[MPStateProbe] host run-ready timeout");
    }

    private static int LobbyPlayerCount()
    {
        try
        {
            var lobby = GetLobby(_scene!);
            var players = lobby?.GetType().GetProperty("Players")?.GetValue(lobby);
            return players is ICollection collection ? collection.Count : 0;
        }
        catch
        {
            return 0;
        }
    }
}
