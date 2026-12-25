using UnityEngine;

namespace Abysmal.Framework.UI.Layout
{
    /// <summary>
    /// Shared UI colors for Ordered Work panels. Keep visual decisions here rather
    /// than duplicating literal Color values across partial views.
    /// </summary>
    public static class UiColors
    {
        public static readonly Color PanelBody = new Color(0.13f, 0.14f, 0.17f, 1f);
        public static readonly Color ColumnBackground = new Color(0.10f, 0.10f, 0.12f, 0.45f);
        public static readonly Color ColumnHeaderBackground = new Color(0.20f, 0.25f, 0.30f, 0.45f);
        public static readonly Color DisabledText = new Color(0.55f, 0.55f, 0.55f, 0.7f);
        public static readonly Color DisabledButtonBackground = new Color(0.32f, 0.26f, 0.16f, 1f);
        public static readonly Color DisabledButtonBorder = new Color(0.45f, 0.40f, 0.28f, 1f);
        public static readonly Color WarningText = new Color(1f, 0.75f, 0.35f, 1f);
        public static readonly Color PrimaryState = new Color(0.95f, 0.80f, 0.30f, 1f);
        // R24 S19: border color of an active WorkType row (the state layer of the
        // Work tab rows; selection only raises its thickness).
        public static readonly Color ActiveState = new Color(0.55f, 0.88f, 0.42f, 0.95f);
        public static readonly Color BorderDefault = new Color(0.42f, 0.44f, 0.48f, 1f);
        // N18: near-black border for personal items Clean would discard.
        public static readonly Color ExtraDark = new Color(0.05f, 0.05f, 0.07f, 1f);
        public static readonly Color AvailableHighlight = new Color(0.38f, 0.85f, 0.42f, 1f);
        public static readonly Color SelectionGreen = new Color(0.40f, 0.90f, 0.45f, 1f);
        public static readonly Color CompareBlue = new Color(0.38f, 0.70f, 1f, 1f);
        public static readonly Color CompareBlueFill = new Color(0.38f, 0.70f, 1f, 0.35f);
        public static readonly Color SafeZoneInvalid = new Color(0.86f, 0.30f, 0.26f, 1f);
        public static readonly Color PreviewFill = new Color(0.38f, 0.85f, 0.42f, 0.22f);
        public static readonly Color PreviewWarningFill = new Color(1f, 0.75f, 0.35f, 0.22f);
        public static readonly Color RowZebra = new Color(1f, 1f, 1f, 0.035f);
        public static readonly Color ConfirmDanger = new Color(0.86f, 0.30f, 0.26f, 1f);
        public static readonly Color Forced = new Color(0.86f, 0.30f, 0.26f, 1f);
        public static readonly Color EmptyColumn = new Color(0.18f, 0.18f, 0.20f, 1f);
        public static readonly Color SectionSeparator = new Color(0.60f, 0.63f, 0.68f, 0.95f);
        public static readonly Color Card = new Color(0.14f, 0.15f, 0.18f, 0.95f);
    }
}

