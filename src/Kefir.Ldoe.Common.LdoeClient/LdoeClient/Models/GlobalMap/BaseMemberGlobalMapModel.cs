// PORTED_CLASS: LdoeClient.Models.GlobalMap.BaseMemberGlobalMapModel
using System;
using LdoeClient.Models.Fields.Base;
using Models.Model.BattleDescription;
using Models.Model.MapPoint;
using Models.Model.MapPointMember;
using Models.Model.MapTransport;

namespace LdoeClient.Models.GlobalMap
{
    public abstract class BaseMemberGlobalMapModel : IGlobalMapUserModel, ITaggedModel, IListener
    {
        private readonly IMapPointMember _member;
        private readonly IClientTagModel _tagModel;
        private long _startTs;
        private long _endTs;
        private IMapPointDescription _currentPoint;
        private IMapPointDescription _targetPoint;
        private IMapTransportDescription _transport;
        private IBattleDescription _battle;

        // PORTED_RVA: 0x89924c4
        // PORTED_RVA: 0x8992574
        public event Action<IMapTransportDescription, IMapTransportDescription> TransportChanged;

        // PORTED_RVA: 0x8992624
        // PORTED_RVA: 0x89926d4
        public event Action<IMapPointDescription, IMapPointDescription> CurrentPointChanged;

        // PORTED_RVA: 0x8992784
        // PORTED_RVA: 0x8992820
        public event Action OnlineChanged;

        // PORTED_RVA: 0x89928bc
        // PORTED_RVA: 0x8992958
        public event Action InBattleChanged;

        // PORTED_RVA: 0x8993160
        public string Id => _member.Id;

        // PORTED_RVA: 0x8993200
        public IClientTagModel TagModel => _tagModel;

        // PORTED_RVA: 0x8993208
        public long StartTransitionTs => _startTs;

        // PORTED_RVA: 0x8993210
        public long EndTransitionTs => _endTs;

        // PORTED_RVA: 0x8993218
        public IMapPointDescription CurrentPoint => _currentPoint;

        // PORTED_RVA: 0x8993220
        public IMapPointDescription TargetPoint => _targetPoint;

        // PORTED_RVA: 0x8993228
        public IMapTransportDescription MapTransport => _transport;

        public abstract bool IsOnline { get; }

        // PORTED_RVA: 0x8993230
        public IBattleDescription Battle => _member.Battle;

        // PORTED_RVA: 0x89929f4
        protected BaseMemberGlobalMapModel(IMapPointMember member, IClientTagModel tagModel)
        {
            _member = member;
            _tagModel = tagModel;
            Init();
        }

        // PORTED_RVA: 0x8992d2c
        public void PredictEndMovement(IMapPointDescription targetPoint)
        {
            var oldTransport = _transport;
            _transport = null;
            var oldCurrentPoint = _currentPoint;
            _currentPoint = targetPoint;
            _targetPoint = null;
            _startTs = 0L;
            _endTs = 0L;
            if (oldTransport != _transport)
            {
                CallTransportChanged(oldTransport, _transport);
            }
            if (oldCurrentPoint != _currentPoint)
            {
                CallCurrentPointChanged(oldCurrentPoint, _currentPoint);
            }
        }

        // PORTED_RVA: 0x8992e38
        public void ClearMovePrediction()
        {
            Init();
        }

        // PORTED_RVA: 0x8992a40
        private void Init()
        {
            _transport = _member.Transport;
            _targetPoint = _member.TargetPoint;
            _currentPoint = _member.CurrentPoint;
            _startTs = _member.MapStartTs;
            _endTs = _member.MapEndTs;
            _battle = _member.Battle;
        }

        // PORTED_RVA: 0x8992e3c
        private void OnMapInfoChanged()
        {
            var oldTransport = _transport;
            var oldBattle = _battle;
            var oldCurrentPoint = _currentPoint;
            Init();
            if (oldTransport != _member.Transport)
            {
                CallTransportChanged(oldTransport, _member.Transport);
            }
            if (oldCurrentPoint != _member.CurrentPoint)
            {
                CallCurrentPointChanged(oldCurrentPoint, _member.CurrentPoint);
            }
            if (oldBattle != _member.Battle)
            {
                CallInBattleChanged();
            }
        }

        // PORTED_RVA: 0x8992e00
        private void CallTransportChanged(IMapTransportDescription oldTransport, IMapTransportDescription transport)
        {
            TransportChanged?.Invoke(oldTransport, transport);
        }

        // PORTED_RVA: 0x8992e1c
        private void CallCurrentPointChanged(IMapPointDescription oldCurrentPoint, IMapPointDescription currentPoint)
        {
            CurrentPointChanged?.Invoke(oldCurrentPoint, currentPoint);
        }

        // PORTED_RVA: 0x8993144
        protected void CallOnlineChanged()
        {
            OnlineChanged?.Invoke();
        }

        // PORTED_RVA: 0x8993128
        protected void CallInBattleChanged()
        {
            InBattleChanged?.Invoke();
        }

        // PORTED_RVA: 0x89932d4
        public virtual void AddListener()
        {
            Init();
            _member.MapInfoChanged += OnMapInfoChanged;
        }

        // PORTED_RVA: 0x89933cc
        public virtual void RemoveListener()
        {
            _member.MapInfoChanged -= OnMapInfoChanged;
        }
    }
}
