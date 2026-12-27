using System.Collections.Generic;
using System.Linq;

namespace BelowTheCity.UI
{
    /// <summary>Capital letters as in Turkish (i -> İ, ı -> I). The invariant upper case gives "ALTıNDA".</summary>
    public static class TurkishText
    {
        private static readonly HashSet<string> English = new HashSet<string> { "station", "district", "mission", "city" };   // place names that stay English

        public static string Upper(string text) => string.IsNullOrEmpty(text) ? text : string.Join(" ", text.Split(' ').Select(Word));

        private static string Word(string w) =>
            English.Contains(w.ToLowerInvariant()) ? w.ToUpperInvariant() : w.Replace('i', 'İ').Replace('ı', 'I').ToUpperInvariant();
    }
}
