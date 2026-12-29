using System;
using System.Collections.Generic;

namespace Abysmal.Framework.Core
{
    public enum ScrollAxis
    {
        None = 0,
        Vertical = 1,
        Horizontal = 2
    }

    /// <summary>
    /// One scrollable region for nested priority selection. Coordinates are plain
    /// floats so the rules stay independent from UnityEngine.
    /// </summary>
    public readonly struct ScrollRegion
    {
        public ScrollRegion(int id, float x, float y, float width, float height, int depth,
            bool canScrollVertical, bool canScrollHorizontal)
        {
            Id = id;
            X = x;
            Y = y;
            Width = width;
            Height = height;
            Depth = depth;
            CanScrollVertical = canScrollVertical;
            CanScrollHorizontal = canScrollHorizontal;
        }

        public int Id { get; }
        public int Depth { get; }
        public float X { get; }
        public float Y { get; }
        public float Width { get; }
        public float Height { get; }
        public bool CanScrollVertical { get; }
        public bool CanScrollHorizontal { get; }

        public bool Contains(float x, float y)
        {
            return x >= X && x < X + Width && y >= Y && y < Y + Height;
        }
    }

    public readonly struct ScrollWheelTarget
    {
        public ScrollWheelTarget(int ownerId, ScrollAxis axis)
        {
            OwnerId = ownerId;
            Axis = axis;
        }

        public int OwnerId { get; }
        public ScrollAxis Axis { get; }
        public bool Handled => Axis != ScrollAxis.None;

        public static ScrollWheelTarget None => new ScrollWheelTarget(-1, ScrollAxis.None);
    }

    public readonly struct ScrollViewportLayout
    {
        public ScrollViewportLayout(bool vertical, bool horizontal, float width, float height)
        {
            Vertical = vertical;
            Horizontal = horizontal;
            Width = width;
            Height = height;
        }

        public bool Vertical { get; }
        public bool Horizontal { get; }
        public float Width { get; }
        public float Height { get; }
    }

    public readonly struct ScrollOverflow
    {
        public ScrollOverflow(bool vertical, bool horizontal)
        {
            Vertical = vertical;
            Horizontal = horizontal;
        }

        public bool Vertical { get; }
        public bool Horizontal { get; }
    }

    /// <summary>
    /// Pure wheel direction, nesting, gutter and thumb rules shared by every
    /// scroll surface. The wheel contract is plain wheel = vertical (horizontal
    /// fallback only without vertical overflow) and Shift+wheel = horizontal
    /// (vertical fallback only without horizontal overflow). Modifier keybindings
    /// never decide the scroll axis.
    /// </summary>
    public static class UiScrollRules
    {
        public const float VerticalWheelSpeed = 20f;
        public const float HorizontalWheelSpeed = 40f;
        public const float OverflowEpsilon = 0.1f;
        public const float WheelDeltaEpsilon = 0.001f;
        public const float MinThumb = 24f;

        public static bool HasOverflow(float contentExtent, float viewportExtent)
        {
            return contentExtent > viewportExtent + OverflowEpsilon;
        }

        public static bool HasOverflow(float contentExtent, float viewportExtent, float epsilon)
        {
            return contentExtent > viewportExtent + epsilon;
        }

        public static float MaxScroll(float contentExtent, float viewportExtent)
        {
            return Math.Max(0f, contentExtent - viewportExtent);
        }

        public static float ScrollDelta(float deltaX, float deltaY)
        {
            return Math.Abs(deltaY) > WheelDeltaEpsilon ? deltaY : deltaX;
        }

        public static ScrollAxis RequestedAxis(bool shiftHeld)
        {
            return shiftHeld ? ScrollAxis.Horizontal : ScrollAxis.Vertical;
        }

        public static bool CanScroll(ScrollAxis axis, bool canScrollVertical, bool canScrollHorizontal)
        {
            switch (axis)
            {
                case ScrollAxis.Vertical:
                    return canScrollVertical;
                case ScrollAxis.Horizontal:
                    return canScrollHorizontal;
                default:
                    return false;
            }
        }

        public static ScrollAxis ResolveWheelAxis(bool shiftHeld,
            bool canScrollVertical, bool canScrollHorizontal)
        {
            ScrollAxis requested = RequestedAxis(shiftHeld);
            if (CanScroll(requested, canScrollVertical, canScrollHorizontal))
            {
                return requested;
            }
            ScrollAxis fallback = requested == ScrollAxis.Vertical
                ? ScrollAxis.Horizontal
                : ScrollAxis.Vertical;
            return CanScroll(fallback, canScrollVertical, canScrollHorizontal)
                ? fallback
                : ScrollAxis.None;
        }

        public static float WheelStep(ScrollAxis axis, float delta)
        {
            switch (axis)
            {
                case ScrollAxis.Vertical:
                    return delta * VerticalWheelSpeed;
                case ScrollAxis.Horizontal:
                    return delta * HorizontalWheelSpeed;
                default:
                    return 0f;
            }
        }

        public static float ClampScroll(float value, float max)
        {
            if (max <= 0f || value <= 0f)
            {
                return 0f;
            }
            return value > max ? max : value;
        }

        /// <summary>
        /// Clamps to the overflow range and snaps to whole row steps so a
        /// row-scrolling surface never draws a half-clipped row. A non-positive
        /// step keeps smooth scrolling.
        /// </summary>
        public static float SnapScroll(float value, float step, float max)
        {
            float clamped = ClampScroll(value, max);
            if (step <= 0f)
            {
                return clamped;
            }
            float snapped = (float)Math.Floor(clamped / step) * step;
            return ClampScroll(snapped, max);
        }

        /// <summary>
        /// Overflow flags for an explicit viewport (custom surfaces whose tracks
        /// sit outside the content geometry, such as the Work Control matrix).
        /// </summary>
        public static ScrollOverflow ResolveOverflow(float viewportWidth, float viewportHeight,
            float contentWidth, float contentHeight, bool allowVertical = true,
            bool allowHorizontal = true)
        {
            bool vertical = allowVertical && HasOverflow(contentHeight, viewportHeight);
            bool horizontal = allowHorizontal && contentWidth > 0f
                && HasOverflow(contentWidth, viewportWidth);
            return new ScrollOverflow(vertical, horizontal);
        }

        /// <summary>
        /// Resolves which nested region owns the wheel. The innermost containing
        /// region that can scroll the requested axis wins; when none can, the
        /// innermost containing region that can scroll the fallback axis wins.
        /// </summary>
        public static ScrollWheelTarget ResolveWheelOwner(IReadOnlyList<ScrollRegion>? regions,
            float pointerX, float pointerY, bool shiftHeld)
        {
            if (regions == null || regions.Count == 0)
            {
                return ScrollWheelTarget.None;
            }

            ScrollAxis requested = RequestedAxis(shiftHeld);
            if (TryFindOwner(regions, pointerX, pointerY, requested, out int requestedOwner))
            {
                return new ScrollWheelTarget(requestedOwner, requested);
            }

            ScrollAxis fallback = requested == ScrollAxis.Vertical
                ? ScrollAxis.Horizontal
                : ScrollAxis.Vertical;
            if (TryFindOwner(regions, pointerX, pointerY, fallback, out int fallbackOwner))
            {
                return new ScrollWheelTarget(fallbackOwner, fallback);
            }
            return ScrollWheelTarget.None;
        }

        private static bool TryFindOwner(IReadOnlyList<ScrollRegion> regions,
            float pointerX, float pointerY, ScrollAxis axis, out int ownerId)
        {
            ownerId = -1;
            int bestDepth = int.MinValue;
            int bestIndex = -1;
            for (int i = 0; i < regions.Count; i++)
            {
                ScrollRegion region = regions[i];
                if (!region.Contains(pointerX, pointerY)
                    || !CanScroll(axis, region.CanScrollVertical, region.CanScrollHorizontal))
                {
                    continue;
                }
                if (region.Depth > bestDepth || (region.Depth == bestDepth && i > bestIndex))
                {
                    bestDepth = region.Depth;
                    bestIndex = i;
                    ownerId = region.Id;
                }
            }
            return bestIndex >= 0;
        }

        /// <summary>
        /// Reserves the external scrollbar gutters only on real overflow. Horizontal
        /// overflow is compared against the full outer width, so the vertical gutter
        /// never invents a phantom horizontal bar; the horizontal track may still
        /// expose vertical overflow after reducing the height.
        /// </summary>
        public static ScrollViewportLayout ResolveViewport(float outerWidth, float outerHeight,
            float contentHeight, float contentWidth, float trackThickness, float gap,
            bool allowVertical = true, bool allowHorizontal = true)
        {
            float width = Math.Max(0f, outerWidth);
            float height = Math.Max(0f, outerHeight);
            float gutter = Math.Max(0f, trackThickness) + Math.Max(0f, gap);
            bool vertical = allowVertical && contentHeight > outerHeight + OverflowEpsilon;
            if (vertical)
            {
                width = Math.Max(0f, width - gutter);
            }
            bool horizontal = allowHorizontal && contentWidth > 0f
                && contentWidth > outerWidth + OverflowEpsilon;
            if (horizontal)
            {
                height = Math.Max(0f, height - gutter);
                if (allowVertical && !vertical && contentHeight > height + OverflowEpsilon)
                {
                    vertical = true;
                    width = Math.Max(0f, width - gutter);
                }
            }
            return new ScrollViewportLayout(vertical, horizontal, width, height);
        }

        public static float ThumbLength(float trackLength, float viewportExtent,
            float contentExtent, float minThumb = MinThumb)
        {
            if (trackLength <= 0f || contentExtent <= 0f)
            {
                return 0f;
            }
            float minimum = Math.Min(minThumb, trackLength);
            float length = trackLength * (viewportExtent / contentExtent);
            if (length < minimum)
            {
                return minimum;
            }
            return length > trackLength ? trackLength : length;
        }

        public static float ThumbOffset(float trackStart, float trackLength,
            float thumbLength, float scroll, float maxScroll)
        {
            float travel = Math.Max(0f, trackLength - thumbLength);
            float progress;
            if (maxScroll <= 0f || scroll <= 0f)
            {
                progress = 0f;
            }
            else if (scroll >= maxScroll)
            {
                progress = 1f;
            }
            else
            {
                progress = scroll / maxScroll;
            }
            return trackStart + travel * progress;
        }
    }
}
