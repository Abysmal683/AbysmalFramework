using UnityEngine;
using Verse;

namespace Abysmal.Framework.UI.Layout
{
    /// <summary>
    /// Shared one-line row text helpers extracted from Ordered Work's WorkPanel.
    /// </summary>
    public static class UiText
    {
        public static void DrawRowText(Rect row, string text)
        {
            DrawCellText(row, text, TextAnchor.MiddleLeft);
        }

        public static void DrawCellText(Rect cell, string text, TextAnchor anchor)
        {
            TextAnchor previousAnchor = Text.Anchor;
            bool previousWrap = Text.WordWrap;
            Text.Anchor = anchor;
            Text.WordWrap = false;
            Widgets.LabelEllipses(cell, text);
            Text.WordWrap = previousWrap;
            Text.Anchor = previousAnchor;
        }
    }
}
