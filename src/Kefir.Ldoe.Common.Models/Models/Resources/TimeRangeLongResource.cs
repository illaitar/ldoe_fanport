// PORTED_CLASS: Models.Resources.TimeRangeLongResource
using System;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;

namespace Models.Resources
{
    public class TimeRangeLongResource : Resource<ITimeRangeLongResourceDescription>
    {
        private readonly LongProperty _tsProperty = new LongProperty("ts", 0L);

        public override long Amount
        {
            // PORTED_RVA: 0x8af60a4
            get
            {
                if (!IsInRange)
                {
                    _amount.Value = _description.Maximum;
                }
                else if (_tsProperty.Value < _description.BeginTs || _tsProperty.Value > _description.EndTs)
                {
                    _amount.Value = 0L;
                    _tsProperty.Value = _entity.Context.Timers.Now;
                }
                return _amount.Value;
            }
            // PORTED_RVA: 0x8af67f8
            set
            {
                long oldAmount = _amount.Value;
                _amount.Value = Math.Min(value, _description.Maximum);
                CallAmountChanged(oldAmount, _amount.Value);
            }
        }

        // PORTED_RVA: 0x8af6434
        private bool IsInRange => _entity.Context.Timers.Now >= _description.BeginTs && _entity.Context.Timers.Now <= _description.EndTs;

        // PORTED_RVA: 0x8adba5c
        public TimeRangeLongResource(string id, IEntity entity, ITimeRangeLongResourceDescription description)
            : base(id, entity, description)
        {
            _data.AddProperty(_tsProperty);
        }
    }
}
