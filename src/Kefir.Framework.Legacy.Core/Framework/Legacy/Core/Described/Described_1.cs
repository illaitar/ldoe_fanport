// PORTED_CLASS: Framework.Legacy.Core.Described.Described`1
using Framework.Legacy.Core.Identified;

namespace Framework.Legacy.Core.Described
{
    public abstract class Described<T> : Identified.Identified, IDescribed<T>, IIdentified
    {
        protected readonly T _description;

        public T Description
        {
            // PORTED_RVA: 0x82c8cfc
            get => _description;
        }

        // PORTED_RVA: 0x82c8ccc
        protected Described(string id, T description)
            : base(id)
        {
            _description = description;
        }
    }
}
