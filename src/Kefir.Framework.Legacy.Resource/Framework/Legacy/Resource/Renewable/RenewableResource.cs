// PORTED_CLASS: Framework.Legacy.Resource.Renewable.RenewableResource
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Resource;

namespace Framework.Legacy.Resource.Renewable
{
    public class RenewableResource : Resource<IRenewableResourceDescription>
    {
        private readonly LongProperty _ts = new LongProperty("ts");

        // PORTED_RVA: 0x8904a60
        public RenewableResource(string id, IEntity entity, IRenewableResourceDescription description)
            : base(id, entity, description)
        {
            _data.AddProperty(_ts);
        }

        public override long Amount
        {
            // PORTED_RVA: 0x8904ec8
            get
            {
                Recount();
                return _amount.Value;
            }
            // PORTED_RVA: 0x89052b8
            set
            {
                Recount();
                long maximum = _description.Maximum;
                if (value < maximum && _amount.Value >= maximum)
                {
                    _ts.Value = _entity.Context.Timers.Now;
                }
                Set(value);
            }
        }

        // PORTED_RVA: 0x89055c8
        public long Ts
        {
            get
            {
                Recount();
                return _ts.Value;
            }
        }

        // PORTED_RVA: 0x8905530
        private void Set(long value)
        {
            long oldAmount = _amount.Value;
            _amount.Value = value;
            CallAmountChanged(oldAmount, value);
        }

        // PORTED_RVA: 0x8904f18
        private void Recount()
        {
            long now = _entity.Context.Timers.Now;
            long maximum = _description.Maximum;
            long recoveryTime = _description.RecoveryTime;
            long currentAmount = _amount.Value;
            if (currentAmount >= maximum)
            {
                return;
            }
            long delta = now - _ts.Value;
            if (delta < recoveryTime)
            {
                return;
            }
            long count = delta / recoveryTime;
            long newAmount = currentAmount + count * _description.RecoveryStep;
            if (newAmount >= maximum)
            {
                newAmount = maximum;
            }
            _ts.Value = now - (delta - count * recoveryTime);
            Set(newAmount);
        }
    }
}
