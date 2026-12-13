using System;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes.Screens.MainMenu;

namespace QuitProbe;

[ModInitializer(nameof(Initialize))]
public static class Probe
{
    public static void Initialize()
    {
        Log.Info("[QuitProbe] loaded");
        try
        {
            new Harmony("QuitProbe").PatchAll(typeof(Probe).Assembly);
            Log.Info("[QuitProbe] harmony installed");
        }
        catch (Exception ex)
        {
            Log.Error($"[QuitProbe] harmony failed: {ex}");
        }
    }
}

[HarmonyPatch(typeof(NMainMenu), nameof(NMainMenu._Ready))]
internal static class MainMenuReadyPatch
{
    private static bool _scheduled;

    [HarmonyPostfix]
    private static void Postfix(NMainMenu __instance)
    {
        if (_scheduled)
            return;
        _scheduled = true;
        try
        {
            var tree = __instance.GetTree();
            var timer = tree.CreateTimer(2.5);
            timer.Timeout += () =>
            {
                Log.Info("[QuitProbe] calling quit");
                tree.Quit();
            };
            Log.Info("[QuitProbe] quit scheduled");
        }
        catch (Exception ex)
        {
            Log.Error($"[QuitProbe] schedule failed: {ex}");
        }
    }
}
