// PORTED_CLASS: Models.Resources.RegionalCoopLimitResource
using System;
using Framework.Legacy.Core.Described;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Expiring;

namespace Models.Resources
{
    public class RegionalCoopLimitResource : Resource<IExpiringResourceDescription>, IResourceWithMaximum, IResource, IDescribedModel<IResourceDescription>, IModel, IProperty, IIdentified, IDescribed<IResourceDescription>
    {
        private readonly LongProperty _period = new LongProperty("period", 0L);
        private readonly LongProperty _carryOver = new LongProperty("carry_over", 0L);

        // PORTED_RVA: 0x8af5ad8
        public long Maximum => _description.Maximum;

        public override long Amount
        {
            // PORTED_RVA: 0x8af5b78
            get
            {
                Actualize();
                return _amount.Value;
            }
            // PORTED_RVA: 0x8af5ca0
            set
            {
                Actualize();
                SetConsumed(value);
            }
        }

        // PORTED_RVA: 0x8adca98
        public RegionalCoopLimitResource(string id, IEntity entity, IExpiringResourceDescription description)
            : base(id, entity, description)
        {
            _data.AddProperty(_period);
            _data.AddProperty(_carryOver);
        }

        // PORTED_RVA: 0x8af5bc8
        private void Actualize()
        {
            long currentPeriod = GetCurrentPeriod();
            if (_period.Value != currentPeriod)
            {
                long carryOver = (_period.Value != 0L) ? Math.Max(0L, Maximum - _amount.Value) : 0L;
                StartNewGeneration(currentPeriod, carryOver);
            }
        }

        // PORTED_RVA: 0x8af6000
        private void StartNewGeneration(long period, long carryOver)
        {
            _period.Value = period;
            _carryOver.Value = carryOver;
            SetConsumed(0L);
        }

        // PORTED_RVA: 0x8af5d6c
        private long GetCurrentPeriod()
        {
            long period = _description.Period;
            if (period <= 0L)
            {
                return 0L;
            }
            return (_entity.Context.Timers.Now - _description.Begin) / period;
        }

        // PORTED_RVA: 0x8af5cc8
        private void SetConsumed(long value)
        {
            long oldAmount = _amount.Value;
            if (oldAmount != value)
            {
                _amount.Value = value;
                CallAmountChanged(oldAmount, value);
            }
        }
    }
}
