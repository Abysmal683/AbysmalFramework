using System;
using Abysmal.Framework.Core;

namespace Abysmal.Framework.UI.Layout
{
    /// <summary>
    /// Pure evaluated state of a shared save-dialog name field.
    /// </summary>
    public struct SaveNameFieldState
    {
        public string NormalizedName;
        public SaveNameError Error;
        public bool NameValid;
        public bool UniqueValid;

        public bool IsValid => NameValid && UniqueValid;
    }

    /// <summary>
    /// Shared name-field rules: wraps <see cref="SaveNameRules"/> with optional
    /// uniqueness and blank-name handling so every save/export/import dialog uses
    /// the same validation, red border and disabled-action decision.
    /// </summary>
    public static class SaveNameFieldRules
    {
        public static SaveNameFieldState Evaluate(string? raw, Func<string, bool>? isUnique,
            bool allowEmpty = false)
        {
            string trimmed = (raw ?? "").Trim();
            if (trimmed.Length == 0 && allowEmpty)
            {
                return new SaveNameFieldState
                {
                    NormalizedName = "",
                    Error = SaveNameError.None,
                    NameValid = true,
                    UniqueValid = true
                };
            }

            SaveNameValidation validation = SaveNameRules.Validate(raw);
            bool unique = validation.IsValid
                && (isUnique == null || isUnique(validation.NormalizedName));
            return new SaveNameFieldState
            {
                NormalizedName = validation.NormalizedName,
                Error = validation.Error,
                NameValid = validation.IsValid,
                UniqueValid = unique
            };
        }

        public static bool CanSubmit(string? raw, Func<string, bool>? isUnique,
            bool allowEmpty = false)
        {
            return Evaluate(raw, isUnique, allowEmpty).IsValid;
        }

        public static string ErrorKey(SaveNameError error)
        {
            switch (error)
            {
                case SaveNameError.Empty:
                    return "Abysmal.Framework.Name.Error.Empty";
                case SaveNameError.ControlCharacter:
                    return "Abysmal.Framework.Name.Error.ControlCharacter";
                case SaveNameError.InvalidCharacter:
                    return "Abysmal.Framework.Name.Error.InvalidCharacter";
                case SaveNameError.ReservedDeviceName:
                    return "Abysmal.Framework.Name.Error.ReservedDeviceName";
                case SaveNameError.TrailingDotOrSpace:
                    return "Abysmal.Framework.Name.Error.TrailingDotOrSpace";
                default:
                    return "";
            }
        }
    }
}

