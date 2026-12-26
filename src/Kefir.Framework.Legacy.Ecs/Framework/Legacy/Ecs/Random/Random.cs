// PORTED_CLASS: Framework.Legacy.Ecs.Random.Random
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace Framework.Legacy.Ecs.Random
{
    public class Random : DescribedModel<LongProperty, IRandomDescription>, IRandom, IDescribedModel<IRandomDescription>, IModel, IProperty, IIdentified, IDescribed<IRandomDescription>
    {
        // PORTED_RVA: 0x88f50a0
        public Random(string id, IEntity entity, IRandomDescription description)
            : base(entity, description, new LongProperty(id, 0L))
        {
        }
    }
}
