using UnityEngine;
using Verse;

namespace Abysmal.Framework.UI.Layout
{
    /// <summary>
    /// Tracks whether the parent window drag must stay disabled because the pointer is
    /// over an interactive module. Call <see cref="Begin"/> once per frame before drawing
    /// the modules, call <see cref="BlockOver"/> (or <see cref="Block"/>) for every module
    /// that owns the pointer, then read <see cref="IsBlocked"/> when assigning
    /// <c>Window.draggable</c>. Keeps the drag-suppression rule in one place instead of a
    /// scattered boolean per dialog.
    /// </summary>
    public sealed class UiDragPriority
    {
        private bool blocked;

        public bool IsBlocked => blocked;

        /// <summary>Starts a frame: no module has claimed the pointer yet.</summary>
        public void Begin()
        {
            blocked = false;
        }

        /// <summary>Claims the pointer while it is over <paramref name="rect"/>.</summary>
        public void BlockOver(Rect rect)
        {
            if (Mouse.IsOver(rect))
            {
                blocked = true;
            }
        }

        /// <summary>Claims the pointer when the caller already resolved the hover test.</summary>
        public void Block()
        {
            blocked = true;
        }

        /// <summary>Clears the blocked state without starting a new frame.</summary>
        public void Reset()
        {
            blocked = false;
        }
    }
}
