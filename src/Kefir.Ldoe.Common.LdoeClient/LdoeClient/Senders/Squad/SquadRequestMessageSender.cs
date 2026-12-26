// PORTED_CLASS: LdoeClient.Senders.Squad.SquadRequestMessageSender
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Value;
using LdoeClient.Models;
using LdoeClient.Models.Squad;
using LdoeClient.Network;
using LdoeClient.Senders.Base;
using Models.Message;
using Models.Model.Tag;

namespace LdoeClient.Senders.Squad
{
    public class SquadRequestMessageSender : BaseMessageSender
    {
        private readonly IUserModel _userModel;
        private readonly ISquadMembersModel _squadMembersModel;
        private readonly ITagDescription _tagDescription;
        private readonly IClusterSelector _clusterSelector;

        // PORTED_RVA: 0x89279fc
        public SquadRequestMessageSender(IUserModel userModel, ISquadMembersModel squadMembersModel, IUdpWrapper wrapper, ITagDescription tagDescription, IClusterSelector clusterSelector)
            : base(wrapper)
        {
            _userModel = userModel;
            _squadMembersModel = squadMembersModel;
            _tagDescription = tagDescription;
            _clusterSelector = clusterSelector;
        }

        // PORTED_RVA: 0x8927a8c
        public void SendAddSquadMember(string tagName, long tagIndex, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new AddSquadMemberMessage(tagName, tagIndex), callbacks);
        }

        // PORTED_RVA: 0x8927b84
        public void SendRemoveSquadMember(string tagName, long tagIndex, ICallbacks callbacks)
        {
            if (!_squadMembersModel.TryGetValueByTag(_tagDescription.Format(tagName, tagIndex), out ISquadMemberModel member))
            {
                callbacks.Fail(new StringValue("squad_member_not_found"));
                return;
            }
            if (member.IsMemberOnServer)
            {
                _wrapper.SendMessage(new RemoveSquadMemberMessage(member.ServerId), callbacks);
            }
        }

        // PORTED_RVA: 0x8927f2c
        public void SendStartSquad(string location, ICallbacks callbacks)
        {
            if (string.IsNullOrEmpty(_userModel.ClusterId))
            {
                _clusterSelector.GetCluster(cluster =>
                {
                    _wrapper.SendMessage(new StartSquadMessage(location, cluster), callbacks);
                });
                return;
            }
            _wrapper.SendMessage(new StartSquadMessage(location, _userModel.ClusterId), callbacks);
        }

        // PORTED_RVA: 0x8928250
        public void SendAcceptInvite(ICallbacks callbacks)
        {
            _wrapper.SendMessage(new SquadReadyCheckInviteAcceptMessage(), callbacks);
        }

        // PORTED_RVA: 0x8928330
        public void SendCancelInvite(string reason, ICallbacks callbacks)
        {
            _wrapper.SendMessage(new SquadReadyCheckInviteCancelMessage(reason), callbacks);
        }

        // PORTED_RVA: 0x8928418
        public string GetErrorTerm(IValue value)
        {
            switch (value.AsString())
            {
                case "self_name_required":
                    return "sync_accept_nickname_caption";
                case "requesting":
                case "cooldown":
                    return "sync_clan_request_limit";
                case "not_member":
                    return "sync_terminal_player_already_left";
                case "members_limit":
                    return "sync_terminal_squad_full";
                case "already_member":
                    return "sync_already_added_error";
                case "not_found":
                    return "sync_error_not_found";
                case "full_squad_required":
                    return "sync_terminal_must_be_full";
                case "battle_validation":
                    return "";
                case "wrong_params":
                default:
                    return "sync_add_friend_error";
            }
        }
    }
}
