using System;
using Abysmal.Framework.Core;
using UnityEngine;
using Verse;

namespace Abysmal.Framework.UI.Layout
{
    /// <summary>
    /// Shared scroll core for local lists and custom clipped surfaces. Tracks are
    /// reserved only when content actually overflows; otherwise the viewport uses the
    /// full module width/height. The shared wheel contract is plain wheel vertical
    /// (horizontal fallback) and real Shift horizontal (vertical fallback).
    /// </summary>
    public static class UiScrollPane
    {
        public const float TrackGap = WorkGridScrollView.TrackGap;

        // Number of ancestor panes under the pointer that can handle the requested wheel
        // axis during the current ScrollWheel event. Balanced through try/finally, so no
        // state leaks across windows or game loads.
        private static int wheelAncestorsCanHandleRequested;

        public struct Frame
        {
            public Rect Viewport;
            public Rect Content;
            public Rect VerticalTrack;
            public Rect HorizontalTrack;
            public bool Vertical;
            public bool Horizontal;
        }

        /// <summary>Clears nested scroll arbitration and any captured track drag.</summary>
        public static void ResetScrollState()
        {
            wheelAncestorsCanHandleRequested = 0;
            WorkGridScrollView.ResetState();
        }

        /// <summary>Computes viewport, content and external track rects for a surface.</summary>
        public static Frame Layout(Rect outer, float contentHeight, float contentWidth = 0f,
            bool allowVertical = true, bool allowHorizontal = true)
        {
            float track = WorkGridScrollView.Thickness;
            ScrollViewportLayout size = UiScrollRules.ResolveViewport(outer.width, outer.height,
                contentHeight, contentWidth, track, TrackGap, allowVertical, allowHorizontal);
            Rect viewport = new Rect(outer.x, outer.y,
                Mathf.Max(0f, size.Width), Mathf.Max(0f, size.Height));
            Frame frame = new Frame
            {
                Viewport = viewport,
                Content = new Rect(0f, 0f,
                    Mathf.Max(viewport.width, size.Horizontal ? contentWidth : viewport.width),
                    Mathf.Max(viewport.height, contentHeight)),
                VerticalTrack = new Rect(outer.xMax - track, outer.y, track, viewport.height),
                HorizontalTrack = new Rect(outer.x, outer.yMax - track, viewport.width, track),
                Vertical = size.Vertical,
                Horizontal = size.Horizontal
            };
            return frame;
        }

        public static void Draw(Rect outer, ref Vector2 scroll, float contentHeight,
            object owner, Action<Rect> draw, bool handleWheel = true,
            float contentWidth = 0f, bool blockDrag = false)
        {
            Frame frame = Layout(outer, contentHeight, contentWidth);
            DrawCore(outer, ref scroll, frame, owner, draw, null,
                handleWheel, blockDrag, true, 0f, null, null);
        }

        /// <summary>
        /// Shared core for clipped/manual surfaces. The callback receives the viewport
        /// and content rects; input is handled before it and tracks are drawn after it.
        /// Optional snapStep keeps row lists aligned to whole rows, and explicit track or
        /// viewport rects keep custom layouts (for example a horizontal bar above the
        /// content) on the same core.
        /// </summary>
        public static void DrawCustom(Rect outer, ref Vector2 scroll, float contentHeight,
            float contentWidth, object owner, Action<Rect, Rect> draw, bool handleWheel = true,
            bool blockDrag = false, bool allowVertical = true,
            bool allowHorizontal = true, float snapStep = 0f,
            Rect? viewportOverride = null, Rect? verticalTrackOverride = null,
            Rect? horizontalTrackOverride = null, Rect? wheelAreaOverride = null,
            string? verticalTooltip = null, string? horizontalTooltip = null)
        {
            Frame frame = viewportOverride.HasValue
                ? ResolveExplicitFrame(outer, contentHeight, contentWidth, allowVertical,
                    allowHorizontal, viewportOverride.Value,
                    verticalTrackOverride, horizontalTrackOverride)
                : Layout(outer, contentHeight, contentWidth, allowVertical, allowHorizontal);
            DrawCore(wheelAreaOverride ?? outer, ref scroll, frame, owner, null, draw,
                handleWheel, blockDrag, false, snapStep, verticalTooltip, horizontalTooltip);
        }

        /// <summary>
        /// Clips to <paramref name="viewport"/> and translates content-local drawing and
        /// event mouse coordinates by <paramref name="scroll"/>. Pair with
        /// <see cref="EndContentGroup"/> in a finally block.
        /// </summary>
        public static void BeginContentGroup(Rect viewport, Rect content, Vector2 scroll)
        {
            GUI.BeginGroup(viewport);
            GUI.BeginGroup(new Rect(-scroll.x, -scroll.y, content.width, content.height));
        }

        public static void EndContentGroup()
        {
            GUI.EndGroup();
            GUI.EndGroup();
        }

        /// <summary>Converts a content-group mouse position back to screen/UI coordinates.</summary>
        public static Vector2 ContentToScreen(Rect viewport, Vector2 scroll, Vector2 contentMouse)
        {
            return new Vector2(viewport.x + contentMouse.x - scroll.x,
                viewport.y + contentMouse.y - scroll.y);
        }

        private static Frame ResolveExplicitFrame(Rect outer, float contentHeight,
            float contentWidth, bool allowVertical, bool allowHorizontal,
            Rect viewport, Rect? verticalTrackOverride, Rect? horizontalTrackOverride)
        {
            float track = WorkGridScrollView.Thickness;
            float contentW = contentWidth > 0f ? contentWidth : viewport.width;
            ScrollOverflow overflow = UiScrollRules.ResolveOverflow(viewport.width,
                viewport.height, contentW, contentHeight, allowVertical, allowHorizontal);
            Frame frame = new Frame
            {
                Viewport = viewport,
                Content = new Rect(0f, 0f,
                    Mathf.Max(viewport.width, overflow.Horizontal ? contentW : viewport.width),
                    Mathf.Max(viewport.height, contentHeight)),
                VerticalTrack = verticalTrackOverride
                    ?? new Rect(outer.xMax - track, outer.y, track, viewport.height),
                HorizontalTrack = horizontalTrackOverride
                    ?? new Rect(outer.x, outer.yMax - track, viewport.width, track),
                Vertical = overflow.Vertical,
                Horizontal = overflow.Horizontal
            };
            return frame;
        }

        private static void DrawCore(Rect wheelArea, ref Vector2 scroll, Frame frame,
            object owner, Action<Rect>? contentDraw, Action<Rect, Rect>? customDraw,
            bool handleWheel, bool blockDrag, bool wrapScrollView, float snapStep,
            string? verticalTooltip, string? horizontalTooltip)
        {
            // A module drag owns the pointer. Consume MouseDrag before the scroll
            // view can turn it into a panel scroll; child hit-tests still run.
            if (blockDrag && Event.current != null && Event.current.type == EventType.MouseDrag)
            {
                Event.current.Use();
            }

            float maxX = frame.Horizontal
                ? UiScrollRules.MaxScroll(frame.Content.width, frame.Viewport.width)
                : 0f;
            float maxY = frame.Vertical
                ? UiScrollRules.MaxScroll(frame.Content.height, frame.Viewport.height)
                : 0f;
            ClampScroll(ref scroll, maxX, maxY, snapStep);

            if (frame.Vertical)
            {
                WorkGridScrollView.HandleVertical(frame.VerticalTrack, frame.Viewport,
                    frame.Content, ref scroll, owner);
            }
            if (frame.Horizontal)
            {
                WorkGridScrollView.HandleHorizontal(frame.HorizontalTrack, frame.Viewport,
                    frame.Content, ref scroll, owner);
            }
            ClampScroll(ref scroll, maxX, maxY, snapStep);

            bool pushed = handleWheel && PushWheelAncestor(wheelArea, frame);
            try
            {
                if (wrapScrollView)
                {
                    Widgets.BeginScrollView(frame.Viewport, ref scroll, frame.Content, false);
                    try
                    {
                        contentDraw?.Invoke(frame.Content);
                    }
                    finally
                    {
                        Widgets.EndScrollView();
                    }
                }
                else
                {
                    customDraw?.Invoke(frame.Viewport, frame.Content);
                }
            }
            finally
            {
                if (pushed)
                {
                    wheelAncestorsCanHandleRequested--;
                }
            }

            if (handleWheel)
            {
                HandleDeferredWheel(wheelArea, frame, ref scroll, snapStep);
            }
            if (frame.Vertical)
            {
                WorkGridScrollView.DrawVertical(frame.VerticalTrack, frame.Viewport,
                    frame.Content, ref scroll, verticalTooltip);
            }
            if (frame.Horizontal)
            {
                WorkGridScrollView.DrawHorizontal(frame.HorizontalTrack, frame.Viewport,
                    frame.Content, ref scroll, horizontalTooltip);
            }
        }

        private static void ClampScroll(ref Vector2 scroll, float maxX, float maxY, float snapStep)
        {
            scroll.x = UiScrollRules.ClampScroll(scroll.x, maxX);
            scroll.y = snapStep > 0f
                ? UiScrollRules.SnapScroll(scroll.y, snapStep, maxY)
                : UiScrollRules.ClampScroll(scroll.y, maxY);
        }

        private static bool PushWheelAncestor(Rect wheelArea, Frame frame)
        {
            Event? current = Event.current;
            if (current == null || current.type != EventType.ScrollWheel
                || !wheelArea.Contains(current.mousePosition))
            {
                return false;
            }
            ScrollAxis requested = UiScrollRules.RequestedAxis(UiKeyBindings.HorizontalScroll);
            if (!UiScrollRules.CanScroll(requested, frame.Vertical, frame.Horizontal))
            {
                return false;
            }
            wheelAncestorsCanHandleRequested++;
            return true;
        }

        private static void HandleDeferredWheel(Rect wheelArea, Frame frame, ref Vector2 scroll,
            float snapStep)
        {
            Event? current = Event.current;
            if (current == null || current.type != EventType.ScrollWheel
                || !wheelArea.Contains(current.mousePosition))
            {
                return;
            }
            bool shift = UiKeyBindings.HorizontalScroll;
            ScrollAxis requested = UiScrollRules.RequestedAxis(shift);
            bool canRequested = UiScrollRules.CanScroll(requested, frame.Vertical, frame.Horizontal);
            if (!canRequested && wheelAncestorsCanHandleRequested > 0)
            {
                // An outer pane can scroll the requested axis; let it handle the wheel
                // instead of consuming the event with this pane's fallback axis.
                return;
            }
            float maxX = frame.Horizontal
                ? UiScrollRules.MaxScroll(frame.Content.width, frame.Viewport.width)
                : 0f;
            float maxY = frame.Vertical
                ? UiScrollRules.MaxScroll(frame.Content.height, frame.Viewport.height)
                : 0f;
            if (WorkGridScrollView.ApplyWheel(current, ref scroll, maxX, maxY))
            {
                ClampScroll(ref scroll, maxX, maxY, snapStep);
            }
        }
    }
}
