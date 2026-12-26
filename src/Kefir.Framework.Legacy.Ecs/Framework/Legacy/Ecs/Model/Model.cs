// PORTED_CLASS: Framework.Legacy.Ecs.Model.Model
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;

namespace Framework.Legacy.Ecs.Model
{
    public abstract class Model : Model<DictionaryProperty>
    {
        // PORTED_RVA: 0x88f7598
        protected Model(string id, IEntity entity)
            : base(entity, new DictionaryProperty(id))
        {
        }
    }
}
