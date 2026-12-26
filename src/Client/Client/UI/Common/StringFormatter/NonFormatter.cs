namespace Client.UI.Common.StringFormatter
{
    public class NonFormatter : IStringFormatter
    {
        public string Format(string input)
        {
            return input;
        }
    }
}
