// PORTED_CLASS: LdoeClient.Controllers.Time.SimulationTimeController
using Framework.Legacy.Core.Now;
using LdoeClient.Utils;

namespace LdoeClient.Controllers.Time
{
    public class SimulationTimeController : IController
    {
        private readonly ISetNow _clientNow;
        private readonly LatencyController _latencyController;
        private readonly int _serverTick;
        private readonly SmoothChangeValue _interpolationSmooth;
        private readonly GoodUpdatesValue _qualityUpdates;
        private readonly int _minDelay;
        private readonly int _maxDelay;
        private long _simulationTs;
        private long _interpolationTime;
        private long _lastSimulationTs;
        private long _targetDelay;
        private readonly SimulationDelayController _delayController;

        public long InterpolationTime
        {
            // PORTED_RVA: 0x8a7bd5c
            get => _interpolationTime;
        }

        public long SimulationTs
        {
            // PORTED_RVA: 0x8a7bd64
            get => _simulationTs;
        }

        public long LastSimulationTs
        {
            // PORTED_RVA: 0x8a7bd6c
            get => _lastSimulationTs;
        }

        public long Delay
        {
            // PORTED_RVA: 0x8a7bd74
            get => _delayController.SmoothValue;
        }

        public GoodUpdatesValue QualityUpdates
        {
            // PORTED_RVA: 0x8a7bd98
            get => _qualityUpdates;
        }

        // PORTED_RVA: 0x8a7b708
        public SimulationTimeController(INow now, ISetNow clientNow, LatencyController latencyController, long smoothAmplitude, float smoothPeriod, int serverTick)
        {
            _clientNow = clientNow;
            _latencyController = latencyController;
            _serverTick = serverTick;
            _minDelay = serverTick;
            _maxDelay = serverTick * 2;
            _targetDelay = serverTick;
            _delayController = new SimulationDelayController(now, 3000L, smoothAmplitude, smoothPeriod);
            _delayController.SetDelay(_targetDelay);
            _interpolationSmooth = new SmoothChangeValue(now, CalcInterpolationTime(), smoothAmplitude, smoothPeriod);
            _simulationTs = (long)_clientNow.Get - _interpolationSmooth.Value;
            _qualityUpdates = new GoodUpdatesValue(clientNow, 3000L);
        }

        // PORTED_RVA: 0x8a7b97c
        public void Update()
        {
            _delayController.Update();
            _qualityUpdates.Update();
            _interpolationSmooth.SetTargetValue(CalcInterpolationTime());
            _interpolationSmooth.Update();
            _interpolationTime = _interpolationSmooth.Value;
            UpdateTs();
        }

        // PORTED_RVA: 0x8a7b9e0
        private void UpdateTs()
        {
            long ts = (long)_clientNow.Get - _interpolationTime;
            if (ts > _lastSimulationTs)
            {
                _lastSimulationTs = _simulationTs;
                _simulationTs = ts;
            }
        }

        // PORTED_RVA: 0x8a7bab8
        public void BattleInit()
        {
            Reset();
            _targetDelay = _minDelay;
            _delayController.SetDelay(_targetDelay);
            _simulationTs = (long)_clientNow.Get - _interpolationSmooth.Value;
            _lastSimulationTs = _simulationTs;
            _qualityUpdates.Add(1L);
        }

        // PORTED_RVA: 0x8a7bcb8
        public void BattleUpdate(long serverTs)
        {
            UpdateTs();
            long diff = serverTs - (_simulationTs + _serverTick);
            _targetDelay -= diff;
            ClampTargetDelay();
            _delayController.SetDelay(_targetDelay);
            _qualityUpdates.Add(diff >= 0L ? 1L : 0L);
        }

        // PORTED_RVA: 0x8a7bd38
        private void ClampTargetDelay()
        {
            if (_targetDelay > _maxDelay)
            {
                _targetDelay = _maxDelay;
            }
            else if (_targetDelay < _minDelay)
            {
                _targetDelay = _minDelay;
            }
        }

        // PORTED_RVA: 0x8a7b940
        private long CalcInterpolationTime()
        {
            return _delayController.SmoothValue + _latencyController.Average / 2L;
        }

        // PORTED_RVA: 0x8a7bbb8
        public void Reset()
        {
            _delayController.Reset();
            _qualityUpdates.Reset();
            _interpolationSmooth.Reset();
            _lastSimulationTs = 0L;
            _simulationTs = (long)_clientNow.Get - _interpolationSmooth.Value;
        }

        // PORTED_RVA: 0x8a7bda0
        public void Activate()
        {
            _delayController.Activate();
        }

        // PORTED_RVA: 0x8a7bdb4
        public void Deactivate()
        {
            _delayController.Deactivate();
        }
    }
}
