// PORTED_CLASS: Framework.Legacy.Ecs.Model.DescribedModel`2
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;

namespace Framework.Legacy.Ecs.Model
{
    public abstract class DescribedModel<TProperty, TDescription> : Model<TProperty>, IDescribedModel<TDescription>, IModel, IProperty, IIdentified, IDescribed<TDescription> where TProperty : class, IProperty
    {
        protected readonly TDescription _description;

        // PORTED_RVA: 0x82c8bb4
        public TDescription Description => _description;

        // PORTED_RVA: 0x82c8b74
        protected DescribedModel(IEntity entity, TDescription description, TProperty property)
            : base(entity, property)
        {
            _description = description;
        }
    }
}
