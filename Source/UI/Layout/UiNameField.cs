using System;
using Abysmal.Framework.Localization;
using RimWorld;
using UnityEngine;
using Verse;

namespace Abysmal.Framework.UI.Layout
{
    /// <summary>
    /// Shared reusable name field: draws the label/tooltip/text field and a red
    /// border when validation fails, plus the temporary reject message helper.
    /// Shared by save/export/import dialogs through <see cref="UiPresetDialog"/>.
    /// </summary>
    public static class UiNameField
    {
        public static void Draw(Rect rect, ref string name, string? tooltip = null,
            bool invalid = false)
        {
            if (!string.IsNullOrEmpty(tooltip))
            {
                TooltipHandler.TipRegion(rect, tooltip);
            }
            name = Widgets.TextField(rect, name ?? "");
            if (invalid)
            {
                UiBorder.Draw(rect, UiBorderStyle.Standard, selected: true,
                    hovered: false, state: UiColors.SafeZoneInvalid);
            }
        }

        public static void DrawLabeled(Rect row, ref string name, string? label,
            float labelWidth, string? tooltip = null, bool invalid = false)
        {
            Rect field = row;
            if (!string.IsNullOrEmpty(label) && labelWidth > 0f)
            {
                Rect labelRect = new Rect(row.x, row.y, labelWidth, row.height);
                UiText.DrawRowText(labelRect, label ?? "");
                field = new Rect(row.x + labelWidth + UiSpacing.Pad, row.y,
                    Mathf.Max(0f, row.width - labelWidth - UiSpacing.Pad), row.height);
            }
            Draw(field, ref name, tooltip, invalid);
        }

        public static string ErrorMessage(SaveNameFieldState state, string? duplicateMessage)
        {
            if (!state.NameValid)
            {
                string key = SaveNameFieldRules.ErrorKey(state.Error);
                string fallback = string.IsNullOrEmpty(key)
                    ? "Invalid name."
                    : "Enter a valid name.";
                return AbysmalFrameworkText.T(key, fallback);
            }
            if (!state.UniqueValid)
            {
                return duplicateMessage ?? "";
            }
            return "";
        }

        public static void ShowTemporaryNameError(string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return;
            }
            Messages.Message(message, MessageTypeDefOf.RejectInput, false);
        }
    }
}

