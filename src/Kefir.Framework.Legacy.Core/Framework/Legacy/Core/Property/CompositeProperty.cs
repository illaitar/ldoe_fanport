// PORTED_CLASS: Framework.Legacy.Core.Property.CompositeProperty
using Framework.Legacy.Core.Identified;

namespace Framework.Legacy.Core.Property
{
    public abstract class CompositeProperty : Property, IProperty, IIdentified
    {
        // PORTED_RVA: 0x88e823c
        // PORTED_RVA: 0x88e82d8
        public event UpdatedHandler Updated;

        // PORTED_RVA: 0x88e5dc0
        protected CompositeProperty(string id)
            : base(id)
        {
        }

        public abstract T AddProperty<T>(T property) where T : IProperty;

        // PORTED_RVA: 0x88e6628
        protected void CallUpdated()
        {
            Updated?.Invoke();
        }
    }
}
