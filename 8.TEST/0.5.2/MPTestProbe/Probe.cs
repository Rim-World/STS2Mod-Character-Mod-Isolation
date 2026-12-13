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
    private static NMultiplayerTest? _scene;

    public static void Init()
    {
        GD.Print($"[MPTestProbe] init role={Role}");
        _ = Task.Run(async () =>
        {
            await Task.Delay(TimeSpan.FromSeconds(20));
            Callable.From(ConfigureSettings).CallDeferred();
            await Task.Delay(TimeSpan.FromSeconds(100));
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
                await StartHost(_scene);
                SetCharacter(_scene, ModelDb.Character<Ironclad>());
                await Task.Delay(65000);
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
                    await Task.Delay(20000);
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

    private static async Task StartHost(NMultiplayerTest scene)
    {
        var method = typeof(NMultiplayerTest).GetMethod("StartHost", BindingFlags.NonPublic | BindingFlags.Instance)!;
        var task = (Task<bool>)method.Invoke(scene, new object[] { false })!;
        var ok = await task;
        GD.Print($"[MPTestProbe] host started ok={ok}");
    }

    private static async Task JoinHost(NMultiplayerTest scene)
    {
        var init = new ENetClientConnectionInitializer(PeerId, "127.0.0.1", 33771);
        var method = typeof(NMultiplayerTest).GetMethod("JoinToHost", BindingFlags.Public | BindingFlags.Instance)!;
        await (Task)method.Invoke(scene, new object[] { init })!;
        GD.Print($"[MPTestProbe] client joined id={PeerId}");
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
