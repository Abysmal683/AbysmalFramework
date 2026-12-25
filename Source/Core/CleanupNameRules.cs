using System;
using System.Globalization;

namespace Abysmal.Framework.Core
{
    /// <summary>
    /// Shared pure backup-name timestamp/counter formatting and validation for
    /// the global and inside-save cleanup rules. Each rule keeps its own prefix,
    /// token and extension semantics.
    /// </summary>
    public static class CleanupNameRules
    {
        public const string TimestampFormat = "yyyyMMddHHmmssfff";

        public static string FormatTimestampCounter(DateTime utcNow, int counter)
        {
            DateTime stamp = utcNow.Kind == DateTimeKind.Local
                ? utcNow.ToUniversalTime()
                : utcNow;
            int suffix = counter < 0 ? 0 : counter;
            return stamp.ToString(TimestampFormat, CultureInfo.InvariantCulture)
                + "-" + suffix.ToString(CultureInfo.InvariantCulture);
        }

        public static bool IsValidTimestampCounter(string? stamp, string? counter)
        {
            if (string.IsNullOrEmpty(stamp) || string.IsNullOrEmpty(counter))
            {
                return false;
            }
            if (stamp!.Length != TimestampFormat.Length
                || !AllDigits(stamp)
                || !AllDigits(counter))
            {
                return false;
            }
            return DateTime.TryParseExact(stamp, TimestampFormat,
                CultureInfo.InvariantCulture, DateTimeStyles.None, out _);
        }

        public static bool AllDigits(string? text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }
            for (int i = 0; i < text!.Length; i++)
            {
                if (text[i] < '0' || text[i] > '9')
                {
                    return false;
                }
            }
            return true;
        }
    }
}

