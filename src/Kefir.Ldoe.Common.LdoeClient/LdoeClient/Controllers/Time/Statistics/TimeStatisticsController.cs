// PORTED_CLASS: LdoeClient.Controllers.Time.Statistics.TimeStatisticsController
using Framework.Legacy.Core.Now;
using LdoeClient.Utils;

namespace LdoeClient.Controllers.Time.Statistics
{
    public class TimeStatisticsController : ITimeStatisticsController, IController
    {
        private readonly ISetNow _setNow;
        private readonly SimulationTimeController _simulationTimeController;
        private readonly long _serverTick;
        private readonly PeriodAverageValue _updateDelayTime;
        private readonly PeriodAverageValue _updateReserveTime;
        private readonly RateValue _lateUpdates;
        private readonly RateValue _extrapolateFrames;
        private long _lastServerTs;

        public PeriodAverageValue UpdateDelayTime
        {
            // PORTED_RVA: 0x8a7de08
            get => _updateDelayTime;
        }

        public PeriodAverageValue UpdateReserveTime
        {
            // PORTED_RVA: 0x8a7de10
            get => _updateReserveTime;
        }

        public RateValue LateUpdates
        {
            // PORTED_RVA: 0x8a7de18
            get => _lateUpdates;
        }

        public RateValue ExtrapolateFrames
        {
            // PORTED_RVA: 0x8a7de20
            get => _extrapolateFrames;
        }

        // PORTED_RVA: 0x8a7c1f4
        public TimeStatisticsController(ISetNow setNow, SimulationTimeController simulationTimeController, long period, long serverTick)
        {
            _setNow = setNow;
            _simulationTimeController = simulationTimeController;
            _serverTick = serverTick;
            _updateDelayTime = new PeriodAverageValue(_setNow, period);
            _updateReserveTime = new PeriodAverageValue(_setNow, period);
            _lateUpdates = new RateValue(_setNow, period);
            _extrapolateFrames = new RateValue(_setNow, period);
        }

        // PORTED_RVA: 0x8a7dc34
        public void Update()
        {
            _updateDelayTime.Update();
            _updateReserveTime.Update();
            if (_simulationTimeController.SimulationTs >= _lastServerTs)
            {
                _extrapolateFrames.Add(1L);
            }
        }

        // PORTED_RVA: 0x8a7dc98
        public void BattleUpdate(long serverTs)
        {
            _updateDelayTime.Set((long)_setNow.Get - serverTs);
            long reserveTs = serverTs - _serverTick;
            _updateReserveTime.Set(reserveTs - _simulationTimeController.SimulationTs);
            if (reserveTs < _simulationTimeController.LastSimulationTs)
            {
                _lateUpdates.Add(1L);
            }
            _lastServerTs = serverTs;
        }

        // PORTED_RVA: 0x8a7ddb0
        public void Reset()
        {
            _updateDelayTime.Reset();
            _updateReserveTime.Reset();
            _lateUpdates.Reset();
            _extrapolateFrames.Reset();
            _lastServerTs = 0L;
        }

        // PORTED_RVA: 0x8a7de28
        public void Activate()
        {
        }

        // PORTED_RVA: 0x8a7de2c
        public void Deactivate()
        {
        }
    }
}
