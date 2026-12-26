// PORTED_CLASS: LdoeClient.Senders.Friends.GetOnlineFriendsMessageSender
using System;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Value;
using LdoeClient.Callbacks;
using LdoeClient.Models.Friends;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message.Friends;

namespace LdoeClient.Senders.Friends
{
    public class GetOnlineFriendsMessageSender : BaseMessageSender
    {
        private readonly IFriendsModel _friendsModel;
        private readonly INow _now;
        private readonly IMessage _getOnlineFriendsMessage = new GetOnlineFriendsMessage();
        private ICallbacks _callbacks;
        private long _lastChatMessageTs;
        private bool _waiting;

        // PORTED_RVA: 0x892dfe4
        public GetOnlineFriendsMessageSender(IUdpWrapper wrapper, IFriendsModel friendsModel, INow now)
            : base(wrapper)
        {
            _friendsModel = friendsModel;
            _now = now;
        }

        // PORTED_RVA: 0x892e09c
        private void SendGetOnlineFriendsMessage()
        {
            if (_callbacks == null)
            {
                _callbacks = CreateCallbacks(OnGetOnlineFriendsAck, OnGetOnlineFriendsFail);
            }
            _waiting = true;
            _wrapper.SendMessage(_getOnlineFriendsMessage, _callbacks);
        }

        // PORTED_RVA: 0x892e208
        private bool CheckGetOnlineFriendsRequest()
        {
            return !_waiting && _wrapper.IsAuthenticated && _friendsModel.Count > 0 && _now.Get > _lastChatMessageTs && !_friendsModel.FieldOnlineRefreshed;
        }

        // PORTED_RVA: 0x892e448
        private void OnGetOnlineFriendsAck(IValue value)
        {
            _lastChatMessageTs = value.AsLong();
            _waiting = false;
        }

        // PORTED_RVA: 0x892e4f8
        private void OnGetOnlineFriendsFail(IValue value)
        {
            _waiting = false;
        }

        // PORTED_RVA: 0x892e500
        public void MonoUpdate()
        {
            long fieldRefreshOnlineTs = _friendsModel.FieldRefreshOnlineTs;
            if (_lastChatMessageTs < fieldRefreshOnlineTs)
            {
                _lastChatMessageTs = fieldRefreshOnlineTs;
            }
            if (CheckGetOnlineFriendsRequest())
            {
                SendGetOnlineFriendsMessage();
            }
        }

        // PORTED_RVA: 0x892e5d4
        protected virtual ICallbacks CreateCallbacks(Action<IValue> onComplete, Action<IValue> onFail)
        {
            return new SimpleCallbacks(onComplete, onFail);
        }
    }
}
