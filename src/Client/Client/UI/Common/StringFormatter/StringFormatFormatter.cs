namespace Client.UI.Common.StringFormatter
{
    public class StringFormatFormatter : IStringFormatter
    {
        private readonly string _formatString;

        public StringFormatFormatter(string formatString)
        {
            _formatString = formatString;
        }

        public string Format(string input)
        {
            return string.Format(_formatString, input);
        }
    }
}
