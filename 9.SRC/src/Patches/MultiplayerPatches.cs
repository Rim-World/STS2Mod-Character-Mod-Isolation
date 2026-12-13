using System.Reflection;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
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

    public static void StartLobbyReadyPrefix(bool ready)
    {
        if (!ready)
            MultiplayerPolicyService.InvalidatePending("lobby-ready-cancelled");
    }

    public static void StartLobbyReadyMessagePrefix(LobbyPlayerSetReadyMessage message)
    {
        if (!message.ready)
            MultiplayerPolicyService.InvalidatePending("lobby-ready-cancelled");
    }

    public static void StartLobbyPlayerLeftPostfix(PlayerLeftMessage message)
    {
        MultiplayerPolicyService.PeerLeft(message.playerId, "lobby-player-left");
    }

    public static void StartLobbyPeerDisconnectedPostfix(ulong playerId, NetErrorInfo info)
    {
        MultiplayerPolicyService.PeerLeft(playerId, "peer-disconnected");
    }

    public static void LoadLobbyReadyPrefix(bool ready)
    {
        if (!ready)
            MultiplayerPolicyService.InvalidatePending("lobby-ready-cancelled");
    }

    public static void LoadLobbyReadyMessagePrefix(LobbyPlayerSetReadyMessage message)
    {
        if (!message.ready)
            MultiplayerPolicyService.InvalidatePending("lobby-ready-cancelled");
    }

    public static void LoadLobbyPlayerLeftPostfix(PlayerLeftMessage message)
    {
        MultiplayerPolicyService.PeerLeft(message.playerId, "lobby-player-left");
    }

    public static void LoadLobbyPeerDisconnectedPostfix(ulong playerId, NetErrorInfo info)
    {
        MultiplayerPolicyService.PeerLeft(playerId, "peer-disconnected");
    }

    public static void RunLobbyPlayerLeftPostfix(PlayerLeftMessage message)
    {
        MultiplayerPolicyService.PeerLeft(message.playerId, "lobby-player-left");
    }

    public static void RunLobbyPeerDisconnectedPostfix(ulong playerId, NetErrorInfo info)
    {
        MultiplayerPolicyService.PeerLeft(playerId, "peer-disconnected");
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
