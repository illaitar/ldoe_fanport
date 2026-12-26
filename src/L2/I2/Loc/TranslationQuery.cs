// PORTED_CLASS: I2.Loc.TranslationQuery

namespace I2.Loc
{
    public struct TranslationQuery
    {
        public string OrigText;
        public string Text;
        public string LanguageCode;
        public string[] TargetLanguagesCode;
        public string[] Results;
        public string[] Tags;
    }
}
