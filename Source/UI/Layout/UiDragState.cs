using System;
using UnityEngine;
using Verse;

namespace Abysmal.Framework.UI.Layout
{
    public readonly struct UiDragTarget
    {
        public readonly int Index;
        public readonly string Key;
        public readonly bool Before;

        public UiDragTarget(int index, string key, bool before)
        {
            Index = index;
            Key = key;
            Before = before;
        }
    }

    /// <summary>Immutable outcome of one completed drag transaction.</summary>
    public readonly struct UiDragResult
    {
        public readonly int SourceIndex;
        public readonly string SourceKey;
        public readonly int TargetIndex;
        public readonly string TargetKey;
        public readonly bool Before;
        public readonly bool Moved;

        public UiDragResult(int sourceIndex, string sourceKey, int targetIndex,
            string targetKey, bool before, bool moved)
        {
            SourceIndex = sourceIndex;
            SourceKey = sourceKey;
            TargetIndex = targetIndex;
            TargetKey = targetKey;
            Before = before;
            Moved = moved;
        }
    }

    /// <summary>
    /// R16: central release rule for drags that left the window/list while the
    /// mouse button was held. MouseUp events are only delivered inside the panel,
    /// so a release outside never reaches the owning list. Cancelling on the
    /// Repaint pass (after MouseUp handling in the same frame) guarantees an
    /// inside release completes normally while an outside release ends the drag.
    /// </summary>
    public static class UiDragRelease
    {
        public static bool ShouldCancel(bool dragActive, bool buttonHeld, bool repaintPass)
        {
            return dragActive && repaintPass && !buttonHeld;
        }
    }

    /// <summary>
    /// Minimal row drag: only tracks source/target indices and before/after.
    /// Content, visuals and commit live outside this class.
    /// </summary>
    public sealed class UiDragState
    {
        public const float DragThreshold = 4f;
        private readonly string name;
        private readonly bool slotIndex;
        private int sourceIndex = -1;
        private int targetIndex = -1;
        private string? sourceKey;
        private string? targetKey;
        private bool targetBefore;
        private bool active;
        private float startMouseX;
        private float startMouseY;
        private bool moved;

        /// <summary>
        /// Optional diagnostic sink the consuming mod assigns to its own logger
        /// (first argument: log category label, second argument: message text).
        /// Left null the drag stays silent, which is the previous behavior with
        /// logging disabled.
        /// </summary>
        public static Action<string, string>? Log { get; set; }

        /// <param name="slotIndex">
        /// True when target indices are insertion slots (0..count) instead of item
        /// identities, so a slot equal to the source index is still a valid target.
        /// </param>
        public UiDragState(string name = "row", bool slotIndex = false)
        {
            this.name = name;
            this.slotIndex = slotIndex;
        }

        public bool IsAny => sourceIndex >= 0;
        public bool Active => active;
        public int SourceIndex => sourceIndex;
        public int TargetIndex => targetIndex;
        public string? SourceKey => sourceKey;
        public string? TargetKey => targetKey;
        public bool TargetBefore => targetBefore;

        /// <summary>
        /// True once the pointer has crossed the owner's press threshold since
        /// <see cref="Begin"/>. Shared by surfaces that keep a click distinct from
        /// a drag without keeping their own start-position fields.
        /// </summary>
        public bool Moved => moved;

        /// <summary>
        /// R16: poll the physical mouse button instead of only MouseUp events so a
        /// drag released outside the panel/list cannot keep its ghost alive. Owners
        /// call this every OnGUI pass; the Repaint-only rule keeps an inside MouseUp
        /// completing normally in the same frame. Returns true when this call ended a
        /// stale drag, letting owners clear their own payload/hover fields.
        /// </summary>
        public bool CancelIfReleased()
        {
            return CancelIfReleased(0);
        }

        /// <summary>
        /// Same release poll for a drag bound to a specific mouse button; brush
        /// painting uses the right button for erase as well as the left to paint.
        /// </summary>
        public bool CancelIfReleased(int button)
        {
            Event? current = Event.current;
            if (sourceIndex < 0 || current == null || current.type != EventType.Repaint)
            {
                return false;
            }
            if (!UiDragRelease.ShouldCancel(true, Input.GetMouseButton(button), true))
            {
                return false;
            }
            Cancel();
            return true;
        }

        public bool Begin(int index, string key, Vector2 mouse)
        {
            if (IsAny)
            {
                return false;
            }
            sourceIndex = index;
            sourceKey = key;
            targetIndex = -1;
            targetKey = null;
            active = false;
            startMouseX = mouse.x;
            startMouseY = mouse.y;
            moved = false;
            Log?.Invoke("WorkControl", "[RowDrag:" + name + "] begin index=" + index
                + " key=" + key);
            return true;
        }

        /// <summary>
        /// Updates the shared drag threshold from the current cursor position and
        /// returns whether the drag has moved past it. Callers keep a click distinct
        /// from a drag without storing their own start position.
        /// </summary>
        public bool UpdateMoved(Vector2 mouse, float threshold)
        {
            if (sourceIndex < 0)
            {
                return false;
            }
            if (!moved && (Mathf.Abs(mouse.x - startMouseX) > threshold
                || Mathf.Abs(mouse.y - startMouseY) > threshold))
            {
                moved = true;
            }
            return moved;
        }

        /// <summary>
        /// Clears only the destination target, keeping the source press/drag alive.
        /// Owners use this when the pointer leaves their valid target area without
        /// ending the drag.
        /// </summary>
        public void ClearTarget()
        {
            targetIndex = -1;
            targetKey = null;
            targetBefore = false;
            active = false;
        }

        public void Hover(UiDragTarget target, Vector2 mouse)
        {
            if (sourceIndex < 0)
            {
                return;
            }
            if ((!slotIndex && target.Index == sourceIndex) || (!string.IsNullOrEmpty(target.Key)
                && string.Equals(target.Key, sourceKey, StringComparison.Ordinal)))
            {
                targetIndex = -1;
                targetKey = null;
                active = false;
                return;
            }
            if (!active || targetIndex != target.Index || targetBefore != target.Before)
            {
                Log?.Invoke("WorkControl", "[RowDrag:" + name + "] target index=" + target.Index
                    + " key=" + target.Key + " before=" + target.Before);
            }
            targetIndex = target.Index;
            targetKey = target.Key;
            targetBefore = target.Before;
            active = true;
        }

        public bool TryComplete(out UiDragResult result)
        {
            int source = sourceIndex;
            int target = targetIndex;
            string? sourceValue = sourceKey;
            string? targetValue = targetKey;
            bool before = targetBefore;
            bool keysDiffer = string.IsNullOrEmpty(sourceValue)
                || string.IsNullOrEmpty(targetValue)
                || !string.Equals(sourceValue, targetValue, StringComparison.Ordinal);
            bool moved = active && source >= 0 && target >= 0
                && source != target && keysDiffer;
            result = new UiDragResult(source, sourceValue ?? "", target,
                targetValue ?? "", before, moved);
            if (source >= 0)
            {
                Log?.Invoke("WorkControl", "[RowDrag:" + name + "] complete moved=" + moved
                    + " source=" + source + ":" + sourceValue
                    + " target=" + target + ":" + targetValue + " before=" + before);
            }
            Clear();
            return moved;
        }

        public void Cancel()
        {
            if (sourceIndex >= 0)
            {
                Log?.Invoke("WorkControl", "[RowDrag:" + name + "] cancel source=" + sourceIndex);
            }
            Clear();
        }

        public bool IsSource(int index)
        {
            return sourceIndex == index;
        }

        public bool IsTarget(int index)
        {
            return active && targetIndex == index;
        }

        private void Clear()
        {
            sourceIndex = -1;
            targetIndex = -1;
            sourceKey = null;
            targetKey = null;
            targetBefore = false;
            active = false;
            startMouseX = 0f;
            startMouseY = 0f;
            moved = false;
        }
    }
}
