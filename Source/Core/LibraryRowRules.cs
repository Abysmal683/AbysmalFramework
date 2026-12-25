using System;
using System.Globalization;

namespace Abysmal.Framework.Core
{
    /// <summary>
    /// Pure formatting for global library rows: name plus a deterministic
    /// invariant date with a localized fallback, and a name/date/hint tooltip
    /// that never exposes preset or snapshot content. RimWorld/UI adapters own
    /// the fallback text and action hints.
    /// </summary>
    public static class LibraryRowRules
    {
        public const string DateFormat = "yyyy-MM-dd HH:mm";

        public static string FormatDate(string? raw, string fallback)
        {
            string value = (raw ?? "").Trim();
            if (value.Length == 0)
            {
                return fallback ?? "";
            }
            if (DateTime.TryParse(value, CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind, out DateTime parsed))
            {
                return parsed.ToLocalTime().ToString(DateFormat,
                    CultureInfo.InvariantCulture);
            }
            return fallback ?? "";
        }

        public static string RowText(string? name, string? rawDate, string fallback)
        {
            string label = name ?? "";
            string date = FormatDate(rawDate, fallback);
            if (label.Length == 0)
            {
                return date;
            }
            return date.Length == 0 ? label : label + " · " + date;
        }

        public static string Tooltip(string? name, string? rawDate, string fallback,
            string? hint)
        {
            string label = name ?? "";
            string date = FormatDate(rawDate, fallback);
            string body;
            if (label.Length == 0)
            {
                body = date;
            }
            else if (date.Length == 0)
            {
                body = label;
            }
            else
            {
                body = label + "\n" + date;
            }
            if (!string.IsNullOrEmpty(hint))
            {
                body = body.Length == 0 ? hint! : body + "\n" + hint;
            }
            return body;
        }
    }
}

