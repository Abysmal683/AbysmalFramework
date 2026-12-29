using UnityEngine;
using Abysmal.Framework.Core;
using Verse;

namespace Abysmal.Framework.UI.Layout
{
    /// <summary>
    /// Thin scrollbars shared by every scroll surface.
    /// The scrollbars live outside the content viewport, so they never cover the last row.
    /// Input handling is split from drawing: call <see cref="HandleVertical"/> /
    /// <see cref="HandleHorizontal"/> before content drawing so the content cannot consume
    /// the bar's MouseDown, then draw the bars after the content. Wheel direction follows
    /// the shared contract: plain wheel vertical, real Shift horizontal, with axis fallback.
    /// </summary>
    public static class WorkGridScrollView
    {
        public const float Thickness = UiSpacing.MediumLarge;
        public const float MinThumb = UiScrollRules.MinThumb;
        public const float TrackGap = UiSpacing.Gap;

        public static readonly Color TrackColor = new Color(0.07f, 0.07f, 0.08f, 0.75f);
        public static readonly Color ThumbColor = new Color(0.45f, 0.50f, 0.56f, 0.90f);
        public static readonly Color ThumbHoverColor = new Color(0.62f, 0.70f, 0.78f, 0.95f);

        private static bool draggingVertical;
        private static object? verticalOwner;
        private static bool draggingHorizontal;
        private static object? horizontalOwner;
        private static float dragStartMouseY;
        private static float dragStartScrollY;
        private static float dragStartMouseX;
        private static float dragStartScrollX;

        public static bool IsDragging
        {
            get { return draggingVertical || draggingHorizontal; }
        }

        public static void ResetState()
        {
            draggingVertical = false;
            verticalOwner = null;
            draggingHorizontal = false;
            horizontalOwner = null;
        }

        public static bool HandleWheel(Rect area, Rect viewport, Rect content, ref Vector2 scroll,
            bool shiftHorizontal = false)
        {
            // shiftHorizontal is retained only for source compatibility with existing
            // callers; every surface follows the real Shift modifier from the shared rules.
            Event? current = Event.current;
            if (current == null || current.type != EventType.ScrollWheel
                || !area.Contains(current.mousePosition))
            {
                return false;
            }

            float maxX = UiScrollRules.MaxScroll(content.width, viewport.width);
            float maxY = UiScrollRules.MaxScroll(content.height, viewport.height);
            return ApplyWheel(current, ref scroll, maxX, maxY);
        }

        public static bool ApplyWheel(Event? current, ref Vector2 scroll, float maxX, float maxY)
        {
            if (current == null || current.type != EventType.ScrollWheel)
            {
                return false;
            }
            bool shift = UiKeyBindings.HorizontalScroll;
            ScrollAxis axis = UiScrollRules.ResolveWheelAxis(shift, maxY > 0f, maxX > 0f);
            if (axis == ScrollAxis.None)
            {
                return false;
            }
            float delta = UiScrollRules.ScrollDelta(current.delta.x, current.delta.y);
            if (Mathf.Abs(delta) <= UiScrollRules.WheelDeltaEpsilon)
            {
                return false;
            }
            float step = UiScrollRules.WheelStep(axis, delta);
            if (axis == ScrollAxis.Vertical)
            {
                scroll.y = UiScrollRules.ClampScroll(scroll.y + step, maxY);
            }
            else
            {
                scroll.x = UiScrollRules.ClampScroll(scroll.x + step, maxX);
            }
            current.Use();
            return true;
        }

        /// <summary>Consumes vertical-bar input before the scroll view/content is drawn.</summary>
        public static void HandleVertical(Rect track, Rect viewport, Rect content, ref Vector2 scroll, object? owner = null)
        {
            float max = UiScrollRules.MaxScroll(content.height, viewport.height);
            if (max <= 0f || track.height <= 0f)
            {
                if (owner == null || ReferenceEquals(verticalOwner, owner))
                {
                    draggingVertical = false;
                    verticalOwner = null;
                }
                return;
            }

            Rect thumb = VerticalThumb(track, viewport, content, scroll);
            Event current = Event.current;

            if (current.type == EventType.MouseDown && current.button == 0 && Mouse.IsOver(thumb))
            {
                draggingVertical = true;
                verticalOwner = owner;
                dragStartMouseY = current.mousePosition.y;
                dragStartScrollY = scroll.y;
                current.Use();
            }
            else if (draggingVertical && ReferenceEquals(verticalOwner, owner) && current.type == EventType.MouseDrag)
            {
                float delta = current.mousePosition.y - dragStartMouseY;
                float travel = track.height - thumb.height;
                scroll.y = UiScrollRules.ClampScroll(
                    dragStartScrollY + (travel <= 0f ? 0f : delta / travel * max), max);
                current.Use();
            }
            else if (draggingVertical && ReferenceEquals(verticalOwner, owner) && current.type == EventType.MouseUp)
            {
                draggingVertical = false;
                verticalOwner = null;
                current.Use();
            }
            else if (current.type == EventType.MouseDown && current.button == 0 && Mouse.IsOver(track) && !Mouse.IsOver(thumb))
            {
                verticalOwner = owner;
                float page = Mathf.Max(MinThumb, viewport.height);
                scroll.y = UiScrollRules.ClampScroll(
                    scroll.y + (current.mousePosition.y < thumb.y ? -page : page), max);
                current.Use();
            }
        }

        /// <summary>Draws the vertical bar after the scroll view/content.</summary>
        public static void DrawVertical(Rect track, Rect viewport, Rect content, ref Vector2 scroll,
            string? tooltip = null)
        {
            float max = UiScrollRules.MaxScroll(content.height, viewport.height);
            if (max <= 0f || track.height <= 0f)
            {
                return;
            }

            Rect thumb = VerticalThumb(track, viewport, content, scroll);
            DrawTrackAndThumb(track, thumb, tooltip);
        }

        /// <summary>Consumes horizontal-bar input before the scroll view/content is drawn.</summary>
        public static void HandleHorizontal(Rect track, Rect viewport, Rect content, ref Vector2 scroll, object? owner)
        {
            float max = UiScrollRules.MaxScroll(content.width, viewport.width);
            if (max <= 0f || track.width <= 0f)
            {
                // A non-overflowing palette bar must not cancel the matrix bar's drag.
                if (ReferenceEquals(horizontalOwner, owner))
                {
                    draggingHorizontal = false;
                    horizontalOwner = null;
                }
                return;
            }

            Rect thumb = HorizontalThumb(track, viewport, content, scroll);
            Event current = Event.current;

            if (current.type == EventType.MouseDown && current.button == 0 && Mouse.IsOver(thumb))
            {
                draggingHorizontal = true;
                horizontalOwner = owner;
                dragStartMouseX = current.mousePosition.x;
                dragStartScrollX = scroll.x;
                current.Use();
            }
            else if (draggingHorizontal && ReferenceEquals(horizontalOwner, owner) && current.type == EventType.MouseDrag)
            {
                float delta = current.mousePosition.x - dragStartMouseX;
                float travel = track.width - thumb.width;
                scroll.x = UiScrollRules.ClampScroll(
                    dragStartScrollX + (travel <= 0f ? 0f : delta / travel * max), max);
                current.Use();
            }
            else if (draggingHorizontal && ReferenceEquals(horizontalOwner, owner) && current.type == EventType.MouseUp)
            {
                draggingHorizontal = false;
                horizontalOwner = null;
                current.Use();
            }
            else if (current.type == EventType.MouseDown && current.button == 0 && Mouse.IsOver(track) && !Mouse.IsOver(thumb))
            {
                float page = Mathf.Max(MinThumb, viewport.width);
                scroll.x = UiScrollRules.ClampScroll(
                    scroll.x + (current.mousePosition.x < thumb.x ? -page : page), max);
                current.Use();
            }
        }

        /// <summary>Draws the horizontal bar after the scroll view/content.</summary>
        public static void DrawHorizontal(Rect track, Rect viewport, Rect content, ref Vector2 scroll,
            string? tooltip = null)
        {
            float max = UiScrollRules.MaxScroll(content.width, viewport.width);
            if (max <= 0f || track.width <= 0f)
            {
                return;
            }

            Rect thumb = HorizontalThumb(track, viewport, content, scroll);
            DrawTrackAndThumb(track, thumb, tooltip);
        }

        /// <summary>Single shared track/thumb visual path for every scroll surface.</summary>
        public static void DrawTrackAndThumb(Rect track, Rect thumb, string? tooltip = null)
        {
            Widgets.DrawBoxSolid(track, TrackColor);
            Widgets.DrawBoxSolid(thumb, Mouse.IsOver(thumb) ? ThumbHoverColor : ThumbColor);
            if (!string.IsNullOrEmpty(tooltip))
            {
                TooltipHandler.TipRegion(track, tooltip);
            }
        }

        private static Rect VerticalThumb(Rect track, Rect viewport, Rect content, Vector2 scroll)
        {
            float max = UiScrollRules.MaxScroll(content.height, viewport.height);
            float thumbSize = UiScrollRules.ThumbLength(track.height, viewport.height, content.height);
            float thumbY = UiScrollRules.ThumbOffset(track.y, track.height, thumbSize, scroll.y, max);
            return new Rect(track.x, thumbY, track.width, thumbSize);
        }

        private static Rect HorizontalThumb(Rect track, Rect viewport, Rect content, Vector2 scroll)
        {
            float max = UiScrollRules.MaxScroll(content.width, viewport.width);
            float thumbSize = UiScrollRules.ThumbLength(track.width, viewport.width, content.width);
            float thumbX = UiScrollRules.ThumbOffset(track.x, track.width, thumbSize, scroll.x, max);
            return new Rect(thumbX, track.y, thumbSize, track.height);
        }
    }
}
