// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Components.TimeFuelProcessModel
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;

namespace LdoeClient.Models.Battle.Entities.Components
{
    public class TimeFuelProcessModel : BaseProcessModel, IFuelProcessModel, IProcessModel, IListener
    {
        private readonly ILongField _fuelTs;
        private readonly ILongField _fuelPeriod;

        // PORTED_RVA: 0x8a580f8
        public override long RemainingTime
        {
            get
            {
                long remaining = _fuelTs.Value - _timers.Now;
                return remaining > 0 ? remaining : 0;
            }
        }

        // PORTED_RVA: 0x8a58220
        public override bool IsProcessStarted
        {
            get
            {
                return _timers.Now < _endTime;
            }
        }

        // PORTED_RVA: 0x8a582d0
        public override bool InProgress
        {
            get
            {
                return RemainingTime > 0;
            }
        }

        // PORTED_RVA: 0x8a58300
        public long FuelPeriod
        {
            get
            {
                return _fuelPeriod.Value;
            }
        }

        // PORTED_RVA: 0x8a580b4
        public TimeFuelProcessModel(ITimers timers, ILongField fuelTs, ILongField fuelPeriod)
            : base(timers)
        {
            _fuelTs = fuelTs;
            _fuelPeriod = fuelPeriod;
        }

        // PORTED_RVA: 0x8a582f4
        private void OnValueChanged(string entityId, long oldValue, long newValue)
        {
            Start(newValue);
        }

        // PORTED_RVA: 0x8a583a4
        public override void AddListener()
        {
            if (InProgress)
            {
                Start(_fuelTs.Value);
            }

            _fuelTs.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x8a5851c
        public override void RemoveListener()
        {
            _fuelTs.ValueChanged -= OnValueChanged;
        }
    }
}
