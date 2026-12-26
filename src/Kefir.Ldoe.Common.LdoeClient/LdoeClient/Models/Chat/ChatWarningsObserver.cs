// PORTED_CLASS: LdoeClient.Models.Chat.ChatWarningsObserver
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Chat.MessageValue;
using LdoeClient.Models.Clan;
using LdoeClient.Models.Dormitory;
using LdoeClient.Models.Friends;
using LdoeClient.Models.SingleAdapters;
using Models.Model.ClanRank;

namespace LdoeClient.Models.Chat
{
    public class ChatWarningsObserver
    {
        private readonly IChatsModel _chatsModel;
        private readonly IUserModel _userModel;
        private readonly IHomeModel _homeModel;
        private readonly IDormitoryMembersModel _dormitoryMembersModel;
        private readonly IClanMembersModel _clanMembersModel;
        private readonly IFriendsModel _friendsModel;
        private readonly IBoolFlagAdapter _syncHasVisited;
        private readonly INow _now;

        // PORTED_RVA: 0x89d4d84
        public ChatWarningsObserver(
            IChatsModel chatsModel,
            IUserModel userModel,
            IHomeModel homeModel,
            IDormitoryMembersModel dormitoryMembersModel,
            IClanMembersModel clanMembersModel,
            INow now,
            IFriendsModel friendsModel,
            IBoolFlagAdapter syncHasVisited)
        {
            _chatsModel = chatsModel;
            _userModel = userModel;
            _homeModel = homeModel;
            _dormitoryMembersModel = dormitoryMembersModel;
            _clanMembersModel = clanMembersModel;
            _now = now;
            _friendsModel = friendsModel;
            _syncHasVisited = syncHasVisited;
        }

        // PORTED_RVA: 0x89d4e58
        private void OnHomeModelChanged(HomeState oldState, HomeState newState)
        {
            CheckHomeState();
        }

        // PORTED_RVA: 0x89d4e5c
        private void CheckHomeState()
        {
            switch (_homeModel.CurrentState)
            {
                case HomeState.Slums:
                    if (_syncHasVisited.IsActive)
                    {
                        _chatsModel.GetAllChat().Add(new TermWarningMessageValue("sync_moved_to_slums", (long)_now.Get), true);
                    }
                    break;
                case HomeState.Dormitory:
                    _chatsModel.GetDormitoryChat().Add(new TermWarningMessageValue("sync_moved_to_dorms", (long)_now.Get));
                    break;
                case HomeState.Clan:
                    _chatsModel.GetClanChat().Add(new TermWarningMessageValue("sync_clan_join_message", (long)_now.Get));
                    break;
            }
        }

        // PORTED_RVA: 0x89d5448
        private void OnClanMemberAdded(IClanMemberModel member)
        {
            _chatsModel.GetClanChat().Add(new ClanSystemMessageValue(member.ClanMember.TagName, "sync_clan_player_join", (long)_now.Get));
        }

        // PORTED_RVA: 0x89d5784
        private void OnClanMemberLeft(IClanMemberModel member)
        {
            _chatsModel.GetClanChat().Add(new ClanSystemMessageValue(member.ClanMember.TagName, "sync_clan_player_leave", (long)_now.Get));
        }

        // PORTED_RVA: 0x89d5a20
        private void OnClanMemberRankChanged(IClanMemberModel member, IClanRankDescription oldRank, IClanRankDescription newRank)
        {
            _chatsModel.GetClanChat().Add(new RankChangeMessageValue(oldRank, newRank, member.TagModel.Name, (long)_now.Get));
        }

        // PORTED_RVA: 0x89d5d78
        private void OnDormMemberAdded(IDormitoryMemberModel member)
        {
            _chatsModel.GetDormitoryChat().Add(new ClanSystemMessageValue(member.TagModel.Name, "sync_stranger_moved_to_dorms", (long)_now.Get));
        }

        // PORTED_RVA: 0x89d6014
        private void OnDormMemberLeft(IDormitoryMemberModel member)
        {
            _chatsModel.GetDormitoryChat().Add(new ClanSystemMessageValue(member.TagModel.Name, "sync_stranger_moved_to_slums", (long)_now.Get));
        }

        // PORTED_RVA: 0x89d62b0
        private void OnFriendRemoved(IFriendModel friend)
        {
            FriendSystemMessageValue message = new FriendSystemMessageValue(friend.TagModel.Name, "sync_remove_friend_friend_removed", (long)_now.Get);
            _chatsModel.GetAllChat().Add(message, true);
        }

        // PORTED_RVA: 0x89d6648
        private void OnFriendAdded(IFriendModel friend)
        {
            FriendSystemMessageValue message = new FriendSystemMessageValue(friend.TagModel.Name, "sync_chat_msg_warning_friend_added", (long)_now.Get);
            _chatsModel.GetPrivateChat(friend).Add(message);
        }

        // PORTED_RVA: 0x89d68e8
        private void OnUserLeftClan()
        {
            _chatsModel.GetClanChat().Add(new TermWarningMessageValue("sync_clan_avatar_kicked", (long)_now.Get));
        }

        // PORTED_RVA: 0x89d6a8c
        private void OnSyncHasVisitedChanged()
        {
            CheckHomeState();
        }

        // PORTED_RVA: 0x89d6a90
        public void AddListener()
        {
            _homeModel.Changed += OnHomeModelChanged;
            _clanMembersModel.Added += OnClanMemberAdded;
            _clanMembersModel.Removed += OnClanMemberLeft;
            _clanMembersModel.RankChanged += OnClanMemberRankChanged;
            _dormitoryMembersModel.Added += OnDormMemberAdded;
            _dormitoryMembersModel.Removed += OnDormMemberLeft;
            _friendsModel.Added += OnFriendAdded;
            _friendsModel.Removed += OnFriendRemoved;
            _userModel.ClanLeft += OnUserLeftClan;
            _syncHasVisited.Changed += OnSyncHasVisitedChanged;
        }

        // PORTED_RVA: 0x89d71b4
        public void RemoveListener()
        {
            _homeModel.Changed -= OnHomeModelChanged;
            _clanMembersModel.Added -= OnClanMemberAdded;
            _clanMembersModel.Removed -= OnClanMemberLeft;
            _clanMembersModel.RankChanged -= OnClanMemberRankChanged;
            _dormitoryMembersModel.Added -= OnDormMemberAdded;
            _dormitoryMembersModel.Removed -= OnDormMemberLeft;
            _friendsModel.Added -= OnFriendAdded;
            _friendsModel.Removed -= OnFriendRemoved;
            _userModel.ClanLeft -= OnUserLeftClan;
            _syncHasVisited.Changed -= OnSyncHasVisitedChanged;
        }
    }
}
