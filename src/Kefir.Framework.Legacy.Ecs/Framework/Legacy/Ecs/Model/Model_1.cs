// PORTED_CLASS: Framework.Legacy.Ecs.Model.Model`1
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;

namespace Framework.Legacy.Ecs.Model
{
    public abstract class Model<T> : Replicated<T>, IModel, IProperty, IIdentified where T : class, IProperty
    {
        protected readonly IEntity _entity;

        // PORTED_RVA: 0x7471a34
        protected Model(IEntity entity, T property)
            : base(property)
        {
            _entity = entity;
        }
    }
}
