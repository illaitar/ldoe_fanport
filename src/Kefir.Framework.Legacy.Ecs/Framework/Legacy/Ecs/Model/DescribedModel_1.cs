// PORTED_CLASS: Framework.Legacy.Ecs.Model.DescribedModel`1
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;

namespace Framework.Legacy.Ecs.Model
{
    public abstract class DescribedModel<TDescription> : DescribedModel<DictionaryProperty, TDescription>
    {
        // PORTED_RVA: 0x82c89a4
        protected DescribedModel(string id, IEntity entity, TDescription description)
            : base(entity, description, new DictionaryProperty(id))
        {
        }
    }
}
