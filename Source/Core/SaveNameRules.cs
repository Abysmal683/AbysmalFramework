using System;
using System.Collections.Generic;
using System.IO;

namespace Abysmal.Framework.Core
{
    public enum SaveNameError
    {
        None = 0,
        Empty = 1,
        ControlCharacter = 2,
        InvalidCharacter = 3,
        ReservedDeviceName = 4,
        TrailingDotOrSpace = 5
    }

    /// <summary>
    /// Result of shared save-dialog name validation. Names are exact
    /// (case-sensitive variants are allowed) and outer whitespace is trimmed.
    /// </summary>
    public readonly struct SaveNameValidation
    {
        public string NormalizedName { get; }
        public SaveNameError Error { get; }
        public string Reason { get; }
        public bool IsValid { get { return Error == SaveNameError.None; } }

        private SaveNameValidation(string normalizedName, SaveNameError error, string reason)
        {
            NormalizedName = normalizedName ?? "";
            Error = error;
            Reason = reason ?? "";
        }

        public static SaveNameValidation Valid(string? normalizedName)
        {
            return new SaveNameValidation(normalizedName ?? "", SaveNameError.None, "none");
        }

        public static SaveNameValidation Invalid(string? normalizedName, SaveNameError error)
        {
            return new SaveNameValidation(normalizedName ?? "", error, ReasonFor(error));
        }

        public static string ReasonFor(SaveNameError error)
        {
            switch (error)
            {
                case SaveNameError.None:
                    return "none";
                case SaveNameError.Empty:
                    return "empty";
                case SaveNameError.ControlCharacter:
                    return "control-character";
                case SaveNameError.InvalidCharacter:
                    return "invalid-character";
                case SaveNameError.ReservedDeviceName:
                    return "reserved-device-name";
                case SaveNameError.TrailingDotOrSpace:
                    return "trailing-dot-or-space";
                default:
                    return "invalid-character";
            }
        }
    }

    /// <summary>
    /// Shared exact-name validation for save/export dialogs and templates.
    /// Deterministic and pure: trims outer whitespace, rejects empty names,
    /// control characters, invalid filename symbols (including the Windows set
    /// on every platform), reserved Windows device names and trailing dots.
    /// Case variants and inner spaces are valid and never folded.
    /// </summary>
    public static class SaveNameRules
    {
        private static readonly char[] WindowsInvalidFileNameChars =
        {
            '<', '>', ':', '"', '/', '\\', '|', '?', '*'
        };

        private static readonly HashSet<string> ReservedDeviceNames = BuildReservedDeviceNames();

        public static SaveNameValidation Validate(string? raw)
        {
            string normalized = (raw ?? "").Trim();
            if (normalized.Length == 0)
            {
                return SaveNameValidation.Invalid(normalized, SaveNameError.Empty);
            }

            char[] platformInvalid = Path.GetInvalidFileNameChars();
            for (int i = 0; i < normalized.Length; i++)
            {
                char value = normalized[i];
                if (char.IsControl(value))
                {
                    return SaveNameValidation.Invalid(normalized, SaveNameError.ControlCharacter);
                }
                if (IsInvalidFileNameChar(value, platformInvalid))
                {
                    return SaveNameValidation.Invalid(normalized, SaveNameError.InvalidCharacter);
                }
            }

            char last = normalized[normalized.Length - 1];
            if (last == '.' || last == ' ')
            {
                return SaveNameValidation.Invalid(normalized, SaveNameError.TrailingDotOrSpace);
            }
            if (IsReservedDeviceName(normalized))
            {
                return SaveNameValidation.Invalid(normalized, SaveNameError.ReservedDeviceName);
            }
            return SaveNameValidation.Valid(normalized);
        }

        public static bool IsValid(string? raw)
        {
            return Validate(raw).IsValid;
        }

        public static bool TryValidate(string? raw, out string normalizedName)
        {
            SaveNameValidation result = Validate(raw);
            normalizedName = result.NormalizedName;
            return result.IsValid;
        }

        public static bool IsReservedDeviceName(string? name)
        {
            string normalized = (name ?? "").Trim();
            if (normalized.Length == 0)
            {
                return false;
            }
            int dotIndex = normalized.IndexOf('.');
            string stem = dotIndex >= 0 ? normalized.Substring(0, dotIndex) : normalized;
            stem = stem.TrimEnd(' ');
            return stem.Length > 0 && ReservedDeviceNames.Contains(stem);
        }

        private static bool IsInvalidFileNameChar(char value, char[] platformInvalid)
        {
            for (int i = 0; i < WindowsInvalidFileNameChars.Length; i++)
            {
                if (WindowsInvalidFileNameChars[i] == value)
                {
                    return true;
                }
            }
            for (int i = 0; i < platformInvalid.Length; i++)
            {
                if (platformInvalid[i] == value)
                {
                    return true;
                }
            }
            return false;
        }

        private static HashSet<string> BuildReservedDeviceNames()
        {
            HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "CON", "PRN", "AUX", "NUL"
            };
            for (int i = 1; i <= 9; i++)
            {
                names.Add("COM" + i);
                names.Add("LPT" + i);
            }
            return names;
        }
    }
}

