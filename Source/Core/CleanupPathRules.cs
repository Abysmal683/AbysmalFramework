using System;
using System.IO;

namespace Abysmal.Framework.Core
{
    /// <summary>
    /// Shared pure path validation used by the global and inside-save cleanup
    /// rules: rooted directory normalization with caller-supplied error copy and
    /// direct-child path checks against a normalized parent directory.
    /// </summary>
    public static class CleanupPathRules
    {
        public static StringComparison PathComparison =>
            OperatingSystem.IsWindows()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;

        public static bool TryNormalizeRootedDirectory(string? path,
            string emptyError, string invalidCharactersError,
            string notRootedError, string invalidError,
            out string normalized, out string error)
        {
            normalized = "";
            error = "";
            if (string.IsNullOrWhiteSpace(path))
            {
                error = emptyError;
                return false;
            }
            if (path!.Contains('\0'))
            {
                error = invalidCharactersError;
                return false;
            }
            try
            {
                if (!Path.IsPathRooted(path))
                {
                    error = notRootedError;
                    return false;
                }
                string full = Path.GetFullPath(path);
                if (full.Length == 0)
                {
                    error = invalidError;
                    return false;
                }
                normalized = Path.TrimEndingDirectorySeparator(full);
                return true;
            }
            catch (Exception exception)
            {
                error = exception.Message;
                return false;
            }
        }

        public static bool TryGetDirectChildPath(string? normalizedParent,
            string? path, out string fullPath, out string fileName, out string error)
        {
            fullPath = "";
            fileName = "";
            error = "";
            if (string.IsNullOrWhiteSpace(normalizedParent)
                || string.IsNullOrWhiteSpace(path))
            {
                return false;
            }
            try
            {
                string full = Path.GetFullPath(path!);
                string? parent = Path.GetDirectoryName(full);
                if (parent == null
                    || !string.Equals(parent, normalizedParent, PathComparison))
                {
                    return false;
                }
                fullPath = full;
                fileName = Path.GetFileName(full);
                return true;
            }
            catch (Exception exception)
            {
                error = exception.Message;
                return false;
            }
        }
    }
}

