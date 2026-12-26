// PORTED_CLASS: Models.HealCounter.HealCounter
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace Models.HealCounter
{
    public class HealCounter : global::Framework.Legacy.Ecs.Model.Model, IHealCounter, IModel, IProperty, IIdentified
    {
        // PORTED_RVA: 0x8c13df8
        public HealCounter(string id, IEntity entity)
            : base(id, entity)
        {
        }
    }
}
