using Verse;

namespace Abysmal.Framework.Localization
{
    /// <summary>Keyed framework UI text with an English fallback.</summary>
    public static class AbysmalFrameworkText
    {
        public static string T(string key, string fallback)
        {
            string translated = key.Translate();
            return string.IsNullOrEmpty(translated) || translated == key ? fallback : translated;
        }
    }
}
