// PORTED_CLASS: Framework.Legacy.Resource.Expiring.ExpiringResource
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Resource;

namespace Framework.Legacy.Resource.Expiring
{
    public class ExpiringResource : Resource<IExpiringResourceDescription>
    {
        public event ResourceChangedHandler TsChanged;
        private readonly LongProperty _ts = new LongProperty("ts");

        // PORTED_RVA: 0x8904c5c
        public ExpiringResource(string id, IEntity entity, IExpiringResourceDescription description)
            : base(id, entity, description)
        {
            _data.AddProperty(_ts);
            _ts.Updated += OnTsUpdated;
        }

        // PORTED_RVA: 0x89057f8
        private void OnTsUpdated(long oldValue, long newValue)
        {
            CallTsChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8905824
        private void CallTsChanged(long oldValue, long newValue)
        {
            TsChanged?.Invoke(this, oldValue, newValue);
        }

        public override long Amount
        {
            // PORTED_RVA: 0x8905850
            get
            {
                long now = _entity.Context.Timers.Now;
                long begin = _description.Begin;
                long period = _description.Period;
                if ((_ts.Value - begin) / period < (now - begin) / period)
                {
                    Amount = 0;
                }
                return _amount.Value;
            }
            // PORTED_RVA: 0x8905b20
            set
            {
                long oldTs = _ts.Value;
                _ts.Value = _entity.Context.Timers.Now;
                CallTsChanged(oldTs, _ts.Value);
                long oldAmount = _amount.Value;
                _amount.Value = value;
                CallAmountChanged(oldAmount, value);
            }
        }

        // PORTED_RVA: 0x8905d6c
        public long Ts => _ts.Value;
    }
}
