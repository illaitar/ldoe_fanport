// PORTED_CLASS: Framework.Legacy.Ecs.String.String
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace Framework.Legacy.Ecs.String
{
    public class String : DescribedModel<StringProperty, IStringDescription>, IString, IDescribedModel<IStringDescription>, IModel, IProperty, IIdentified, IDescribed<IStringDescription>
    {
        // PORTED_RVA: 0x88f5f34
        // PORTED_RVA: 0x88f5fd0
        public event StringChangedHandler StringChanged;

        // PORTED_RVA: 0x88f606c
        public string Value => _data.Value;

        // PORTED_RVA: 0x88f521c
        public String(string id, IEntity entity, IStringDescription description)
            : base(entity, description, new StringProperty(id))
        {
            _data.Updated += OnUpdated;
        }

        // PORTED_RVA: 0x88f60b4
        private void OnUpdated(string oldValue, string newValue)
        {
            CallStringChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x88f60e0
        private void CallStringChanged(string oldValue, string newValue)
        {
            StringChanged?.Invoke(this, oldValue, newValue);
        }
    }
}
