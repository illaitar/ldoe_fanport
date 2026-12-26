namespace Assets.Core.Manager.ConnectionInitializers
{
    public class UiTestConnectionConfigUrlParametrizer : IConfigUrlParametrizer
    {
        public string Beautify(string url)
        {
            return url;
        }

        public UiTestConnectionConfigUrlParametrizer()
        {
        }
    }
}
