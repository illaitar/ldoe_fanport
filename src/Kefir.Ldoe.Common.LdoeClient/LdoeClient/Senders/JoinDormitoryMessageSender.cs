// PORTED_CLASS: LdoeClient.Senders.JoinDormitoryMessageSender
using System;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Value;
using LdoeClient.Callbacks;
using LdoeClient.Models;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using LdoeClient.Utils;
using Models.Message.Dormitory;

namespace LdoeClient.Senders
{
    public class JoinDormitoryMessageSender : SingleMessageSender
    {
        private const int _maxCount = 3;
        private const double _sendDelayMs = 100d;
        private readonly IHomeModel _homeModel;
        private readonly IClusterSelector _clusterSelector;
        private readonly IUserModel _userModel;
        private readonly INow _now;
        private readonly IAmountWrapper<bool> _syncAvailable;
        private readonly SimpleCallbacks _callbacks;
        private bool _isEventRaised;
        private int _count;
        private double _lastSendTs;

        // PORTED_RVA: 0x8925df0
        // PORTED_RVA: 0x8925e8c
        public event Action NotJoined;

        public override bool CanSend
        {
            // PORTED_RVA: 0x89265f0
            get
            {
                if (_isRequesting)
                {
                    return false;
                }
                if (_now.Get - _lastSendTs < _sendDelayMs)
                {
                    return false;
                }
                if (!_userModel.IsBattleTagExist)
                {
                    return false;
                }
                if (!_wrapper.IsAuthenticated)
                {
                    return false;
                }
                if (_homeModel.CurrentState != HomeState.NeedJoinDormitory)
                {
                    return false;
                }
                if (_userModel.ClanCreating)
                {
                    return false;
                }
                if (!_syncAvailable.Amount)
                {
                    return false;
                }
                return _count <= _maxCount;
            }
        }

        // PORTED_RVA: 0x8925f28
        public JoinDormitoryMessageSender(IUdpWrapper wrapper, IHomeModel homeModel, IClusterSelector clusterSelector, IUserModel userModel, INow now, IAmountWrapper<bool> syncAvailable)
            : base(wrapper)
        {
            _homeModel = homeModel;
            _clusterSelector = clusterSelector;
            _userModel = userModel;
            _now = now;
            _syncAvailable = syncAvailable;
            _callbacks = new SimpleCallbacks(OnAck, OnFail);
        }

        // PORTED_RVA: 0x89260c8
        private void Send()
        {
            _lastSendTs = _now.Get;
            _isRequesting = true;
            _clusterSelector.GetCluster(OnClusterGot);
        }

        // PORTED_RVA: 0x8926238
        private void OnClusterGot(string cluster)
        {
            if (cluster == null)
            {
                OnFail(new StringValue("battle server not found"));
                return;
            }
            _wrapper.SendMessage(new JoinDormitoryUserMessage(cluster), _callbacks);
        }

        // PORTED_RVA: 0x8926384
        private void OnAck(IValue obj)
        {
            _homeModel.Changed += OnHomeChanged;
        }

        // PORTED_RVA: 0x8926474
        private void OnHomeChanged(HomeState oldState, HomeState newState)
        {
            _homeModel.Changed -= OnHomeChanged;
            _isRequesting = false;
            ClearCounter();
        }

        // PORTED_RVA: 0x8926584
        public void MonoUpdate()
        {
            if (CanSend)
            {
                _count++;
                Send();
                return;
            }
            if (!_isEventRaised && _count > _maxCount)
            {
                NotJoined?.Invoke();
                _isEventRaised = true;
            }
        }

        // PORTED_RVA: 0x8926578
        public void ClearCounter()
        {
            _count = 0;
            _isEventRaised = false;
        }
    }
}
