using Godot;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes;

namespace MultiplayerStateProbe;

[ModInitializer(nameof(Init))]
public static class Probe
{
    public static void Init()
    {
        if (!string.IsNullOrEmpty(System.Environment.GetEnvironmentVariable("CMI_MP_ROLE")))
        {
            EnetScenario.Init();
            return;
        }
        GD.Print("[MPStateProbe] init mode=state");
        _ = Task.Run(async () =>
        {
            var loaded = false;
            for (var attempt = 0; attempt < 120; attempt++)
            {
                if (AppDomain.CurrentDomain.GetAssemblies()
                    .Any(assembly => assembly.GetName().Name == "CharacterModIsolation"))
                {
                    loaded = true;
                    break;
                }
                await Task.Delay(500);
            }
            if (!loaded)
            {
                GD.PrintErr("[MPStateProbe] CharacterModIsolation assembly not loaded; cannot run state cases");
                return;
            }
            await Task.Delay(TimeSpan.FromSeconds(15));
            for (var attempt = 0; attempt < 120; attempt++)
            {
                if (NGame.Instance is not null)
                    break;
                await Task.Delay(500);
            }
            if (NGame.Instance is null)
            {
                GD.PrintErr("[MPStateProbe] NGame.Instance is not available");
                return;
            }
            Callable.From(RunStateEntry).CallDeferred();
        });
    }

    private static void RunStateEntry()
    {
        var code = 1;
        try
        {
            code = StateTests.RunAll();
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[MPStateProbe] state entry exception: {ex}");
        }
        GD.Print($"[MPStateProbe] state process exit_code={code}");
        var game = NGame.Instance;
        if (game is null)
        {
            GD.PrintErr("[MPStateProbe] NGame.Instance is not available for quit");
            return;
        }
        game.GetTree().Quit(code);
    }
}
