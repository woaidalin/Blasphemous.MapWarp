using Framework.Managers;
using Framework.Map;
using Gameplay.UI.Others.MenuLogic;
using System.Collections.Generic;

namespace Blasphemous.MapWarp.Components;

/// <summary>
/// Temporarily marks every map cell as revealed so the map can draw and select
/// rooms the player has not visited yet. The real exploration state is restored
/// right after the widget has captured its cell list, so the save file keeps the
/// player's actual map progress.
/// </summary>
internal static class MapRevealScope
{
    /// <summary>
    /// Reveals every hidden cell of the current map and returns the cells that were changed.
    /// </summary>
    internal static List<CellData> RevealHiddenCells()
    {
        List<CellData> hidden = new List<CellData>();

        MapData map = GetCurrentMap();
        if (map == null)
        {
            return hidden;
        }

        foreach (CellData cell in map.Cells)
        {
            if (cell == null || cell.Revealed)
            {
                continue;
            }

            cell.Revealed = true;
            hidden.Add(cell);
        }

        return hidden;
    }

    /// <summary>
    /// Restores the exploration state captured by <see cref="RevealHiddenCells"/>.
    /// </summary>
    internal static void RestoreHiddenCells(List<CellData> hidden)
    {
        if (hidden == null)
        {
            return;
        }

        foreach (CellData cell in hidden)
        {
            if (cell != null)
            {
                cell.Revealed = false;
            }
        }
    }

    /// <summary>
    /// Recomputes the completion text with the real exploration state, because the
    /// widget calculated it while every cell was temporarily revealed.
    /// </summary>
    internal static void UpdateCompletionText(NewMapMenuWidget widget)
    {
        if (widget == null || widget.PercentText == null || Core.NewMapManager == null)
        {
            return;
        }

        int total = Core.NewMapManager.GetTotalCells();
        if (total <= 0)
        {
            return;
        }

        int unrevealed = Core.NewMapManager.GetUnrevealedCellsForCompletion().Count;
        widget.PercentText.text = ((total - unrevealed) * 100 / total) + "%";
    }

    private static MapData GetCurrentMap()
    {
        if (Core.NewMapManager == null)
        {
            return null;
        }

        return Core.NewMapManager.DEBUG_GetCurrentMap();
    }
}
