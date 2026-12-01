using Blasphemous.ModdingAPI;
using Framework.Managers;
using Framework.Map;
using Gameplay.UI.Others.MenuLogic;

namespace Blasphemous.MapWarp.Components;

/// <summary>
/// Holds the map screen state the mod needs. The widget keeps its active renderer
/// private, so <see cref="Patches.NewMapMenuWidget_Update_TrackSelection_Patch"/>
/// feeds it in through a Harmony field injection.
/// </summary>
internal static class MapScreenProbe
{
    /// <summary>
    /// Gets or sets the map renderer (zoom level) the widget currently draws.
    /// </summary>
    internal static MapRenderer CurrentRenderer { get; set; }

    /// <summary>
    /// Returns the room code of the cell under the map cursor, or an empty string.
    /// </summary>
    internal static string GetSelectedRoomCode()
    {
        CellData cell = GetSelectedCell();
        if (cell == null || cell.ZoneId == null || cell.ZoneId.IsEmpty())
        {
            return string.Empty;
        }

        return cell.ZoneId.GetLevelName();
    }

    /// <summary>
    /// Returns the map cell under the map cursor, or null when the cursor is not on a cell.
    /// </summary>
    internal static CellData GetSelectedCell()
    {
        if (CurrentRenderer == null)
        {
            return null;
        }

        return GetCell(CurrentRenderer.GetCenterCell());
    }

    /// <summary>
    /// Returns the map cell that owns the given cell key, or null.
    /// </summary>
    internal static CellData GetCell(CellKey key)
    {
        if (key == null || Core.NewMapManager == null)
        {
            return null;
        }

        MapData map = Core.NewMapManager.DEBUG_GetCurrentMap();
        if (map == null)
        {
            return null;
        }

        CellData cell;
        return map.CellsByCellKey.TryGetValue(key, out cell) ? cell : null;
    }
}
