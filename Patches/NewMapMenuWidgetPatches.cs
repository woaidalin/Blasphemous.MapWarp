using Blasphemous.MapWarp.Components;
using Framework.Map;
using Gameplay.UI.Others.MenuLogic;
using HarmonyLib;
using System.Collections.Generic;
using UnityEngine;

namespace Blasphemous.MapWarp.Patches;

/// <summary>
/// Lets the map draw every room while it is open, then puts the real exploration
/// state back before anything can be written to the save file.
/// </summary>
[HarmonyPatch(typeof(NewMapMenuWidget), "Initialize")]
internal static class NewMapMenuWidget_Initialize_RevealAllCells_Patch
{
    [HarmonyPrefix]
    private static void Prefix(ref List<CellData> __state)
    {
        __state = MapRevealScope.RevealHiddenCells();
    }

    [HarmonyPostfix]
    private static void Postfix(NewMapMenuWidget __instance, List<CellData> __state)
    {
        MapRevealScope.RestoreHiddenCells(__state);
        MapRevealScope.UpdateCompletionText(__instance);
    }
}

/// <summary>
/// Follows the map cursor: remembers the active renderer so the teleport target can be
/// resolved later, and keeps the room-code label in sync with the selected cell.
/// </summary>
[HarmonyPatch(typeof(NewMapMenuWidget), "Update")]
internal static class NewMapMenuWidget_Update_TrackSelection_Patch
{
    [HarmonyPostfix]
    private static void Postfix(NewMapMenuWidget __instance, MapRenderer ___CurrentRenderer)
    {
        if (__instance.ParentWidget == null || !__instance.ParentWidget.IsActive())
        {
            return;
        }

        MapScreenProbe.CurrentRenderer = ___CurrentRenderer;

        if (__instance.CurrentMapMode != PauseWidget.MapModes.SHOW)
        {
            return;
        }

        RoomCodeLabel.Refresh(__instance, MapScreenProbe.GetSelectedRoomCode());
    }
}

/// <summary>
/// Teleports to the room under the map cursor when the submit key is pressed with
/// Ctrl held. Without Ctrl the vanilla submit behavior (placing map marks) is kept.
/// </summary>
[HarmonyPatch(typeof(NewMapMenuWidget), "SubmitPressed")]
internal static class NewMapMenuWidget_SubmitPressed_Teleport_Patch
{
    [HarmonyPrefix]
    private static bool Prefix(NewMapMenuWidget __instance)
    {
        if (!IsTeleportChordHeld())
        {
            return true;
        }

        if (__instance.CurrentMapMode != PauseWidget.MapModes.SHOW)
        {
            return true;
        }

        return !RoomTeleporter.TryTeleportToSelectedRoom();
    }

    private static bool IsTeleportChordHeld()
    {
        return Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
    }
}
