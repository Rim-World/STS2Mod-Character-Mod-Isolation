using System.Collections;
using System.Reflection;
using Godot;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Multiplayer.Connection;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Debug.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Characters;

namespace MPTestProbe;

[ModInitializer(nameof(Init))]
public static class Probe
{
    private static string Role => System.Environment.GetEnvironmentVariable("CMI_MP_ROLE") ?? "host";
    private static ulong PeerId =>
        ulong.TryParse(System.Environment.GetEnvironmentVariable("CMI_MP_ID"), out var id) ? id : 1000;
    private static bool SteamMode => System.Environment.GetEnvironmentVariable("CMI_MP_STEAM") == "1";
    private static int ExpectedPlayers =>
        int.TryParse(System.Environment.GetEnvironmentVariable("CMI_MP_EXPECTED"), out var count) ? count : (SteamMode ? 2 : 3);
    private static NMultiplayerTest? _scene;

    public static void Init()
    {
        GD.Print($"[MPTestProbe] init role={Role}");
        _ = Task.Run(async () =>
        {
            await Task.Delay(TimeSpan.FromSeconds(20));
            Callable.From(ConfigureSettings).CallDeferred();
            await Task.Delay(TimeSpan.FromSeconds(2));
            RunPolicyStateTests();
            await Task.Delay(TimeSpan.FromSeconds(SteamMode ? 10 : 98));
            Callable.From(OpenScene).CallDeferred();
        });
    }

    private static void ConfigureSettings()
    {
        try
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            var cmi = assemblies.FirstOrDefault(a => a.GetName().Name == "CharacterModIsolation")
                      ?? throw new InvalidOperationException("CMI assembly not loaded");
            var ritsu = assemblies.FirstOrDefault(a => a.GetName().Name == "STS2-RitsuLib")
                        ?? throw new InvalidOperationException("RitsuLib assembly not loaded");
            var storeType = ritsu.GetType("STS2RitsuLib.Data.ModDataStore", true)!;
            var store = storeType.GetMethod("For", BindingFlags.Public | BindingFlags.Static)!
                .Invoke(null, new object[] { "CharacterModIsolation" })!;
            var modelType = cmi.GetType("CharacterModIsolation.SettingsModel", true)!;
            var sourceType = cmi.GetType("CharacterModIsolation.IsolationSource", true)!;
            var get = storeType.GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .First(m => m.Name == "Get" && m.IsGenericMethodDefinition)
                .MakeGenericMethod(modelType);
            var model = get.Invoke(store, new object[] { "settings" })!;
            var host = string.Equals(Role, "host", StringComparison.OrdinalIgnoreCase);
            modelType.GetProperty("SchemaVersion")!.SetValue(model, 1);
            modelType.GetProperty("MasterEnabled")!.SetValue(model, true);
            modelType.GetProperty("MultiplayerEnabled")!.SetValue(model, host);
            modelType.GetProperty("Source")!.SetValue(model,
                Enum.ToObject(sourceType, host ? 1 : 0));
            modelType.GetProperty("ManualModIds")!.SetValue(model,
                host ? new List<string> { "PrismaticGemFilter" } : new List<string>());
            modelType.GetProperty("ManualOnlyDetected")!.SetValue(model, false);
            foreach (var name in new[] { "FilterCards", "FilterRelics", "FilterPotions", "FilterEvents",
                         "FilterEncounters", "FilterAncients", "FilterActs" })
                modelType.GetProperty(name)!.SetValue(model, true);
            cmi.GetType("CharacterModIsolation.ModSettings", true)!
                .GetMethod("Invalidate", BindingFlags.NonPublic | BindingFlags.Static)!
                .Invoke(null, null);
            storeType.GetMethod("Save", new[] { typeof(string) })!.Invoke(store, new object[] { "settings" });
            GD.Print($"[MPTestProbe] settings role={Role} host={host}");
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[MPTestProbe] settings failed: {ex}");
        }
    }

    private static async void OpenScene()
    {
        try
        {
            GD.Print($"[MPTestProbe] opening test scene role={Role}");
            _scene = SceneHelper.Instantiate<NMultiplayerTest>("debug/multiplayer_test");
            NGame.Instance.RootSceneContainer.SetCurrentScene(_scene);
            _ = NGame.Instance.Transition.FadeIn();
            await Task.Delay(2000);
            if (string.Equals(Role, "host", StringComparison.OrdinalIgnoreCase))
            {
                await StartHost(_scene, SteamMode);
                SetCharacter(_scene, ModelDb.Character<Ironclad>());
                for (var i = 0; i < 120 && LobbyPlayerCount() < ExpectedPlayers; i++)
                    await Task.Delay(1000);
                GD.Print($"[MPTestProbe] host lobby players={LobbyPlayerCount()} expected={ExpectedPlayers}");
                if (LobbyPlayerCount() < ExpectedPlayers)
                {
                    GD.PrintErr($"[MPTestProbe] host did not see {ExpectedPlayers} players");
                    NGame.Instance.GetTree().Quit(1);
                    return;
                }
                await Task.Delay(3000);
                PressReady(_scene);
            }
            else
            {
                await JoinHost(_scene);
                SetCharacter(_scene,
                    string.Equals(Role, "client2", StringComparison.OrdinalIgnoreCase)
                        ? ModelDb.Character<Defect>()
                        : ModelDb.Character<Silent>());
                await Task.Delay(3000);
                PressReady(_scene);

                if (string.Equals(Role, "leaver", StringComparison.OrdinalIgnoreCase))
                {
                    await Task.Delay(1000);
                    GD.Print($"[MPTestProbe] leaver blocking main loop id={PeerId}");
                    Thread.Sleep(20000);
                    GD.Print($"[MPTestProbe] leaver quitting id={PeerId}");
                    NGame.Instance.GetTree().Quit();
                }
            }
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[MPTestProbe] scene failed: {ex}");
        }
    }

    private static async Task StartHost(NMultiplayerTest scene, bool steam)
    {
        var method = typeof(NMultiplayerTest).GetMethod("StartHost", BindingFlags.NonPublic | BindingFlags.Instance)!;
        var task = (Task<bool>)method.Invoke(scene, new object[] { steam })!;
        var ok = await task;
        GD.Print($"[MPTestProbe] host started steam={steam} ok={ok}");
        if (ok && steam)
        {
            try
            {
                var lobby = GetLobby(scene);
                var net = lobby?.GetType().GetProperty("NetService")?.GetValue(lobby);
                var raw = net?.GetType().GetMethod("GetRawLobbyIdentifier")?.Invoke(net, null);
                GD.Print($"[MPTestProbe] steam-lobby={raw}");
            }
            catch (Exception ex)
            {
                GD.PrintErr($"[MPTestProbe] steam-lobby failed: {ex}");
            }
        }
    }


    private static void RunPolicyStateTests()
    {
        try
        {
            var cmi = AppDomain.CurrentDomain.GetAssemblies()
                .FirstOrDefault(assembly => assembly.GetName().Name == "CharacterModIsolation")
                ?? throw new InvalidOperationException("CMI assembly not loaded");
            var service = cmi.GetType("CharacterModIsolation.MultiplayerPolicyService", true)!;
            var policyType = cmi.GetType("CharacterModIsolation.RunPolicy", true)!;
            var playerType = cmi.GetType("CharacterModIsolation.PlayerPolicy", true)!;
            var ackType = service.GetNestedType("Ack", BindingFlags.NonPublic)
                ?? throw new InvalidOperationException("Ack type missing");
            var shouldHandle = service.GetMethod("ShouldHandlePeerLeft",
                BindingFlags.NonPublic | BindingFlags.Static)
                ?? throw new InvalidOperationException("ShouldHandlePeerLeft missing");
            bool Handle(string kind, bool waiting, bool inPolicy) =>
                (bool)shouldHandle.Invoke(null, new object[] { kind, waiting, inPolicy })!;
            GD.Print($"[MPTestProbe] policy-state guard start-acked={Handle("start", false, true)} " +
                     $"rejoin-third={Handle("rejoin", false, true)} load-third={Handle("load", false, true)} " +
                     $"rejoin-waiting={Handle("rejoin", true, true)}");
            if (!Handle("start", false, true) || Handle("rejoin", false, true) ||
                Handle("load", false, true) || !Handle("rejoin", true, true))
                throw new InvalidOperationException("PeerLeft kind guard is wrong");

            var merge = service.GetMethod("MergeSupersededHashes",
                BindingFlags.NonPublic | BindingFlags.Static)
                ?? throw new InvalidOperationException("MergeSupersededHashes missing");
            var chain = new HashSet<string>(StringComparer.Ordinal) { "policy-0" };
            foreach (var next in new[] { "policy-1", "policy-2" })
                chain = (HashSet<string>)merge.Invoke(null, new object[] { chain, next })!;
            GD.Print($"[MPTestProbe] policy-state hash-chain=[{string.Join(",", chain)}]");
            if (!chain.SetEquals(new[] { "policy-0", "policy-1", "policy-2" }))
                throw new InvalidOperationException("superseded hash accumulation lost an old hash");

            object NewPolicy(string hash, params ulong[] peers)
            {
                var policy = Activator.CreateInstance(policyType, true)!;
                var players = Array.CreateInstance(playerType, peers.Length);
                for (var i = 0; i < peers.Length; i++)
                {
                    var player = Activator.CreateInstance(playerType, true)!;
                    playerType.GetProperty("NetId")!.SetValue(player, peers[i]);
                    players.SetValue(player, i);
                }
                policyType.GetProperty("PolicyHash")!.SetValue(policy, hash);
                policyType.GetProperty("Players")!.SetValue(policy, players);
                return policy;
            }

            var lobby = new object();
            SetStatic(service, "_waiting", true);
            SetStatic(service, "_waitKind", "rejoin");
            SetStatic(service, "_waitingLobby", lobby);
            SetStatic(service, "_waitingPolicy", NewPolicy("policy-rejoin", 1000, 1001));
            SetStatic(service, "_waitingPeers", new HashSet<ulong> { 1001 });
            SetStatic(service, "_sentPeers", new HashSet<ulong>());
            SetStatic(service, "_resume", null);
            service.GetMethod("PeerLeft", BindingFlags.Public | BindingFlags.Static)!
                .Invoke(null, new[] { lobby, (object)1000UL, "test-third-party" });
            var rejoinStillWaiting = (bool)GetStatic(service, "_waiting")!;
            var rejoinPeers = (HashSet<ulong>)GetStatic(service, "_waitingPeers")!;
            GD.Print($"[MPTestProbe] policy-state rejoin third-party waiting={rejoinStillWaiting} " +
                     $"peers=[{string.Join(",", rejoinPeers)}]");
            if (!rejoinStillWaiting || !rejoinPeers.SetEquals(new[] { 1001UL }))
                throw new InvalidOperationException("third-party departure canceled the rejoin handshake");
            service.GetMethod("ClearWaitLocked", BindingFlags.NonPublic | BindingFlags.Static)!
                .Invoke(null, null);

            var oldHash = "policy-old-0";
            var oldHash2 = "policy-old-1";
            var newHash = "policy-new";
            SetStatic(service, "_waiting", true);
            SetStatic(service, "_waitKind", "start");
            SetStatic(service, "_waitingLobby", null);
            SetStatic(service, "_waitingPolicy", NewPolicy(newHash, 1001));
            SetStatic(service, "_waitingPeers", new HashSet<ulong> { 1001 });
            SetStatic(service, "_sentPeers", new HashSet<ulong>());
            SetStatic(service, "_resume", null);
            var superseded = (HashSet<string>)GetStatic(service, "_supersededPolicyHashes")!;
            superseded.Clear();
            superseded.Add(oldHash);
            superseded.Add(oldHash2);
            var ack = Activator.CreateInstance(ackType, true)!;
            ackType.GetProperty("Accepted")!.SetValue(ack, true);
            foreach (var old in new[] { oldHash, oldHash2 })
            {
                ackType.GetProperty("PolicyHash")!.SetValue(ack, old);
                service.GetMethod("ApplyAck", BindingFlags.NonPublic | BindingFlags.Static)!
                    .Invoke(null, new[] { ack, (object)1001UL, (object)true });
                var stillWaiting = (bool)GetStatic(service, "_waiting")!;
                GD.Print($"[MPTestProbe] policy-state old-ack {old} ignored waiting={stillWaiting}");
                if (!stillWaiting)
                    throw new InvalidOperationException("old acknowledgement completed the new handshake");
            }

            ackType.GetProperty("PolicyHash")!.SetValue(ack, newHash);
            service.GetMethod("ApplyAck", BindingFlags.NonPublic | BindingFlags.Static)!
                .Invoke(null, new[] { ack, (object)1001UL, (object)true });
            var ackCompleted = !(bool)GetStatic(service, "_waiting")!;
            GD.Print($"[MPTestProbe] policy-state current-ack completed={ackCompleted}");
            if (!ackCompleted)
                throw new InvalidOperationException("current acknowledgement did not complete the handshake");
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[MPTestProbe] policy-state failed: {ex}");
        }
    }

    private static object? GetStatic(Type type, string name) =>
        type.GetField(name, BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null);

    private static void SetStatic(Type type, string name, object? value)
    {
        var field = type.GetField(name, BindingFlags.NonPublic | BindingFlags.Static)
            ?? throw new InvalidOperationException($"static field {name} missing");
        field.SetValue(null, value);
    }

    private static object? GetLobby(NMultiplayerTest scene) =>
        typeof(NMultiplayerTest).GetField("_lobby", BindingFlags.NonPublic | BindingFlags.Instance)
            ?.GetValue(scene);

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
            init = new ENetClientConnectionInitializer(PeerId, "127.0.0.1", 33771);
        }
        var method = typeof(NMultiplayerTest).GetMethod("JoinToHost", BindingFlags.Public | BindingFlags.Instance)!;
        await (Task)method.Invoke(scene, new object[] { init })!;
        GD.Print($"[MPTestProbe] client joined steam={SteamMode} id={PeerId}");
    }

    private static void SetCharacter(NMultiplayerTest scene, CharacterModel character)
    {
        try
        {
            typeof(NMultiplayerTest).GetMethod("OnCharacterChanged", BindingFlags.NonPublic | BindingFlags.Instance)!
                .Invoke(scene, new object[] { character });
            GD.Print($"[MPTestProbe] character role={Role} id={character.Id}");
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[MPTestProbe] character failed: {ex}");
        }
    }

    private static void PressReady(NMultiplayerTest scene)
    {
        try
        {
            GD.Print($"[MPTestProbe] pressing ready role={Role}");
            typeof(NMultiplayerTest).GetMethod("ReadyButtonPressed", BindingFlags.NonPublic | BindingFlags.Instance)!
                .Invoke(scene, null);
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[MPTestProbe] ready failed: {ex}");
        }
    }
}
