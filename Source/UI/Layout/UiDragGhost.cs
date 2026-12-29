using System;
using UnityEngine;
using Verse;

namespace Abysmal.Framework.UI.Layout
{
    /// <summary>
    /// Orientation of the insertion LINE, not of the flow: <see cref="Horizontal"/>
    /// is a horizontal line drawn between rows, so the items themselves are
    /// stacked vertically; <see cref="Vertical"/>
    /// is a vertical line drawn between cards, so the items themselves sit in a
    /// horizontal flow. Same convention as <see cref="UiDragGhost.IsBefore(Rect, UiDragAxis, Vector2)"/>:
    /// the horizontal line splits on the cursor's vertical (y) position and the
    /// vertical line splits on the cursor's horizontal (x) position.
    /// </summary>
    public enum UiDragAxis
    {
        /// <summary>Horizontal insertion line: splits a vertical stack of rows on cursor.y.</summary>
        Horizontal,

        /// <summary>Vertical insertion line: splits a horizontal flow of cards on cursor.x.</summary>
        Vertical
    }

    /// <summary>
    /// Pure midpoint rule kept free of engine types so tests can exercise both
    /// axes without loading UnityEngine.
    /// </summary>
    public static class UiDragMidpoint
    {
        public static bool IsBefore(float cursor, float start, float length)
        {
            return cursor < start + length * 0.5f;
        }
    }

    /// <summary>
    /// Pure gap layout kept free of engine types: the reserved empty slot sits at
    /// the midpoint insertion point and pushes every following item one slot
    /// along the drag axis (a row down for vertical lists, a cell across for
    /// horizontal card flows).
    /// </summary>
    public static class UiDragGap
    {
        public const int NoGap = -1;

        /// <summary>Gap index in the visible sequence; -1 when there is no target.</summary>
        public static int InsertIndex(int targetIndex, bool before)
        {
            return targetIndex < 0 ? NoGap : targetIndex + (before ? 0 : 1);
        }

        /// <summary>
        /// Flat item index once the gap claims one slot: items at or after the
        /// gap move one slot along the drag axis.
        /// </summary>
        public static int ShiftedIndex(int itemIndex, int gapIndex)
        {
            return itemIndex + (gapIndex != NoGap && itemIndex >= gapIndex ? 1 : 0);
        }

        /// <summary>
        /// Body mode lifts the dragged source out of its slot. Line mode
        /// (<paramref name="gapIndex"/> == NoGap) keeps every item including the source.
        /// </summary>
        public static bool Hidden(int itemIndex, int sourceIndex, int gapIndex)
        {
            return gapIndex != NoGap && sourceIndex >= 0 && itemIndex == sourceIndex;
        }

        /// <summary>Visible index after removing the lifted source from the list.</summary>
        public static int VisibleIndex(int itemIndex, int sourceIndex, int gapIndex)
        {
            if (gapIndex == NoGap || sourceIndex < 0)
            {
                return itemIndex;
            }
            return itemIndex > sourceIndex ? itemIndex - 1 : itemIndex;
        }

        /// <summary>Gap slot in the compacted visible list once the source is hidden.</summary>
        public static int VisibleGapIndex(int gapIndex, int sourceIndex)
        {
            if (gapIndex == NoGap || sourceIndex < 0)
            {
                return gapIndex;
            }
            return gapIndex > sourceIndex ? gapIndex - 1 : gapIndex;
        }

        /// <summary>
        /// Visible item count once body mode lifts the dragged source out of its
        /// slot; line mode and idle drags keep every item visible.
        /// </summary>
        public static int VisibleCount(int itemCount, int gapIndex, int sourceIndex)
        {
            if (itemCount <= 0)
            {
                return 0;
            }
            bool lifted = gapIndex != NoGap && sourceIndex >= 0 && sourceIndex < itemCount;
            return itemCount - (lifted ? 1 : 0);
        }

        /// <summary>
        /// Slots needed for a list when lifting: hiding the source (one slot) and
        /// adding the destination gap (one slot) nets the same slot count. Without
        /// a lifted source the gap still needs one extra slot.
        /// </summary>
        public static int SlotCount(int itemCount, int gapIndex, int sourceIndex)
        {
            if (gapIndex == NoGap)
            {
                return itemCount;
            }
            bool lifted = sourceIndex >= 0 && sourceIndex < itemCount;
            return itemCount + (lifted ? 0 : 1);
        }
    }

    /// <summary>
    /// Pure sizing math for the floating drag card: minimum/maximum width,
    /// padding, the optional icon column and multi-line labels. Kept free of
    /// engine types so tests can pin the shape without loading UnityEngine.
    /// </summary>
    public static class UiDragCardLayout
    {
        public const float MinWidth = 64f;
        public const float MaxWidth = 210f;
        public const float Padding = 5f;
        public const float IconSize = 20f;
        public const float IconGap = 4f;
        public const float LineHeight = 14f;
        public const float VerticalPadding = 4f;
        public const float MinHeight = 22f;

        /// <summary>
        /// R18 S5: every floating ghost card carries ~10% extra space so labels and
        /// borders never sit flush against the text or the counter/badge area.
        /// </summary>
        public const float ExtraSpaceFactor = 1.1f;

        /// <summary>Applies the shared ghost extra-space factor to a width.</summary>
        public static float ExtraWidth(float width)
        {
            return width <= 0f ? 0f : width * ExtraSpaceFactor;
        }

        /// <summary>Number of label lines; empty and null labels still take one line.</summary>
        public static int LineCount(string? label)
        {
            if (string.IsNullOrEmpty(label))
            {
                return 1;
            }
            int lines = 1;
            for (int i = 0; i < label!.Length; i++)
            {
                if (label[i] == '\n')
                {
                    lines++;
                }
            }
            return lines;
        }

        /// <summary>Widest text the card can hold once padding and the icon fit.</summary>
        public static float TextMaxWidth(bool hasIcon)
        {
            return MaxWidth - Padding * 2f - (hasIcon ? IconSize + IconGap : 0f);
        }

        public static float ClampTextWidth(float measuredWidth, bool hasIcon)
        {
            if (measuredWidth < 0f)
            {
                return 0f;
            }
            float max = TextMaxWidth(hasIcon);
            return measuredWidth > max ? max : measuredWidth;
        }

        /// <summary>
        /// Card width: padding + optional icon column + clamped label width, then the
        /// shared extra-space factor (R18 S5) applied on top.
        /// </summary>
        public static float CardWidth(float measuredTextWidth, bool hasIcon)
        {
            float width = Padding * 2f + (hasIcon ? IconSize + IconGap : 0f)
                + ClampTextWidth(measuredTextWidth, hasIcon);
            if (width < MinWidth)
            {
                return ExtraWidth(MinWidth);
            }
            return ExtraWidth(width > MaxWidth ? MaxWidth : width);
        }

        /// <summary>Card height grows with the label line count.</summary>
        public static float CardHeight(int lineCount)
        {
            int lines = lineCount < 1 ? 1 : lineCount;
            float height = VerticalPadding * 2f + lines * LineHeight;
            return height < MinHeight ? MinHeight : height;
        }
    }

    /// <summary>
    /// Pure lane layout for Work Control card flows: body mode reserves a phantom
    /// slot that shifts following cards along the axis, line mode keeps the cards
    /// in place and only marks the insertion boundary.
    /// </summary>
    public static class UiDragLane
    {
        /// <summary>Ghost boundary in the visible sequence once the dragged card is hidden.</summary>
        public static int VisibleGhostIndex(int targetIndex, int draggedIndex)
        {
            if (targetIndex < 0)
            {
                return UiDragGap.NoGap;
            }
            return draggedIndex >= 0 && targetIndex > draggedIndex ? targetIndex - 1 : targetIndex;
        }

        /// <summary>Drawn slot of a visible card: body mode shifts cards at/after the gap.</summary>
        public static int SlotFor(int visibleIndex, int ghostIndex, bool bodyMode)
        {
            return bodyMode ? UiDragGap.ShiftedIndex(visibleIndex, ghostIndex) : visibleIndex;
        }

        /// <summary>Drawn slots before the add control, including the phantom body slot.</summary>
        public static int SlotCount(int visibleCardCount, int ghostIndex, bool bodyMode)
        {
            return visibleCardCount + (bodyMode && ghostIndex != UiDragGap.NoGap ? 1 : 0);
        }
    }

    /// <summary>
    /// Pure Work Control card gestures: right-click removes the card; a plain
    /// left press starts the reorder drag. Double-click is not a remove gesture.
    /// </summary>
    public static class UiDragCardGesture
    {
        public const int LeftButton = 0;
        public const int RightButton = 1;

        public static bool IsRemove(int button, int clickCount)
        {
            return button == RightButton;
        }

        public static bool IsDragStart(int button, int clickCount)
        {
            return button == LeftButton && clickCount < 2;
        }
    }

    /// <summary>
    /// Pure schedule brush paint gesture: both left (paint) and right (erase)
    /// buttons paint while held; middle click does nothing. Painting has no
    /// destination slot, so it uses the shared drag state for press/release
    /// cleanup without a body gap or insertion line visual.
    /// </summary>
    public static class UiDragPaintGesture
    {
        public const int LeftButton = 0;
        public const int RightButton = 1;

        public static bool IsPaintButton(int button)
        {
            return button == LeftButton || button == RightButton;
        }

        public static bool IsErase(int button)
        {
            return button == RightButton;
        }
    }

    /// <summary>
    /// Non-interactive card mirror used inside floating drag previews. It draws
    /// the same fill, icon, labels and border state as <see cref="UiCard"/> but
    /// never resolves hover from the cursor and never consumes clicks, so the
    /// floating preview keeps its real state color while following the mouse.
    /// </summary>
    public static class UiCardPreview
    {
        public static void Draw(Rect rect, string label, string? subLabel = null,
            Texture2D? icon = null, Color? state = null, bool selected = false,
            Color? labelColor = null, Color? fill = null)
        {
            Widgets.DrawBoxSolid(rect, fill ?? UiColors.Card);
            UiBorder.Draw(rect, UiBorderStyle.Standard, selected, false, state);
            Rect content = UiInset.All(rect, UiSpacing.RowPadding);
            float x = content.x;
            if (icon != null)
            {
                float iconSize = Mathf.Min(content.height - UiSpacing.Pad, 28f);
                GUI.DrawTexture(new Rect(content.x,
                    content.y + (content.height - iconSize) / 2f, iconSize, iconSize), icon);
                x += iconSize + UiSpacing.RowPadding;
            }
            float textWidth = Mathf.Max(0f, content.xMax - x);
            float lineHeight = Text.LineHeight;
            bool twoLines = !string.IsNullOrEmpty(subLabel)
                && content.height >= lineHeight * 2f;
            TextAnchor previousAnchor = Text.Anchor;
            Text.Anchor = TextAnchor.UpperLeft;
            Color? previousLabelColor = null;
            if (labelColor.HasValue)
            {
                previousLabelColor = GUI.color;
                GUI.color = labelColor.Value;
            }
            if (string.IsNullOrEmpty(subLabel))
            {
                float top = content.y + Mathf.Max(0f, (content.height - lineHeight) * 0.5f);
                Widgets.LabelEllipses(new Rect(x, top, textWidth, lineHeight), label);
            }
            else if (twoLines)
            {
                float top = content.y + Mathf.Max(0f, (content.height - lineHeight * 2f) * 0.5f);
                Widgets.LabelEllipses(new Rect(x, top, textWidth, lineHeight), label);
                Widgets.LabelEllipses(new Rect(x, top + lineHeight, textWidth, lineHeight), subLabel!);
            }
            else
            {
                float top = content.y + Mathf.Max(0f, (content.height - lineHeight) * 0.5f);
                Widgets.LabelEllipses(new Rect(x, top, textWidth, lineHeight),
                    label + " · " + subLabel);
            }
            if (previousLabelColor.HasValue)
            {
                GUI.color = previousLabelColor.Value;
            }
            Text.Anchor = previousAnchor;
        }
    }

    /// <summary>
    /// Shared drag visuals: floating card under the cursor, midpoint insertion
    /// rule, and the axis-agnostic destination preview that draws either an
    /// insertion line or a phantom destination slot.
    /// </summary>
    public static class UiDragGhost
    {
        private const float BodyRowRatio = 1.6f;

        /// <summary>
        /// Optional provider the consuming mod assigns to its own destination
        /// preview setting; returning null (or leaving the provider unset) keeps
        /// the framework default (body previews on), which matches the previous
        /// missing-setting fallback.
        /// </summary>
        public static Func<bool?>? DestinationBodyProvider { get; set; }

        /// <summary>
        /// Optional provider the consuming mod assigns to its own Work Control
        /// destination preview setting; returning null (or leaving the provider
        /// unset) keeps the framework default (body previews on).
        /// </summary>
        public static Func<bool?>? WorkControlDestinationBodyProvider { get; set; }

        /// <summary>
        /// Current player choice for destination previews: phantom slot body when
        /// the consumer's apparel drag gap setting is on, insertion line only when
        /// off.
        /// </summary>
        public static bool DestinationBodyEnabled =>
            DestinationBodyProvider?.Invoke() ?? true;

        /// <summary>
        /// Work Control card/palette destination preview: phantom body when the
        /// Work Control drag setting is on (independent from the apparel setting),
        /// insertion line only when off.
        /// </summary>
        public static bool WorkControlDestinationBodyEnabled =>
            WorkControlDestinationBodyProvider?.Invoke() ?? true;

        /// <summary>
        /// Gap index the list has to reserve for the current drag, or -1 when the
        /// destination stays a line (setting off) or no target is hovered.
        /// </summary>
        public static int GapIndex(UiDragState? drag, bool bodyMode)
        {
            if (!bodyMode || drag == null || !drag.Active || drag.TargetIndex < 0)
            {
                return UiDragGap.NoGap;
            }
            return UiDragGap.InsertIndex(drag.TargetIndex, drag.TargetBefore);
        }

        /// <summary>
        /// Midpoint insertion rule on a single axis: the first half of the anchor
        /// inserts before it, the second half (including the exact midpoint) after.
        /// </summary>
        public static bool IsBefore(float cursor, float start, float length)
        {
            return UiDragMidpoint.IsBefore(cursor, start, length);
        }

        /// <summary>
        /// Midpoint insertion rule on an anchor rect. The axis is the insertion
        /// LINE orientation: a <see cref="UiDragAxis.Vertical"/> line sits beside the
        /// card, so it splits the horizontal flow on cursor.x; a
        /// <see cref="UiDragAxis.Horizontal"/> line sits above/below the row, so it
        /// splits the vertical stack on cursor.y.
        /// </summary>
        public static bool IsBefore(Rect anchor, UiDragAxis axis, Vector2 cursor)
        {
            return axis == UiDragAxis.Vertical
                ? IsBefore(cursor.x, anchor.x, anchor.width)
                : IsBefore(cursor.y, anchor.y, anchor.height);
        }

        /// <summary>
        /// Floating drag card under the cursor, shaped to the dragged element: the
        /// label sits inside the card (multi-line labels stack) and the width
        /// follows the measured text between sensible min/max bounds; the optional
        /// icon sits on the left. A positive <paramref name="preferredSize"/> (for
        /// example the lane card size) overrides the measured shape.
        /// <paramref name="preview"/> is the exact-content hook: when supplied, the
        /// caller draws the mirror of the real card (fill, border color, icon,
        /// name, count/priority/badges) inside <c>card</c>; the default label and
        /// border are skipped so the preview owns them. Existing callers keep the
        /// default shaped icon/label card by leaving it null.
        /// </summary>
        public static void DrawFloating(Texture2D? icon, string label, Vector2 mouse,
            Vector2 preferredSize = default(Vector2), Action<Rect>? preview = null,
            string? tooltip = null)
        {
            GameFont previousFont = Text.Font;
            TextAnchor previousAnchor = Text.Anchor;
            bool previousWrap = Text.WordWrap;
            Color previousColor = GUI.color;

            Text.Font = GameFont.Tiny;
            Text.WordWrap = false;
            string text = label ?? "";
            bool hasIcon = icon != null;
            bool measureWidth = preferredSize.x <= 0f;
            bool measureHeight = preferredSize.y <= 0f;
            bool multiline = text.Contains('\n');
            string[]? lines = null;
            float measured = 0f;
            if (measureWidth)
            {
                if (multiline)
                {
                    lines = text.Split('\n');
                    for (int i = 0; i < lines.Length; i++)
                    {
                        float width = Text.CalcSize(lines[i]).x;
                        if (width > measured)
                        {
                            measured = width;
                        }
                    }
                }
                else
                {
                    measured = Text.CalcSize(text).x;
                }
            }

            float cardWidth = measureWidth
                ? UiDragCardLayout.CardWidth(measured, hasIcon)
                : UiDragCardLayout.ExtraWidth(preferredSize.x);
            float cardHeight = measureHeight
                ? UiDragCardLayout.CardHeight(UiDragCardLayout.LineCount(text))
                : preferredSize.y;
            Rect card = new Rect(mouse.x + UiSpacing.LargeGap, mouse.y + UiSpacing.LargeGap, cardWidth, cardHeight);

            GUI.color = new Color(1f, 1f, 1f, 0.82f);
            Widgets.DrawBoxSolid(card, new Color(0.08f, 0.08f, 0.08f, 0.9f));
            if (preview != null)
            {
                // The preview mirrors the real card/row, so restore the caller's
                // font/wrap/anchor instead of leaving the measurement font active.
                Text.Font = previousFont;
                Text.WordWrap = previousWrap;
                Text.Anchor = previousAnchor;
                GUI.color = new Color(1f, 1f, 1f, 0.95f);
                preview(card);
                GUI.color = previousColor;
                Text.WordWrap = previousWrap;
                Text.Anchor = previousAnchor;
                Text.Font = previousFont;
                if (!string.IsNullOrEmpty(tooltip))
                {
                    TooltipHandler.TipRegion(card, tooltip);
                }
                return;
            }
            UiBorder.Draw(card, true);

            GUI.color = new Color(1f, 1f, 1f, 0.95f);
            float contentX = card.x + UiDragCardLayout.Padding;
            if (icon != null)
            {
                float iconSize = Mathf.Min(card.height - UiSpacing.RowPadding, UiDragCardLayout.IconSize);
                Rect iconRect = new Rect(contentX,
                    card.y + Mathf.Max(0f, (card.height - iconSize) * 0.5f),
                    Mathf.Max(0f, iconSize), Mathf.Max(0f, iconSize));
                GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit, true);
                contentX = iconRect.xMax + UiDragCardLayout.IconGap;
            }

            if (!string.IsNullOrEmpty(text))
            {
                Rect textRect = new Rect(contentX, card.y,
                    Mathf.Max(0f, card.xMax - UiDragCardLayout.Padding - contentX), card.height);
                Text.Anchor = TextAnchor.MiddleLeft;
                if (!multiline)
                {
                    float blockY = card.y
                        + Mathf.Max(0f, (card.height - UiDragCardLayout.LineHeight) * 0.5f);
                    Widgets.LabelEllipses(new Rect(textRect.x, blockY,
                        textRect.width, UiDragCardLayout.LineHeight), text);
                }
                else
                {
                    string[] drawLines = lines ?? text.Split('\n');
                    float blockHeight = drawLines.Length * UiDragCardLayout.LineHeight;
                    float blockY = card.y + Mathf.Max(0f, (card.height - blockHeight) * 0.5f);
                    for (int i = 0; i < drawLines.Length; i++)
                    {
                        if (drawLines[i].Length == 0)
                        {
                            continue;
                        }
                        Widgets.LabelEllipses(new Rect(textRect.x,
                            blockY + i * UiDragCardLayout.LineHeight,
                            textRect.width, UiDragCardLayout.LineHeight), drawLines[i]);
                    }
                }
            }

            GUI.color = previousColor;
            Text.WordWrap = previousWrap;
            Text.Anchor = previousAnchor;
            Text.Font = previousFont;
            if (!string.IsNullOrEmpty(tooltip))
            {
                TooltipHandler.TipRegion(card, tooltip);
            }
        }

        private static void DrawInsertion(Rect anchor, UiDragAxis axis, bool before)
        {
            Rect slot = axis == UiDragAxis.Vertical
                ? new Rect((before ? anchor.x : anchor.xMax) - 3f,
                    anchor.y + UiSpacing.Pad, 6f, Mathf.Max(0f, anchor.height - UiSpacing.Small))
                : new Rect(anchor.x + UiSpacing.Pad,
                    (before ? anchor.y : anchor.yMax) - 3f,
                    Mathf.Max(0f, anchor.width - UiSpacing.Small), 6f);
            Color previous = GUI.color;
            GUI.color = new Color(0.35f, 0.85f, 0.45f, 0.95f);
            Widgets.DrawBoxSolid(slot, GUI.color);
            UiBorder.Draw(slot);
            GUI.color = previous;
        }

        /// <summary>
        /// Empty placeholder card for any drag destination slot. Uses the shared
        /// preview fill and state border so every list and slot shows the same
        /// phantom body.
        /// </summary>
        public static void DrawSlot(Rect rect, Color? fill = null, Color? state = null)
        {
            Widgets.DrawBoxSolid(rect, fill ?? UiColors.PreviewFill);
            UiBorder.Draw(rect, UiBorderStyle.Standard, false, false,
                state ?? UiColors.AvailableHighlight);
        }

        /// <summary>
        /// Axis-agnostic destination preview. Line mode draws the insertion line
        /// on the hovered element. Body mode draws the dragged item's body
        /// (translucent preview fill, clean border, icon and label) inside the gap
        /// slot the list reserved for it; the following items have already been
        /// shifted along the axis by the list layout, so axis and before are
        /// ignored and rect already sits at the insertion point.
        /// </summary>
        public static void DrawDestination(Rect rect, UiDragAxis axis, bool before,
            bool bodyMode, Texture2D? icon = null, string? label = null,
            string? tooltip = null)
        {
            if (!bodyMode)
            {
                DrawInsertion(rect, axis, before);
                if (!string.IsNullOrEmpty(tooltip))
                {
                    TooltipHandler.TipRegion(rect, tooltip);
                }
                return;
            }

            DrawSlot(rect);
            DrawBodyContent(rect, icon, label);
            if (!string.IsNullOrEmpty(tooltip))
            {
                TooltipHandler.TipRegion(rect, tooltip);
            }
        }

        private static void DrawBodyContent(Rect slot, Texture2D? icon, string? label)
        {
            Color previous = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, 0.85f);
            if (slot.width > slot.height * BodyRowRatio)
            {
                float iconSize = Mathf.Min(slot.height - UiSpacing.RowPadding, UiSpacing.IconLarge);
                Rect iconRect = new Rect(slot.x + 5f,
                    slot.y + Mathf.Max(0f, (slot.height - iconSize) * 0.5f),
                    iconSize, iconSize);
                if (icon != null)
                {
                    GUI.DrawTexture(iconRect, icon, ScaleMode.ScaleToFit, true);
                }
                if (!string.IsNullOrEmpty(label))
                {
                    TextAnchor previousAnchor = Text.Anchor;
                    Text.Anchor = TextAnchor.MiddleLeft;
                    Widgets.LabelEllipses(new Rect(iconRect.xMax + UiSpacing.RowPadding, slot.y,
                        Mathf.Max(0f, slot.xMax - iconRect.xMax - UiSpacing.Medium), slot.height), label!);
                    Text.Anchor = previousAnchor;
                }
            }
            else
            {
                if (icon != null)
                {
                    GUI.DrawTexture(slot.ContractedBy(UiSpacing.RowPadding), icon, ScaleMode.ScaleToFit, true);
                }
                if (!string.IsNullOrEmpty(label))
                {
                    GameFont previousFont = Text.Font;
                    TextAnchor previousAnchor = Text.Anchor;
                    Text.Font = GameFont.Tiny;
                    Text.Anchor = TextAnchor.LowerCenter;
                    Widgets.LabelEllipses(new Rect(slot.x + UiSpacing.Micro, slot.yMax - 17f,
                        Mathf.Max(0f, slot.width - UiSpacing.Pad), 16f), label!);
                    Text.Anchor = previousAnchor;
                    Text.Font = previousFont;
                }
            }
            GUI.color = previous;
        }
    }
}
