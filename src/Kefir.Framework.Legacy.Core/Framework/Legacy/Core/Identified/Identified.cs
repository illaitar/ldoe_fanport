// PORTED_CLASS: Framework.Legacy.Core.Identified.Identified
namespace Framework.Legacy.Core.Identified
{
    public abstract class Identified : IIdentified
    {
        private readonly string _id;

        public string Id
        {
            // PORTED_RVA: 0x88ed9e4
            get => _id;
        }

        // PORTED_RVA: 0x88e43c4
        protected Identified(string id)
        {
            _id = id;
        }
    }
}
