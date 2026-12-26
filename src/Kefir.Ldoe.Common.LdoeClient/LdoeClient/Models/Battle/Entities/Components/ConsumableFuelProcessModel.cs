// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Components.ConsumableFuelProcessModel
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;

namespace LdoeClient.Models.Battle.Entities.Components
{
    public class ConsumableFuelProcessModel : BaseProcessModel, IFuelProcessModel, IProcessModel, IListener
    {
        private readonly ILongField _ts;
        private readonly ILongField _fuelTime;
        private readonly ILongField _fuelPeriod;

        // PORTED_RVA: 0x8a50e40
        public override long RemainingTime
        {
            get
            {
                if (InProgress)
                {
                    return _fuelTime.Value - _timers.Now + _ts.Value;
                }

                return _fuelTime.Value;
            }
        }

        // PORTED_RVA: 0x8a51060
        public override bool IsProcessStarted
        {
            get
            {
                return _timers.Now < _endTime;
            }
        }

        // PORTED_RVA: 0x8a51110
        public override bool InProgress
        {
            get
            {
                return _ts.Value > 0;
            }
        }

        // PORTED_RVA: 0x8a5131c
        public long FuelPeriod
        {
            get
            {
                return _fuelPeriod.Value;
            }
        }

        // PORTED_RVA: 0x8a50de0
        public ConsumableFuelProcessModel(ITimers timers, ILongField ts, ILongField fuelTime, ILongField fuelPeriod)
            : base(timers)
        {
            _ts = ts;
            _fuelTime = fuelTime;
            _fuelPeriod = fuelPeriod;
        }

        // PORTED_RVA: 0x8a511c0
        private void OnTsChanged(string entityId, long oldValue, long newValue)
        {
            TryStart();
        }

        // PORTED_RVA: 0x8a51318
        private void OnFuelTimeChanged(string entityId, long oldValue, long newValue)
        {
            TryStart();
        }

        // PORTED_RVA: 0x8a511c4
        private void TryStart()
        {
            if (InProgress)
            {
                Start(_ts.Value + _fuelTime.Value);
            }
            else
            {
                Stop();
            }
        }

        // PORTED_RVA: 0x8a513c0
        public override void AddListener()
        {
            if (InProgress)
            {
                Start(_ts.Value + _fuelTime.Value);
            }

            _ts.ValueChanged += OnTsChanged;
            _fuelTime.ValueChanged += OnFuelTimeChanged;
        }

        // PORTED_RVA: 0x8a5163c
        public override void RemoveListener()
        {
            _ts.ValueChanged -= OnTsChanged;
            _fuelTime.ValueChanged -= OnFuelTimeChanged;
        }
    }
}
