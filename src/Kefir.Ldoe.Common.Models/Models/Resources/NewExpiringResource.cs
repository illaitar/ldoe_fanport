// PORTED_CLASS: Models.Resources.NewExpiringResource
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Expiring;

namespace Models.Resources
{
    public class NewExpiringResource : Resource<IExpiringResourceDescription>, IResourceWithMaximum, IResource, IDescribedModel<IResourceDescription>, IModel, IProperty, IIdentified, IDescribed<IResourceDescription>
    {
        private readonly LongProperty _ts = new LongProperty("ts", 0L);

        // PORTED_RVA: 0x8af5554
        public long Maximum => _description.Maximum;

        public override long Amount
        {
            // PORTED_RVA: 0x8af55f4
            get
            {
                long now = _entity.Context.Timers.Now;
                long begin = _description.Begin;
                long period = _description.Period;
                if ((now - begin) / period > (_ts.Value - begin) / period)
                {
                    Amount = 0L;
                }
                return _amount.Value;
            }
            // PORTED_RVA: 0x8af58c4
            set
            {
                _ts.Value = _entity.Context.Timers.Now;
                long oldAmount = _amount.Value;
                _amount.Value = value;
                CallAmountChanged(oldAmount, value);
            }
        }

        // PORTED_RVA: 0x8adc7d4
        public NewExpiringResource(string id, IEntity entity, IExpiringResourceDescription description)
            : base(id, entity, description)
        {
            _data.AddProperty(_ts);
        }
    }
}
