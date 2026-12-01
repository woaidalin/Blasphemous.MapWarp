using Blasphemous.ModdingAPI;
using Gameplay.UI.Others.MenuLogic;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Blasphemous.MapWarp.Components;

/// <summary>
/// Creates and updates the small label that shows the room code on the map screen.
/// The label is cloned from the zone label so it keeps the game font and color.
/// </summary>
internal static class RoomCodeLabel
{
    private const string LabelName = "MapWarp_RoomCode";
    private const float LabelOffsetX = -150f;
    private const float LabelOffsetY = -22f;
    private const float LabelWidth = 120f;
    private const float LabelHeight = 20f;

    private static NewMapMenuWidget _owner;
    private static Text _label;

    /// <summary>
    /// Shows the given room code, creating the label on first use.
    /// </summary>
    internal static void Refresh(NewMapMenuWidget widget, string roomCode)
    {
        if (widget == null)
        {
            return;
        }

        if (_owner != widget || _label == null)
        {
            CreateLabel(widget);
        }

        if (_label == null)
        {
            return;
        }

        string text = roomCode ?? string.Empty;
        if (_label.text != text)
        {
            _label.text = text;
        }
    }

    private static void CreateLabel(NewMapMenuWidget widget)
    {
        _owner = widget;
        _label = null;

        Text source = widget.ZoneText;
        if (source == null)
        {
            ModLog.Warn("MapWarp: map widget has no zone label to clone");
            return;
        }

        Transform parent = source.transform.parent;
        if (parent == null)
        {
            return;
        }

        Transform container = parent.parent != null ? parent.parent : parent;

        Transform existing = container.Find(LabelName);
        if (existing != null)
        {
            _label = existing.GetComponent<Text>();
            if (_label != null)
            {
                return;
            }
        }

        GameObject clone;
        try
        {
            clone = (GameObject)UnityEngine.Object.Instantiate(source.gameObject, container);
        }
        catch (Exception exception)
        {
            ModLog.Error("MapWarp: could not clone the zone label: " + exception.Message);
            return;
        }

        clone.name = LabelName;
        RemoveLocalizationComponents(clone);

        Text label = clone.GetComponent<Text>();
        if (label == null)
        {
            UnityEngine.Object.Destroy(clone);
            ModLog.Error("MapWarp: cloned zone label has no Text component");
            return;
        }

        RectTransform rect = clone.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.anchorMin = new Vector2(1f, 1f);
            rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(LabelOffsetX, LabelOffsetY);
            rect.sizeDelta = new Vector2(LabelWidth, LabelHeight);
        }

        label.text = string.Empty;
        label.fontSize = 16;
        label.alignment = TextAnchor.MiddleCenter;
        label.horizontalOverflow = HorizontalWrapMode.Overflow;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        label.raycastTarget = false;

        clone.SetActive(true);
        _label = label;
    }

    private static void RemoveLocalizationComponents(GameObject target)
    {
        Component[] components = target.GetComponents<Component>();
        foreach (Component component in components)
        {
            if (component == null || component.GetType().Name != "Localize")
            {
                continue;
            }

            UnityEngine.Object.Destroy(component);
        }
    }
}
