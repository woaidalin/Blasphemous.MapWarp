using Blasphemous.ModdingAPI;
using Framework.Managers;
using Framework.Map;
using Gameplay.UI;
using Gameplay.UI.Others.MenuLogic;
using System.Collections.Generic;

namespace Blasphemous.MapWarp.Components;

/// <summary>
/// Moves the player to the room the map cursor points at.
/// </summary>
internal static class RoomTeleporter
{
    /// <summary>
    /// Teleports to the room under the map cursor. Returns false when nothing was changed,
    /// so the caller can fall back to the vanilla submit behavior.
    /// </summary>
    internal static bool TryTeleportToSelectedRoom()
    {
        string roomCode = MapScreenProbe.GetSelectedRoomCode();
        if (string.IsNullOrEmpty(roomCode))
        {
            return false;
        }

        return TryTeleportToRoom(roomCode);
    }

    private static bool TryTeleportToRoom(string roomCode)
    {
        LevelManager levelManager = Core.LevelManager;
        if (levelManager == null || levelManager.currentLevel == null)
        {
            return false;
        }

        if (levelManager.InsideChangeLevel)
        {
            ModLog.Warn("MapWarp: a level change is already running, ignoring teleport to " + roomCode);
            return false;
        }

        if (!IsRoomAvailable(levelManager, roomCode))
        {
            ModLog.Warn("MapWarp: room " + roomCode + " is not part of the current build, ignoring teleport");
            return false;
        }

        bool sameRoom = roomCode.Equals(levelManager.currentLevel.LevelName);

        Core.SpawnManager.PrepareForSpawnFromEditor();
        if (UIController.instance != null)
        {
            UIController.instance.HidePauseMenu();
        }

        levelManager.ChangeLevel(roomCode, startFromEditor: false, useFade: true, forceDeactivate: sameRoom);

        ModLog.Info("MapWarp: teleported to room " + roomCode);
        return true;
    }

    private static bool IsRoomAvailable(LevelManager levelManager, string roomCode)
    {
        List<string> levelNames = levelManager.DEBUG_GetAllLevelsName();
        return levelNames != null && levelNames.Contains(roomCode);
    }
}
