using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace Abysmal.Framework.UI.Layout
{
    /// <summary>
    /// Central access to vanilla key bindings. UI code must never hardcode WASD,
    /// digits or modifier keys; KeyPrefs keeps user remaps working.
    /// </summary>
    public static class UiKeyBindings
    {
        public static bool IsDown(KeyBindingDef? def)
        {
            if (def == null || KeyPrefs.KeyPrefsData == null) return false;
            return IsBoundDown(def, KeyPrefs.BindingSlot.A)
                || IsBoundDown(def, KeyPrefs.BindingSlot.B);
        }

        public static bool IsEvent(Event? current, KeyBindingDef? def)
        {
            if (current == null || def == null || KeyPrefs.KeyPrefsData == null)
            {
                return false;
            }
            return IsBoundEvent(current, def, KeyPrefs.BindingSlot.A)
                || IsBoundEvent(current, def, KeyPrefs.BindingSlot.B);
        }

        public static bool QueueOrder => IsDown(KeyBindingDefOf.QueueOrder);

        public static bool Increment10x => IsDown(KeyBindingDefOf.ModifierIncrement_10x);

        public static bool Increment100x => IsDown(KeyBindingDefOf.ModifierIncrement_100x);

        /// <summary>
        /// Actual current key label for a vanilla binding (using its configured
        /// slot A/B fallback), or null when unbound/unavailable.
        /// </summary>
        public static string? BoundKeyLabel(KeyBindingDef? def)
        {
            if (def == null || KeyPrefs.KeyPrefsData == null) return null;
            try
            {
                if (def.MainKey == KeyCode.None) return null;
                string label = def.MainKeyLabel;
                return string.IsNullOrWhiteSpace(label) ? null : label.Trim();
            }
            catch (Exception)
            {
                return null;
            }
        }

        /// <summary>Actual Shift modifier used by vanilla multi-selection.</summary>
        public static bool SelectMultiple => Event.current != null && Event.current.shift;

        /// <summary>
        /// Shared horizontal scroll modifier for every scroll surface: real Shift
        /// (the same semantics as vanilla multi-selection), never the increment
        /// keybindings, whose defaults invert the expected wheel axes.
        /// </summary>
        public static bool HorizontalScroll => SelectMultiple;

        private static bool IsBoundDown(KeyBindingDef def, KeyPrefs.BindingSlot slot)
        {
            KeyCode key = KeyPrefs.KeyPrefsData.GetBoundKeyCode(def, slot);
            return key != KeyCode.None && Input.GetKey(key);
        }

        private static bool IsBoundEvent(Event current, KeyBindingDef def,
            KeyPrefs.BindingSlot slot)
        {
            KeyCode key = KeyPrefs.KeyPrefsData.GetBoundKeyCode(def, slot);
            return key != KeyCode.None && current.keyCode == key;
        }
    }
}
