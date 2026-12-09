using System;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace RemoteTech;

// A FloatMenuOption that shows a tooltip when hovered over.
public class FloatMenuOptionWithTooltip(
    string label,
    Action action,
    TipSignal tooltip = new(),
    MenuOptionPriority priority = MenuOptionPriority.Default,
    Action<Rect> mouseoverGuiAction = null,
    Thing revalidateClickTarget = null,
    float extraPartWidth = 0,
    Func<Rect, bool> extraPartOnGUI = null,
    WorldObject revalidateWorldClickTarget = null)
    : FloatMenuOption(label,
        action,
        priority,
        mouseoverGuiAction,
        revalidateClickTarget,
        extraPartWidth,
        extraPartOnGUI,
        revalidateWorldClickTarget)
{
    private readonly TipSignal Tooltip = tooltip;

    public override bool DoGUI(Rect rect, bool colonistOrdering, FloatMenu floatMenu)
    {
        var result = base.DoGUI(rect, colonistOrdering, floatMenu);
        if (!Tooltip.text.NullOrEmpty() || Tooltip.textGetter != null)
        {
            TooltipHandler.TipRegion(rect, Tooltip);
        }

        return result;
    }
}