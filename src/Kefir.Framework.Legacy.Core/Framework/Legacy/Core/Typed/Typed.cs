// PORTED_CLASS: Framework.Legacy.Core.Typed.Typed
using Framework.Legacy.Core.Identified;

namespace Framework.Legacy.Core.Typed
{
    public abstract class Typed : Identified.Identified, ITyped, IIdentified
    {
        private readonly string _type;

        public string Type
        {
            // PORTED_RVA: 0x88e43f4
            get => _type;
        }

        // PORTED_RVA: 0x88e4380
        protected Typed(string id, string type)
            : base(id)
        {
            _type = type;
        }
    }
}
