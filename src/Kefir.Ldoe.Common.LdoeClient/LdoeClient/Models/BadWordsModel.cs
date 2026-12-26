// PORTED_CLASS: LdoeClient.Models.BadWordsModel
using System.Text.RegularExpressions;
using LdoeClient.Utils;

namespace LdoeClient.Models
{
    public class BadWordsModel : IBadWordsModel
    {
        private readonly string _badWordsRegexp;

        // PORTED_RVA: 0x8942e64
        public BadWordsModel(string badWordsRegexp)
        {
            _badWordsRegexp = badWordsRegexp;
        }

        // PORTED_RVA: 0x8942e94
        // PORTED_RVA: 0x8943074
        public string Filter(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            return new Regex(_badWordsRegexp, RegexOptions.IgnoreCase).Replace(
                TextReplacer.FilterSpaces(text),
                match => new string('*', match.Length));
        }
    }
}
