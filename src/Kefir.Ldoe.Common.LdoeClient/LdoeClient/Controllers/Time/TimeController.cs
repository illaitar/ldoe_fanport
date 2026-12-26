// PORTED_CLASS: LdoeClient.Controllers.Time.TimeController
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Value;
using LdoeClient.Controllers.Time.Statistics;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Network;
using LdoeClient.Utils;

namespace LdoeClient.Controllers.Time
{
    public class TimeController : IListener, ITimeController
    {
        private readonly IUdpWrapper _userUdpWrapper;
        private readonly IUdpWrapper _battleUdpWrapper;
        private readonly ISetNow _battleSetNow;
        private readonly ISetNow _userSetNow;
        private readonly INow _realNow;
        private readonly ClientServerShiftController _battleShiftController;
        private readonly ClientServerShiftController _userShiftController;
        private readonly LatencyController _latencyController;
        private readonly SimulationTimeController _simulationTimeController;
        private readonly ITimeStatisticsController _statisticsController;
        private bool _battleConnected;

        private long ClientRealNow
        {
            // PORTED_RVA: 0x8a7c138
            get => (long)_realNow.Get;
        }

        public long InterpolationTime
        {
            // PORTED_RVA: 0x8a7db08
            get => _simulationTimeController.InterpolationTime;
        }

        public long SimulationTime
        {
            // PORTED_RVA: 0x8a7db20
            get => _simulationTimeController.SimulationTs;
        }

        public long SimulationDelay
        {
            // PORTED_RVA: 0x8a7db38
            get => _simulationTimeController.Delay;
        }

        public GoodUpdatesValue QualityUpdates
        {
            // PORTED_RVA: 0x8a7db4c
            get => _simulationTimeController.QualityUpdates;
        }

        public ISetNow BattleNow
        {
            // PORTED_RVA: 0x8a7db64
            get => _battleSetNow;
        }

        public ISetNow UserNow
        {
            // PORTED_RVA: 0x8a7db6c
            get => _userSetNow;
        }

        public long AverageLatency
        {
            // PORTED_RVA: 0x8a7db74
            get => _latencyController.Average;
        }

        public ITimeStatisticsController StatisticsController
        {
            // PORTED_RVA: 0x8a7db88
            get => _statisticsController;
        }

        public long SmoothBattleShift
        {
            // PORTED_RVA: 0x8a7db90
            get => _battleShiftController.SmoothValue;
        }

        public long LastBattleShift
        {
            // PORTED_RVA: 0x8a7dbb4
            get => _battleShiftController.LastValue;
        }

        public long SmoothUserShift
        {
            // PORTED_RVA: 0x8a7dbd8
            get => _userShiftController.SmoothValue;
        }

        public long LastUserShift
        {
            // PORTED_RVA: 0x8a7dbfc
            get => _userShiftController.LastValue;
        }

        // PORTED_RVA: 0x8a7bdc8
        public TimeController(ISetNow battleSetNow, ISetNow userSetNow, INow realNow, IUdpWrapper userUdpWrapper, IUdpWrapper battleUdpWrapper, int serverTick, float clientTick, long statisticsPeriod, bool isStatistic, long shiftPeriod, long shiftAmplitude)
        {
            _battleSetNow = battleSetNow;
            _userSetNow = userSetNow;
            _realNow = realNow;
            _userUdpWrapper = userUdpWrapper;
            _battleUdpWrapper = battleUdpWrapper;
            _battleSetNow.Set(ClientRealNow);
            _userSetNow.Set(ClientRealNow);
            _battleShiftController = new ClientServerShiftController(_realNow, shiftPeriod, shiftAmplitude, clientTick);
            _userShiftController = new ClientServerShiftController(_realNow, shiftPeriod, shiftAmplitude, clientTick);
            _latencyController = new LatencyController(_realNow, 500L);
            _simulationTimeController = new SimulationTimeController(_realNow, _battleSetNow, _latencyController, 4L, clientTick, serverTick);
            if (isStatistic)
            {
                _statisticsController = new TimeStatisticsController(_battleSetNow, _simulationTimeController, statisticsPeriod, serverTick);
            }
            else
            {
                _statisticsController = new EmptyTimeStatisticsController();
            }
        }

        // PORTED_RVA: 0x8a7c368
        public void MonoUpdate()
        {
            UserUpdate();
            if (_battleConnected)
            {
                BattleUpdate();
            }
        }

        // PORTED_RVA: 0x8a7c390
        private void UserUpdate()
        {
            _userShiftController.Update();
            UpdateUserSetNow();
        }

        // PORTED_RVA: 0x8a7c3b4
        private void BattleUpdate()
        {
            _battleShiftController.Update();
            UpdateBattleSetNow();
            _latencyController.Update();
            _simulationTimeController.Update();
            _statisticsController.Update();
        }

        // PORTED_RVA: 0x8a7c614
        public void UpdateSetNows()
        {
            UpdateBattleSetNow();
            UpdateUserSetNow();
        }

        // PORTED_RVA: 0x8a7c62c
        private void OnBattleReceived(IValue value, ICallbacks callbacks)
        {
            if (!_battleConnected)
            {
                ResetBattle();
                _battleConnected = true;
            }
            string key = value[0].AsString();
            if (key == "init")
            {
                InitBattleTimeShift(value[1][0].AsLong());
            }
            else if (key == "update")
            {
                UpdateBattleTimeShift(value[1].TryGetNode(0).AsLong());
            }
        }

        // PORTED_RVA: 0x8a7cb08
        private void InitBattleTimeShift(long serverTime)
        {
            long latency = _latencyController.Average;
            _battleShiftController.SetShift(ClientRealNow - serverTime - latency / 2L);
            UpdateBattleSetNow();
            _simulationTimeController.BattleInit();
            _statisticsController.BattleUpdate(serverTime);
        }

        // PORTED_RVA: 0x8a7cc00
        private void UpdateBattleTimeShift(long serverTime)
        {
            long latency = _latencyController.Average;
            _battleShiftController.SetShift(ClientRealNow - serverTime - latency / 2L);
            UpdateBattleSetNow();
            _simulationTimeController.BattleUpdate(serverTime);
            _statisticsController.BattleUpdate(serverTime);
        }

        // PORTED_RVA: 0x8a7c550
        private void UpdateBattleSetNow()
        {
            _battleSetNow.Set(ClientRealNow - _battleShiftController.SmoothValue);
        }

        // PORTED_RVA: 0x8a7ccfc
        private void OnUserReceived(IValue value, ICallbacks callbacks)
        {
            string key = value[0].AsString();
            if (key == "whole")
            {
                ClientLogger.LogWarningFormat(LogChannel.SYNC_USER_WHOLE, "OnUserReceived => {0}", value);
                ResetUser();
                UpdateUserTimeShift(value[1][0].AsLong());
                UserUpdate();
            }
            else if (key == "ping")
            {
                ClientLogger.LogWarningFormat(LogChannel.SYNC_USER_RECEIVE, "OnUserReceived => {0}", value);
                UpdateUserTimeShift(value[1].AsLong());
            }
            else
            {
                ClientLogger.LogWarningFormat(LogChannel.SYNC_USER_RECEIVE, "OnUserReceived => {0}", value);
            }
        }

        // PORTED_RVA: 0x8a7d1ec
        private void UpdateUserTimeShift(long serverTime)
        {
            long latency = _latencyController.Average;
            _userShiftController.SetShift(ClientRealNow - serverTime - latency / 2L);
            _userShiftController.Update();
        }

        // PORTED_RVA: 0x8a7c48c
        private void UpdateUserSetNow()
        {
            _userSetNow.Set(ClientRealNow - _userShiftController.SmoothValue);
        }

        // PORTED_RVA: 0x8a7d24c
        private void OnLatencyUpdated(int latency)
        {
            if (!_battleConnected)
            {
                ResetBattle();
                _battleConnected = true;
            }
            _latencyController.Set(latency);
        }

        // PORTED_RVA: 0x8a7d29c
        private void OnBattleClosed(string obj)
        {
            _battleConnected = false;
        }

        // PORTED_RVA: 0x8a7d2a4
        private void OnBattleDisconnected()
        {
            _battleConnected = false;
        }

        // PORTED_RVA: 0x8a7ca34
        private void ResetBattle()
        {
            _battleShiftController.Reset();
            _statisticsController.Reset();
            _latencyController.Reset();
            _simulationTimeController.Reset();
        }

        // PORTED_RVA: 0x8a7d1d8
        private void ResetUser()
        {
            _userShiftController.Reset();
        }

        // PORTED_RVA: 0x8a7d2ac
        public void AddListener()
        {
            _userUdpWrapper.RequestReceived += OnUserReceived;
            _battleUdpWrapper.LatencyUpdated += OnLatencyUpdated;
            _battleUdpWrapper.RequestReceived += OnBattleReceived;
            _battleUdpWrapper.Disconnected += OnBattleDisconnected;
            _battleUdpWrapper.Closed += OnBattleClosed;
            _battleShiftController.Activate();
            _latencyController.Activate();
            _simulationTimeController.Activate();
            _statisticsController.Activate();
        }

        // PORTED_RVA: 0x8a7d6d8
        public void RemoveListener()
        {
            _userUdpWrapper.RequestReceived -= OnUserReceived;
            _battleUdpWrapper.LatencyUpdated -= OnLatencyUpdated;
            _battleUdpWrapper.RequestReceived -= OnBattleReceived;
            _battleUdpWrapper.Disconnected -= OnBattleDisconnected;
            _battleUdpWrapper.Closed -= OnBattleClosed;
            _battleShiftController.Deactivate();
            _latencyController.Deactivate();
            _simulationTimeController.Deactivate();
            _statisticsController.Deactivate();
        }
    }
}
