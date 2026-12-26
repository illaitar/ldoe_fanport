// PORTED_CLASS: Framework.Legacy.Resource.Static.StaticResource
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Resource;

namespace Framework.Legacy.Resource.Static
{
    public class StaticResource : Resource<IStaticResourceDescription>
    {
        // PORTED_RVA: 0x89047c8
        public StaticResource(string id, IEntity entity, IStaticResourceDescription description)
            : base(id, entity, description)
        {
        }

        public override long Amount
        {
            // PORTED_RVA: 0x8904de8
            get
            {
                return _amount.Value;
            }
            // PORTED_RVA: 0x8904e30
            set
            {
                long oldAmount = _amount.Value;
                _amount.Value = value;
                CallAmountChanged(oldAmount, value);
            }
        }
    }
}
