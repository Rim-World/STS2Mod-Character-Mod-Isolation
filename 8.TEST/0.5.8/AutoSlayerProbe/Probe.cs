using System.Reflection;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.AutoSlay.Helpers;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect;

namespace AutoSlayerProbe;

[ModInitializer(nameof(Init))]
public static class Probe
{
    public static void Init()
    {
        if (System.Environment.GetEnvironmentVariable("CMI_AUTOSLAY_PROBE") != "1")
            return;

        try
        {
            new Harmony("AutoSlayerProbe").PatchAll(typeof(Probe).Assembly);
            GD.Print("[AutoSlayerProbe] release-gate bypass and Regent selection installed");
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[AutoSlayerProbe] install failed: {ex}");
        }
    }
}

[HarmonyPatch(typeof(NGame), nameof(NGame.IsReleaseGame))]
internal static class ReleaseGatePatch
{
    [HarmonyPrefix]
    private static bool Prefix(ref bool __result)
    {
        __result = false;
        return false;
    }
}

[HarmonyPatch(typeof(NCharacterSelectButton), nameof(NCharacterSelectButton.Select))]
internal static class ForceRegentPatch
{
    private static bool IsRegent(NCharacterSelectButton button) =>
        button.Character?.Id.Entry is "REGENT" or "CHARACTER.REGENT";

    private static bool Prefix(NCharacterSelectButton __instance)
    {
        try
        {
            if (IsRegent(__instance))
                return true;

            var buttons = UiHelper.FindAll<NCharacterSelectButton>(__instance.GetParent());
            foreach (var button in buttons)
            {
                try { button.UnlockIfPossible(); }
                catch (Exception ex) { GD.PrintErr($"[AutoSlayerProbe] unlock failed: {ex.Message}"); }
            }

            var target = buttons.FirstOrDefault(IsRegent);
            if (target is null)
            {
                GD.PrintErr("[AutoSlayerProbe] REGENT button not found; keeping original selection");
                return true;
            }

            GD.Print($"[AutoSlayerProbe] redirect character {__instance.Character?.Id.Entry ?? "random"} -> REGENT");
            target.Select();
            return false;
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[AutoSlayerProbe] force Regent selection failed: {ex}");
            return true;
        }
    }
}

[HarmonyPatch(typeof(NCharacterSelectScreen), "OnSubmenuOpened")]
internal static class ForceRegentOpenedPatch
{
    private static bool IsRegent(NCharacterSelectButton button) =>
        button.Character?.Id.Entry is "REGENT" or "CHARACTER.REGENT";

    [HarmonyPostfix]
    private static void Postfix(NCharacterSelectScreen __instance)
    {
        try
        {
            var buttons = UiHelper.FindAll<NCharacterSelectButton>(__instance);
            foreach (var button in buttons)
            {
                try { button.UnlockIfPossible(); }
                catch (Exception ex) { GD.PrintErr($"[AutoSlayerProbe] unlock failed: {ex.Message}"); }
            }

            var target = buttons.FirstOrDefault(IsRegent);
            if (target is null)
            {
                GD.PrintErr("[AutoSlayerProbe] REGENT button not found after opening character select");
                return;
            }

            if (!target.IsSelected)
            {
                GD.Print("[AutoSlayerProbe] select REGENT after opening character select");
                target.Select();
            }
        }
        catch (Exception ex)
        {
            GD.PrintErr($"[AutoSlayerProbe] after-open selection failed: {ex}");
        }
    }
}
