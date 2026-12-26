namespace Assets.Core.Manager.ConnectionInitializers
{
    public class ProdConnectionConfigUrlParametrizer : IConfigUrlParametrizer
    {
        private readonly GameManager _manager;

        public ProdConnectionConfigUrlParametrizer(GameManager manager)
        {
            _manager = manager;
        }

        public string Beautify(string url)
        {
            return string.Format("{0}?version={1}", url, _manager.TsNow.Now);
        }
    }
}
