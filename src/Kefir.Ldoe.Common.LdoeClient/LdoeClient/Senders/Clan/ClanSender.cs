// PORTED_CLASS: LdoeClient.Senders.Clan.ClanSender
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Message;
using Framework.Legacy.Core.Value;
using LdoeClient.Callbacks;
using LdoeClient.Models;
using LdoeClient.Models.Clan;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;

namespace LdoeClient.Senders.Clan
{
    public class ClanSender : SingleMessageSender
    {
        private readonly IUserModel _userModel;
        private readonly IClanMembersModel _clanMembersModel;
        private readonly IDelayedResponseModel _delayedResponseModel;
        private ICallbacks _inviteCallbacks;

        // PORTED_RVA: 0x892f0ac
        // PORTED_RVA: 0x892f148
        public event Action Sended;

        // PORTED_RVA: 0x892f1e4
        public ClanSender(IUdpWrapper wrapper, IUserModel userModel, IClanMembersModel clanMembersModel, IDelayedResponseModel delayedResponseModel)
            : base(wrapper)
        {
            _userModel = userModel;
            _clanMembersModel = clanMembersModel;
            _delayedResponseModel = delayedResponseModel;
        }

        // PORTED_RVA: 0x892f258
        private void Send(IMessage message, ICallbacks callbacks)
        {
            _isRequesting = true;
            _wrapper.SendMessage(message, new ProxyCallbacks(OnComplete, OnFail, callbacks));
        }

        // PORTED_RVA: 0x892f3ac
        protected override void OnComplete(IValue value)
        {
            base.OnComplete(value);
            CallSended();
        }

        // PORTED_RVA: 0x892f3f0
        protected override void OnFail(IValue value)
        {
            base.OnFail(value);
            CallSended();
        }

        // PORTED_RVA: 0x892f3d4
        private void CallSended()
        {
            Sended?.Invoke();
        }

        // PORTED_RVA: 0x892f418
        public override bool Check(IDictionary<string, object> param, out string status)
        {
            string type = (string)param["type"];
            status = null;
            if (type == "add_user")
            {
                string name = (string)param["name"];
                long index = (long)param["index"];
                if (TryAddSelfAsMember(name, index))
                {
                    status = "sync_error_invited_already_member";
                    return false;
                }
                if (AlreadyClanMember(name, index))
                {
                    status = "sync_error_already_member";
                    return false;
                }
                if (InvalidName(name))
                {
                    status = "sync_add_friend_invalid_name";
                    return false;
                }
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x892f880
        private bool InvalidName(string name)
        {
            return !_userModel.ValidateName(name);
        }

        // PORTED_RVA: 0x892f708
        private bool TryAddSelfAsMember(string name, long index)
        {
            return _userModel.IsPlayer(name, index);
        }

        // PORTED_RVA: 0x892f7c4
        private bool AlreadyClanMember(string name, long index)
        {
            return _clanMembersModel.IsMemberByName(name, index);
        }

        // PORTED_RVA: 0x892f938
        public void SendCreateClan(string name, string description, string language, string joinType, ICallbacks callbacks)
        {
            Send(new CreateClanMessage(name, description, language, joinType), callbacks);
        }

        // PORTED_RVA: 0x892f9d4
        public void SendKickUser(string uid, ICallbacks callbacks)
        {
            Send(new KickUserClanMessage(uid), callbacks);
        }

        // PORTED_RVA: 0x892fa48
        public void SendLeave(ICallbacks callbacks)
        {
            Send(new LeaveUserClanMessage(), callbacks);
        }

        // PORTED_RVA: 0x892fab4
        public void SendDelete(ICallbacks callbacks)
        {
            Send(new DeleteUserClanMessage(), callbacks);
        }

        // PORTED_RVA: 0x892fb20
        public void SendJoin(string name, ICallbacks callbacks)
        {
            Send(new JoinUserClanMessage(name), callbacks);
        }

        // PORTED_RVA: 0x892fb94
        public void SendRequest(string name, ICallbacks callbacks)
        {
            Send(new RequestUserClanMessage(name), callbacks);
        }

        // PORTED_RVA: 0x892fc08
        public void SendApproveRequest(string uid, ICallbacks callbacks)
        {
            Send(new ApproveRequestMessage(uid), callbacks);
        }

        // PORTED_RVA: 0x892fc7c
        public void SendDeclineRequest(List<string> uids, ICallbacks callbacks)
        {
            Send(new DeclineRequestUserClanMessage(uids), callbacks);
        }

        // PORTED_RVA: 0x892fcf0
        public void SendChangeInfo(string dayMessage, string description, string joinTypeId, ICallbacks callbacks)
        {
            Send(new ChangeUserClanMessage(dayMessage, description, joinTypeId), callbacks);
        }

        // PORTED_RVA: 0x892fd7c
        public void SendChangeRank(string uid, string rank, ICallbacks callbacks)
        {
            Send(new SetRankUserClanMessage(uid, rank), callbacks);
        }

        // PORTED_RVA: 0x892fe00
        public void SendSearchClan(string name, ICallbacks callbacks)
        {
            Send(new SearchClanMessage(name), callbacks);
        }

        // PORTED_RVA: 0x892fe74
        public void SendInviteUser(string tagName, long index, ICallbacks callbacks)
        {
            _inviteCallbacks = callbacks;
            Send(new InviteByNameClanMessage(tagName, index), new SimpleCallbacks(OnInviteAck, _inviteCallbacks.Fail));
        }

        // PORTED_RVA: 0x8930018
        private void OnInviteAck(IValue value)
        {
            _delayedResponseModel.AwaitResponse(value.AsLong(), _inviteCallbacks);
        }

        // PORTED_RVA: 0x8930144
        public void SendAcceptInvite(string inviteId, ICallbacks callbacks)
        {
            Send(new InvitedJoinUserClanMessage(inviteId), callbacks);
        }
    }
}
