// PORTED_CLASS: LdoeClient.Models.GlobalMap.MapPointModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.GlobalMap.Road;
using Models.Model.MapPoint;

namespace LdoeClient.Models.GlobalMap
{
    public class MapPointModel : IMapPointModel
    {
        private readonly IMapPointDescription _description;
        private readonly INow _now;
        private readonly IUserModel _userModel;
        private readonly List<IReadOnlyRoadModel> _currentRoads = new List<IReadOnlyRoadModel>();
        private readonly List<IReadOnlyRoadModel> _targetRoads = new List<IReadOnlyRoadModel>();
        private IMapPoint _serverModel;
        private MapPointState _state;
        private bool _isTimer;
        private bool _isLocked;

        // PORTED_RVA: 0x8995a44
        // PORTED_RVA: 0x8995ae0
        public event Action DataChanged;

        // PORTED_RVA: 0x8995b7c
        // PORTED_RVA: 0x8995c2c
        public event Action<bool, bool> ActiveChanged;

        // PORTED_RVA: 0x8995cdc
        // PORTED_RVA: 0x8995d78
        public event Action EmptinessChanged;

        // PORTED_RVA: 0x8995e14
        // PORTED_RVA: 0x8995eb0
        public event Action StateChanged;

        // PORTED_RVA: 0x8995f4c
        // PORTED_RVA: 0x8995fe8
        public event Action TimerStarted;

        // PORTED_RVA: 0x8996084
        // PORTED_RVA: 0x8996120
        public event Action TimerCompleted;

        // PORTED_RVA: 0x89961bc
        // PORTED_RVA: 0x8996258
        public event Action TimerTicked;

        // PORTED_RVA: 0x89977b8
        private bool IsLocked => _description.LockTs > 0 && _description.LockTs <= _now.Get;

        // PORTED_RVA: 0x8997958
        private bool IsClanCheck => !_description.IsClanRequired || _userModel.HasClan;

        // PORTED_RVA: 0x8996d60
        public bool IsActive => (_description.IsAvailable || (_serverModel != null && _serverModel.IsActive)) && IsClanCheck && !IsLocked;

        // PORTED_RVA: 0x8997a88
        public BattleEmptiness Emptiness => _serverModel != null ? _serverModel.Emptiness : BattleEmptiness.Full;

        // PORTED_RVA: 0x8997b38
        public IMapPointDescription Description => _description;

        // PORTED_RVA: 0x8997b40
        public MapPointState State => _state;

        // PORTED_RVA: 0x8997b48
        private long Ts => _serverModel != null ? _serverModel.Ts : 0L;

        // PORTED_RVA: 0x8996f0c
        public long TimeLeft => Ts - (long)_now.Get;

        // PORTED_RVA: 0x89962f4
        public MapPointModel(IMapPointDescription description, INow now, IUserModel userModel)
        {
            _description = description;
            _now = now;
            _userModel = userModel;
            _state = MapPointState.Inactive;
        }

        // PORTED_RVA: 0x89963f0
        public void MonoUpdate()
        {
            if (_serverModel != null)
            {
                if (_description.LockTs > 0 && !_isLocked && _description.LockTs <= _now.Get)
                {
                    UpdateState();
                    _isLocked = true;
                }
                UpdateTime();
            }
        }

        // PORTED_RVA: 0x8996708
        public void SetModel(IMapPoint serverModel)
        {
            ClearListeners();
            _serverModel = serverModel;
            _serverModel.ActiveChanged += OnIsActiveChanged;
            _serverModel.EmptinessChanged += OnEmptinessChanged;
            _serverModel.TsChanged += OnTsChanged;
            UpdateState();
            CallDataChanged();
        }

        // PORTED_RVA: 0x8996c44
        public void ClearModel()
        {
            ClearListeners();
            StopTimer();
            SetState(MapPointState.Inactive);
            CallDataChanged();
        }

        // PORTED_RVA: 0x89969ac
        private void ClearListeners()
        {
            if (_serverModel != null)
            {
                _serverModel.ActiveChanged -= OnIsActiveChanged;
                _serverModel.EmptinessChanged -= OnEmptinessChanged;
                _serverModel.TsChanged -= OnTsChanged;
                _serverModel = null;
            }
        }

        // PORTED_RVA: 0x8996d08
        private void OnIsActiveChanged(IMapPoint mapPoint, bool oldValue, bool newValue)
        {
            if (oldValue != newValue)
            {
                UpdateState();
                CallActiveChanged(IsActive);
            }
        }

        // PORTED_RVA: 0x8996ea8
        private void CallActiveChanged(bool isActive)
        {
            ActiveChanged?.Invoke(!isActive, isActive);
        }

        // PORTED_RVA: 0x8996ed4
        private void OnEmptinessChanged(IMapPoint mapPoint, byte oldValue, byte newValue)
        {
            if (oldValue != newValue)
            {
                EmptinessChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x8996efc
        private void OnTsChanged(IMapPoint mapPoint, long oldValue, long newValue)
        {
            if (oldValue != newValue)
            {
                UpdateTime();
            }
        }

        // PORTED_RVA: 0x8996698
        private void UpdateTime()
        {
            if (!_isTimer)
            {
                if (TimeLeft > 0)
                {
                    _isTimer = true;
                    TimerStarted?.Invoke();
                }
            }
            else if (TimeLeft > 0)
            {
                TimerTicked?.Invoke();
            }
            else
            {
                _isTimer = false;
                TimerCompleted?.Invoke();
            }
        }

        // PORTED_RVA: 0x8996cbc
        private void StopTimer()
        {
            _isTimer = false;
            TimerCompleted?.Invoke();
        }

        // PORTED_RVA: 0x8996c28
        private void CallDataChanged()
        {
            DataChanged?.Invoke();
        }

        // PORTED_RVA: 0x8996fd8
        public void AddCurrentRoad(IReadOnlyRoadModel road)
        {
            _currentRoads.Add(road);
            UpdateState();
        }

        // PORTED_RVA: 0x8997088
        public void AddTargetRoad(IReadOnlyRoadModel road)
        {
            _targetRoads.Add(road);
            UpdateState();
        }

        // PORTED_RVA: 0x8997138
        public bool Contains(IReadOnlyRoadModel road)
        {
            return _currentRoads.Contains(road) || _targetRoads.Contains(road);
        }

        // PORTED_RVA: 0x89971b8
        public void RemoveRoad(IReadOnlyRoadModel road)
        {
            bool removed = false;
            if (_currentRoads.Contains(road))
            {
                _currentRoads.Remove(road);
                removed = true;
            }
            if (_targetRoads.Contains(road))
            {
                _targetRoads.Remove(road);
                removed = true;
            }
            if (removed)
            {
                UpdateState();
            }
        }

        // PORTED_RVA: 0x899729c
        private bool IsTransitionTarget()
        {
            foreach (var road in _targetRoads)
            {
                if (road.IsVisible)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x8997444
        private bool HasUsers()
        {
            foreach (var road in _currentRoads)
            {
                if (road.IsVisible && !road.InTransition)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x89965b8
        private void UpdateState()
        {
            if (IsActive)
            {
                SetState(MapPointState.Active);
                UpdateTime();
            }
            else if (IsTransitionTarget() || HasUsers())
            {
                StopTimer();
                SetState(MapPointState.InactiveButShow);
            }
            else
            {
                StopTimer();
                SetState(MapPointState.Inactive);
            }
        }

        // PORTED_RVA: 0x8996cdc
        private void SetState(MapPointState state)
        {
            if (_state != state)
            {
                _state = state;
                StateChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x8997660
        public bool IsEnable(IReadOnlyRoadModel playerRoad, string currentPointId)
        {
            if (!IsActive || playerRoad.InTransition)
            {
                return false;
            }
            return !string.Equals(currentPointId, _description.Id);
        }
    }
}
