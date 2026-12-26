// PORTED_CLASS: LdoeClient.Utils.TextReplacer
using System.Text.RegularExpressions;

namespace LdoeClient.Utils
{
    public static class TextReplacer
    {
        // PORTED_RVA: 0x8924560
        public static string FilterSpaces(string input)
        {
            return new Regex("\\s+", RegexOptions.IgnoreCase).Replace(input, " ");
        }
    }
}
