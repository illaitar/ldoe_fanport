// PORTED_CLASS: LdoeClient.Models.GlobalMap.Road.RoadModel
using System;
using Framework.Legacy.Core.Now;
using Models.Model.BattleDescription;
using Models.Model.MapPoint;
using Models.Model.MapTransport;

namespace LdoeClient.Models.GlobalMap.Road
{
    public class RoadModel : IRoadModel, IReadOnlyRoadModel
    {
        private readonly INow _userNow;
        private IGlobalMapUserModel _user;
        private MapMarkerType _markerType;
        private double _lastPosition;
        private double _lastTs;
        private bool _inTransition;

        // PORTED_RVA: 0x899ce20
        // PORTED_RVA: 0x899ced0
        public event Action<IReadOnlyRoadModel, IMapPointDescription, IClientTagModel> Inited;

        // PORTED_RVA: 0x899cf80
        // PORTED_RVA: 0x899d030
        public event Action<IReadOnlyRoadModel, IMapPointDescription, IClientTagModel> Cleared;

        // PORTED_RVA: 0x899d0e0
        // PORTED_RVA: 0x899d190
        public event Action<IReadOnlyRoadModel, bool, bool> InTransitionChanged;

        // PORTED_RVA: 0x899d240
        // PORTED_RVA: 0x899d2f0
        public event Action<IReadOnlyRoadModel, IMapPointDescription, IMapPointDescription> MapPointChanged;

        // PORTED_RVA: 0x899d3a0
        // PORTED_RVA: 0x899d450
        public event Action<IReadOnlyRoadModel, IMapTransportDescription, IMapTransportDescription> MapTransportChanged;

        // PORTED_RVA: 0x899d500
        // PORTED_RVA: 0x899d5b0
        public event Action<IReadOnlyRoadModel> OnlineChanged;

        // PORTED_RVA: 0x899d660
        // PORTED_RVA: 0x899d710
        public event Action<IReadOnlyRoadModel> InBattleChanged;

        // PORTED_RVA: 0x899e83c
        public float Position
        {
            get
            {
                double now = _userNow.Get;
                long endTs = _user.EndTransitionTs;
                double startTs = _lastTs < double.Epsilon ? _user.StartTransitionTs : _lastTs;
                double progress = _lastPosition + ((now - startTs) / (endTs - startTs)) * (1.0 - _lastPosition);
                return Clamp((float)progress, 0f, 1f);
            }
        }

        // PORTED_RVA: 0x899e1e4
        public long TimeLeft => (long)(_user.EndTransitionTs - _userNow.Get);

        // PORTED_RVA: 0x899db98
        public bool InTransition => _user != null && TargetLocation != null;

        // PORTED_RVA: 0x899eaac
        public IMapTransportDescription MapTransport => _user.MapTransport;

        // PORTED_RVA: 0x899dbec
        public IMapPointDescription CurrentLocation => _user.CurrentPoint;

        // PORTED_RVA: 0x899e580
        public IMapPointDescription TargetLocation => _user.TargetPoint;

        // PORTED_RVA: 0x899dc90
        public IClientTagModel Tag => _user.TagModel;

        // PORTED_RVA: 0x899eb50
        public bool IsOnline => _user != null && _user.IsOnline;

        // PORTED_RVA: 0x899e570
        public bool IsEmpty => _user == null;

        // PORTED_RVA: 0x899ec00
        public bool IsPlayer => _markerType == MapMarkerType.Player;

        // PORTED_RVA: 0x899ec10
        public MapMarkerType MarkerType => _markerType;

        // PORTED_RVA: 0x899ec18
        public IBattleDescription Battle => _user.Battle;

        // PORTED_RVA: 0x899ecbc
        public bool InBattle => _user != null && _user.Battle != null;

        // PORTED_RVA: 0x899ed70
        public bool IsVisible => IsOnline && (Battle == null || !Battle.IsSquad);

        // PORTED_RVA: 0x899d7c0
        public RoadModel(INow userNow)
        {
            _userNow = userNow;
        }

        // PORTED_RVA: 0x899d7f0
        public void SetUser(IGlobalMapUserModel user)
        {
            _user = user;
            AddListener();
            _inTransition = InTransition;
            CheckTransition();
            CallInited(CurrentLocation, Tag);
            if (_inTransition)
            {
                CallInTransitionChanged(true);
            }
        }

        // PORTED_RVA: 0x899dd90
        public void SetMarkerType(MapMarkerType markerType)
        {
            _markerType = markerType;
        }

        // PORTED_RVA: 0x899dd98
        public void Clear()
        {
            RemoveListener();
            var location = CurrentLocation;
            var tag = Tag;
            ClearPrediction();
            _user = null;
            _lastPosition = 0.0;
            _lastTs = 0.0;
            CallCleared(location, tag);
        }

        // PORTED_RVA: 0x899e1e0
        public void MonoUpdate()
        {
            CheckTransition();
        }

        // PORTED_RVA: 0x899dbc0
        private void CheckTransition()
        {
            if (_inTransition && TimeLeft < 0)
            {
                PredictEndTransition();
                _inTransition = false;
            }
        }

        // PORTED_RVA: 0x899e42c
        public bool EqualsToRoad(IReadOnlyRoadModel road)
        {
            if (_user != null && CurrentLocation == road.CurrentLocation)
            {
                return TargetLocation == road.TargetLocation;
            }
            return false;
        }

        // PORTED_RVA: 0x899e324
        private void PredictEndTransition()
        {
            _user.PredictEndMovement(_user.TargetPoint);
        }

        // PORTED_RVA: 0x899e110
        private void ClearPrediction()
        {
            _user.ClearMovePrediction();
        }

        // PORTED_RVA: 0x899e624
        private void OnOnlineChanged()
        {
            CallOnlineChanged();
        }

        // PORTED_RVA: 0x899e664
        private void OnInBattleChanged()
        {
            CallInBattleChanged();
        }

        // PORTED_RVA: 0x899dd60
        private void CallInTransitionChanged(bool inTransition)
        {
            InTransitionChanged?.Invoke(this, !inTransition, inTransition);
        }

        // PORTED_RVA: 0x899e6a4
        private void CallMoveModeChanged(IMapTransportDescription oldMode, IMapTransportDescription newMode)
        {
            MapTransportChanged?.Invoke(this, oldMode, newMode);
        }

        // PORTED_RVA: 0x899e6d0
        private void OnCurrentPointChanged(IMapPointDescription oldValue, IMapPointDescription newValue)
        {
            MapPointChanged?.Invoke(this, oldValue, newValue);
        }

        // PORTED_RVA: 0x899dd34
        private void CallInited(IMapPointDescription location, IClientTagModel tag)
        {
            Inited?.Invoke(this, location, tag);
        }

        // PORTED_RVA: 0x899e1b4
        private void CallCleared(IMapPointDescription location, IClientTagModel tag)
        {
            Cleared?.Invoke(this, location, tag);
        }

        // PORTED_RVA: 0x899e644
        private void CallOnlineChanged()
        {
            OnlineChanged?.Invoke(this);
        }

        // PORTED_RVA: 0x899e684
        private void CallInBattleChanged()
        {
            InBattleChanged?.Invoke(this);
        }

        // PORTED_RVA: 0x899e6fc
        private void OnMoveModeChanged(IMapTransportDescription oldValue, IMapTransportDescription value)
        {
            CallMoveModeChanged(oldValue, value);
            if (oldValue == null || value == null)
            {
                _inTransition = InTransition;
                CallInTransitionChanged(_inTransition);
                _lastPosition = 0.0;
                _lastTs = 0.0;
            }
            else
            {
                _lastPosition = Position;
                _lastTs = _userNow.Get;
            }
        }

        // PORTED_RVA: 0x899ea28
        private float Clamp(float value, float min, float max)
        {
            return Math.Min(max, Math.Max(min, value));
        }

        // PORTED_RVA: 0x899d8b0
        private void AddListener()
        {
            _user.TransportChanged += OnMoveModeChanged;
            _user.CurrentPointChanged += OnCurrentPointChanged;
            _user.OnlineChanged += OnOnlineChanged;
            _user.InBattleChanged += OnInBattleChanged;
        }

        // PORTED_RVA: 0x899de24
        private void RemoveListener()
        {
            _user.TransportChanged -= OnMoveModeChanged;
            _user.CurrentPointChanged -= OnCurrentPointChanged;
            _user.OnlineChanged -= OnOnlineChanged;
            _user.InBattleChanged -= OnInBattleChanged;
        }
    }
}
