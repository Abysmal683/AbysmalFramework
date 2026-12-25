using UnityEngine;
using Verse;

namespace Abysmal.Framework.UI.Layout
{
    /// <summary>
    /// Border layer of a bordered element, ordered from lowest to highest
    /// precedence: default &lt; state &lt; selected &lt; state+selected &lt; hover.
    /// </summary>
    public enum UiBorderLayer
    {
        Default = 0,
        State = 1,
        Selected = 2,
        StateSelected = 3,
        Hover = 4
    }

    /// <summary>
    /// Pure border precedence rule (no Unity types, so it stays testable):
    /// hover &gt; state+selected &gt; selected &gt; state &gt; default.
    /// State+selected keeps the state color with the selected thickness.
    /// </summary>
    public static class UiBorderPrecedence
    {
        public const int DefaultThickness = 1;
        public const int StateThickness = 1;
        public const int SelectedThickness = 2;
        public const int StateSelectedThickness = 2;
        public const int HoverThickness = 3;

        public static UiBorderLayer Resolve(bool hovered, bool selected, bool hasState)
        {
            if (hovered)
            {
                return UiBorderLayer.Hover;
            }

            if (hasState)
            {
                return selected ? UiBorderLayer.StateSelected : UiBorderLayer.State;
            }

            return selected ? UiBorderLayer.Selected : UiBorderLayer.Default;
        }

        public static int Thickness(UiBorderLayer layer)
        {
            switch (layer)
            {
                case UiBorderLayer.Hover:
                    return HoverThickness;
                case UiBorderLayer.Selected:
                    return SelectedThickness;
                case UiBorderLayer.StateSelected:
                    return StateSelectedThickness;
                case UiBorderLayer.State:
                    return StateThickness;
                default:
                    return DefaultThickness;
            }
        }

        public static bool UsesStateColor(UiBorderLayer layer)
        {
            return layer == UiBorderLayer.State || layer == UiBorderLayer.StateSelected;
        }
    }

    /// <summary>
    /// Border colors a module passes in. The visual layer never hardcodes them:
    /// two modules may draw the same precedence with different colors.
    /// </summary>
    public struct UiBorderStyle
    {
        public Color Default;
        public Color Hover;
        public Color Selected;

        public static UiBorderStyle Standard
        {
            get
            {
                return new UiBorderStyle
                {
                    Default = UiColors.BorderDefault,
                    Hover = UiColors.AvailableHighlight,
                    Selected = UiColors.SelectionGreen
                };
            }
        }
    }

    /// <summary>
    /// Shared border drawing for Ordered Work modules. Border-only visual
    /// language: backgrounds never change by state, selection or hover. The
    /// winning layer is drawn on the full rect (never inset/outset) to avoid
    /// background-colored gaps and neighbor overlap. Draw order in callers:
    /// fill -> UiBorder.Draw (border, including hover when requested).
    /// </summary>
    public static class UiBorder
    {
        /// <summary>
        /// Draws the border with the standard style and no state color.
        /// </summary>
        public static void Draw(Rect rect, bool selected = false)
        {
            Draw(rect, UiBorderStyle.Standard, selected);
        }

        public static void Draw(Rect rect, UiBorderStyle style, bool selected = false,
            bool hovered = false, Color? state = null)
        {
            UiBorderLayer layer = UiBorderPrecedence.Resolve(hovered, selected, state.HasValue);
            DrawLayer(rect, ColorOf(style, layer, state), UiBorderPrecedence.Thickness(layer));
        }

        /// <summary>Hover pass (3px) for callers that draw it after the border.</summary>
        public static void DrawHover(Rect rect)
        {
            DrawHover(rect, UiBorderStyle.Standard);
        }

        public static void DrawHover(Rect rect, UiBorderStyle style)
        {
            DrawLayer(rect, style.Hover, UiBorderPrecedence.HoverThickness);
        }

        public static Color ColorOf(UiBorderStyle style, UiBorderLayer layer, Color? state = null)
        {
            if (layer == UiBorderLayer.Hover)
            {
                return style.Hover;
            }

            if (layer == UiBorderLayer.Selected)
            {
                return style.Selected;
            }

            if (UiBorderPrecedence.UsesStateColor(layer))
            {
                return state ?? style.Default;
            }

            return style.Default;
        }

        private static void DrawLayer(Rect rect, Color color, int thickness)
        {
            Color previous = GUI.color;
            GUI.color = color;
            Widgets.DrawBox(rect, thickness);
            GUI.color = previous;
        }
    }
}

