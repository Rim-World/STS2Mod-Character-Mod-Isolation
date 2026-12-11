using System.Reflection;
using MegaCrit.Sts2.Core.Multiplayer.Game.Lobby;
using MegaCrit.Sts2.Core.Multiplayer.Messages.Lobby;

namespace CharacterModIsolation.Patches;

internal static class MultiplayerPatches
{
    public static bool StartRunPrefix(StartRunLobby __instance, MethodBase __originalMethod)
    {
        try
        {
            return !MultiplayerPolicyService.GateStart(__instance, __originalMethod);
        }
        catch (Exception ex)
        {
            Plugin.Logger.Error($"[multiplayer] start gate failed, blocking run: {ex}");
            return false;
        }
    }

    public static bool LoadRunPrefix(LoadRunLobby __instance, MethodBase __originalMethod)
    {
        try
        {
            return !MultiplayerPolicyService.GateLoad(__instance, __originalMethod);
        }
        catch (Exception ex)
        {
            Plugin.Logger.Error($"[multiplayer] load gate failed, blocking run: {ex}");
            return false;
        }
    }

    public static void StartLobbyCharacterChangedPostfix()
    {
        MultiplayerPolicyService.InvalidatePending("lobby-character-changed");
    }

    public static bool RejoinPrefix(RunLobby __instance, ClientRejoinRequestMessage message, ulong senderId,
        MethodBase __originalMethod)
    {
        try
        {
            return !MultiplayerPolicyService.GateRejoin(__instance, message, senderId, __originalMethod);
        }
        catch (Exception ex)
        {
            Plugin.Logger.Error($"[multiplayer] rejoin gate failed, blocking peer {senderId}: {ex}");
            return false;
        }
    }
}
