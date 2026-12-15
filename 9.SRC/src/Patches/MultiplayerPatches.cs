using System.Reflection;
using System.Threading.Tasks;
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

    public static void StartLobbyCharacterChangedPostfix(StartRunLobby __instance)
    {
        try
        {
            var beginIfReady = typeof(StartRunLobby).GetMethod("BeginRunForAllPlayersIfAllReady",
                                    BindingFlags.Instance | BindingFlags.NonPublic)
                                ?? throw new MissingMethodException(typeof(StartRunLobby).FullName,
                                    "BeginRunForAllPlayersIfAllReady");
            MultiplayerPolicyService.OnStartCharacterChanged(__instance,
                () => beginIfReady.Invoke(__instance, null));
        }
        catch (Exception ex)
        {
            Plugin.Logger.Error($"[multiplayer] start lobby character-change retry failed: {ex}");
        }
    }

    public static void LoadRunAttemptPostfix(LoadRunLobby __instance, Task __result)
    {
        try
        {
            MultiplayerPolicyService.OnLoadAttemptStarted(__instance, __result);
        }
        catch (Exception ex)
        {
            Plugin.Logger.Error($"[multiplayer] load attempt observation failed: {ex}");
        }
    }

    public static void LoadRunBeganPrefix(LoadRunLobby __instance)
    {
        try
        {
            MultiplayerPolicyService.OnLoadRunBegan(__instance);
        }
        catch (Exception ex)
        {
            Plugin.Logger.Error($"[multiplayer] load begin observation failed: {ex}");
        }
    }

    public static void StartLobbyJoinedPostfix(StartRunLobby __instance)
    {
        MultiplayerPolicyService.PlayerJoined(__instance, __instance.NetService.NetId,
            __instance.Players.Select(static player => player.id));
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

    public static void StartLobbyPeerDisconnectedPostfix(StartRunLobby __instance, ulong playerId,
        NetErrorInfo info)
    {
        MultiplayerPolicyService.PeerLeft(__instance, playerId, "peer-disconnected");
    }

    public static void LoadLobbyJoinedPostfix(LoadRunLobby __instance)
    {
        MultiplayerPolicyService.PlayerJoined(__instance, __instance.NetService.NetId,
            __instance.Players.Select(static player => player.id));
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

    public static void LoadLobbyPeerDisconnectedPostfix(LoadRunLobby __instance, ulong playerId,
        NetErrorInfo info)
    {
        MultiplayerPolicyService.PeerLeft(__instance, playerId, "peer-disconnected");
    }

    public static void RunLobbyPlayerLeftPostfix(RunLobby __instance, PlayerLeftMessage message)
    {
        MultiplayerPolicyService.PeerLeft(__instance, message.playerId, "lobby-player-left");
    }

    public static void RunLobbyPeerDisconnectedPostfix(RunLobby __instance, ulong playerId, NetErrorInfo info)
    {
        MultiplayerPolicyService.PeerLeft(__instance, playerId, "peer-disconnected");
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
