using UnityEngine;
using Verse;

namespace Abysmal.Framework.UI.Layout
{
    /// <summary>
    /// Drag-to-toggle state machine for checkbox groups: the first affected row decides
    /// the target value, dragging across other rows applies that same value, a plain click
    /// toggles once, disabled rows are skipped and MouseUp resets the state. The owner
    /// keeps its own storage; this helper only decides the value each row must end up with.
    /// </summary>
    public sealed class UiDragToggle
    {
        private bool dragging;
        private bool targetValue;
        private int lastKey = -1;

        public bool IsDragging => dragging;

        /// <summary>Value applied to rows crossed while dragging.</summary>
        public bool TargetValue => targetValue;

        /// <summary>
        /// Feeds one enabled or disabled row into the drag state machine. Returns the value
        /// the row must end up with; it equals <paramref name="current"/> when nothing changed.
        /// Call it once per row, in draw order, after the row rectangle is known.
        /// </summary>
        public bool ProcessRow(int key, bool current, bool disabled, Rect row)
        {
            if (disabled)
            {
                return current;
            }
            bool over = Mouse.IsOver(row);
            if (Event.current.type == EventType.MouseDown
                && Event.current.button == 0
                && over)
            {
                dragging = true;
                targetValue = !current;
                lastKey = key;
                Event.current.Use();
                return targetValue;
            }
            if (dragging && lastKey != key && over)
            {
                lastKey = key;
                return targetValue;
            }
            return current;
        }

        /// <summary>Ends the drag on MouseUp; safe to call every frame after the row loop.</summary>
        public void HandleMouseUp()
        {
            if (Event.current.type == EventType.MouseUp)
            {
                Reset();
            }
        }

        /// <summary>Forgets the active drag and its target value.</summary>
        public void Reset()
        {
            dragging = false;
            targetValue = false;
            lastKey = -1;
        }
    }
}
