// PORTED_CLASS: Assets.Core.Models.Identified.Identified
namespace Assets.Core.Models.Identified
{
    public abstract class Identified : global::Assets.Core.Models.Identified.IIdentified
    {
        protected string _id;

        // PORTED_RVA: 0x5dbe6c0
        public string Id => _id;

        // PORTED_RVA: 0x5dbe688
        protected Identified(string id)
        {
            _id = id;
        }

        // PORTED_RVA: 0x5dbe6b8
        protected Identified()
        {
        }
    }
}
