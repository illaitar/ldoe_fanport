// PORTED_CLASS: LdoeClient.Models.Chat.ChatsModel
using System;
using System.Collections.Generic;
using System.Linq;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Now;
using Framework.Legacy.Core.Value;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Chat.MessageValue;
using LdoeClient.Models.Chat.MessageValue.TagValues;
using LdoeClient.Models.Clan;
using LdoeClient.Models.Dormitory;
using LdoeClient.Models.Friends;
using LdoeClient.Models.QuickRatings;
using LdoeClient.Utils;
using Models.Entities.PartyRoom;
using Models.Model.ChatMessage;
using Models.Model.Tag;

namespace LdoeClient.Models.Chat
{
    public class ChatsModel : IChatsModel
    {
        private readonly int _maxMessageCount;
        private readonly IUserModel _userModel;
        private readonly IFriendsModel _friendsModel;
        private readonly IClanMembersModel _clanMembersModel;
        private readonly IDormitoryModel _dormitory;
        private readonly IQuickRatingModel _quickRatingModel;
        private readonly DormitoryMembersModel _dormitoryMembersModel;
        private readonly ITagDescription _tagDescription;
        private readonly Dictionary<IFriendModel, PrivateChatModel> _privateChats;
        private readonly ChatModel _all;
        private readonly LocalChatModel _localChat;
        private readonly ClanChatModel _clanChat;
        private readonly DormitoryChatModel _dormitoryChat;
        private readonly QuickRatingChatModel _quickRatingChat;
        private readonly PartyChatModel _partyChat;
        private readonly IPlayerUidProvider _uidProvider;
        private readonly PartyMembersModel _partyMembersModel;
        private readonly INow _userNow;
        private readonly IBadWordsModel _badWordsModel;
        private IChatModel _currentChatModel;
        private IChatModel _currentLocalChat;
        private IBlackListModel _blackListModel;
        private long _lastPrivateChatTs;

        // PORTED_RVA: 0x89d78e4
        public event Action Updated;

        // PORTED_RVA: 0x89d7a1c
        public event Action<IChatModel> CurrentChatModelChanged;

        // PORTED_RVA: 0x89d7b7c
        public event Action ChatRemoved;

        // PORTED_RVA: 0x89de2b4
        public bool IsHasNewPrivateMessage
        {
            get
            {
                foreach (PrivateChatModel chat in _privateChats.Values)
                {
                    if (chat.NewMessageCount > 0)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        // PORTED_RVA: 0x89de408
        public bool IsHasNewLocalMessage => _localChat.NewMessageCount > 0;

        // PORTED_RVA: 0x89de428
        public bool IsHasNewClanMessage => _clanChat.NewMessageCount > 0;

        // PORTED_RVA: 0x89de448
        public bool IsHasNewPartyMessage => _partyChat.NewMessageCount > 0;

        // PORTED_RVA: 0x89de468
        public bool IsHasNewDormitoryMessage => _dormitoryChat.NewMessageCount > 0;

        // PORTED_RVA: 0x89de488
        public bool IsHasNewQuickRatingMessage => _quickRatingChat.NewMessageCount > 0;

        // PORTED_RVA: 0x89de4a8
        public int GetNewMessagesCount
        {
            get
            {
                int count = 0;
                foreach (PrivateChatModel chat in _privateChats.Values)
                {
                    count += chat.NewMessageCount;
                }
                return count
                    + _quickRatingChat.NewMessageCount
                    + _dormitoryChat.NewMessageCount
                    + _clanChat.NewMessageCount
                    + _localChat.NewMessageCount
                    + _partyChat.NewMessageCount;
            }
        }

        // PORTED_RVA: 0x89de99c
        public IChatModel CurrentChatModel => _currentChatModel;

        // PORTED_RVA: 0x89de9a4
        public IBlackListModel BlackListModel
        {
            set
            {
                _blackListModel = value;
                FilterChats();
            }
        }

        // PORTED_RVA: 0x89deb68
        public string CurrentTab { get; set; }

        // PORTED_RVA: 0x89d7cb4
        public ChatsModel(
            IUserModel userModel,
            IFriendsModel friendsModel,
            ITagDescription tagDescription,
            ISetNow userNow,
            ISetNow battleNow,
            IBadWordsModel badWordsModel,
            IClanMembersModel clanMembersModel,
            DormitoryMembersModel dormitoryMembersModel,
            IDormitoryModel dormitory,
            IQuickRatingModel quickRatingModel,
            IPlayerUidProvider uidProvider,
            PartyMembersModel partyMembersModel)
        {
            _maxMessageCount = 50;
            _privateChats = new Dictionary<IFriendModel, PrivateChatModel>();
            _userModel = userModel;
            _friendsModel = friendsModel;
            _tagDescription = tagDescription;
            _userNow = userNow;
            _badWordsModel = badWordsModel;
            _clanMembersModel = clanMembersModel;
            _dormitoryMembersModel = dormitoryMembersModel;
            _dormitory = dormitory;
            _quickRatingModel = quickRatingModel;
            _uidProvider = uidProvider;
            _partyMembersModel = partyMembersModel;
            _all = new ChatModel("all", "all", _maxMessageCount, _userNow, false);
            _localChat = new LocalChatModel("local", "local", _maxMessageCount, battleNow, true, _badWordsModel);
            _clanChat = new ClanChatModel("clan", "clan", _maxMessageCount, _userNow, true);
            _dormitoryChat = new DormitoryChatModel("dormitory", "dormitory", _maxMessageCount, _userNow, true);
            _quickRatingChat = new QuickRatingChatModel("quick_ratings", "quick_ratings", _maxMessageCount, _userNow, true);
            _partyChat = new PartyChatModel("coop_party", "party", _maxMessageCount, _userNow, true);
            AddListeners();
        }

        // PORTED_RVA: 0x89d83f0
        private void AddListeners()
        {
            _localChat.Added += OnChatUpdated;
            _clanChat.Added += OnChatUpdated;
            _dormitoryChat.Added += OnChatUpdated;
            _quickRatingChat.Added += OnChatUpdated;
            _partyChat.Added += OnChatUpdated;
            _friendsModel.Inited += OnFriendInited;
            _friendsModel.Removed += OnFriendRemoved;
            _userModel.ClanLeft += OnClanLeft;
            _dormitory.Left += OnDormitoryLeft;
            _quickRatingModel.TournamentFinished += OnTournamentFinished;
        }

        // PORTED_RVA: 0x89d88b0
        private void OnFriendInited()
        {
            foreach (IFriendModel friend in _friendsModel)
            {
                AddPrivateChat(friend);
            }
        }

        // PORTED_RVA: 0x89d8c78
        private void OnClanLeft()
        {
            _clanChat.Clear();
            if (_currentChatModel == _clanChat)
            {
                SetCurrentChatModel(null);
            }
        }

        // PORTED_RVA: 0x89d8d1c
        private void OnDormitoryLeft()
        {
            _dormitoryChat.Clear();
            if (_currentChatModel == _dormitoryChat)
            {
                SetCurrentChatModel(null);
            }
        }

        // PORTED_RVA: 0x89d8d68
        private void OnTournamentFinished()
        {
            _quickRatingChat.Clear();
            if (_currentChatModel == _quickRatingChat)
            {
                SetCurrentChatModel(null);
            }
        }

        // PORTED_RVA: 0x89d8db4
        public void SetCurrentLocalChat(IChatModel chatModel)
        {
            _currentLocalChat = chatModel;
            SetCurrentChatModel(_currentLocalChat);
        }

        // PORTED_RVA: 0x89d8de4
        public void AddErrorMessage(IChatModel chatModel, string errorMessageTerm)
        {
            ErrorMessageValue message = new ErrorMessageValue(errorMessageTerm, (long)_userNow.Get);
            _all.Add(message);
            chatModel.Add(message, false);
        }

        // PORTED_RVA: 0x89d8fec
        private void OnChatUpdated(IMessageValue message)
        {
            _all.Add(message);
        }

        // PORTED_RVA: 0x89d9010
        public void UpdatePrivateChat(IDictionary<string, IList<PrivateMessageValue>> messages)
        {
            long maxTs = 0;
            foreach (KeyValuePair<string, IList<PrivateMessageValue>> pair in messages)
            {
                _friendsModel.TryGetValue(pair.Key, out IFriendModel friend);
                if (!ContainsInBlackList(friend.TagModel.BattleTag))
                {
                    PrivateChatModel chat = GetPrivateChat(friend);
                    foreach (PrivateMessageValue message in pair.Value)
                    {
                        if (message.Ts > _lastPrivateChatTs)
                        {
                            chat.Add(message);
                            maxTs = message.Ts;
                        }
                    }
                }
            }
            if (maxTs > _lastPrivateChatTs)
            {
                _lastPrivateChatTs = maxTs;
            }
            CallUpdated();
        }

        // PORTED_RVA: 0x89d9790
        private bool ContainsInBlackList(string battleTag)
        {
            return _blackListModel != null && _blackListModel.ContainsKey(battleTag);
        }

        // PORTED_RVA: 0x89d98fc
        public void UpdateClanChat(List<IChatMessage> list)
        {
            foreach (IChatMessage msg in list.OrderBy(msg => msg.Id))
            {
                IMessageValue messageValue;
                if (_clanMembersModel.TryGetValue(msg.Index, out IClanMemberModel member))
                {
                    if (ContainsInBlackList(member.TagModel.BattleTag))
                    {
                        continue;
                    }
                    bool isPlayer = _userModel.IsPlayer(member.TagModel.Name, member.TagModel.Index)
                        || _clanMembersModel.IsPlayer(msg.Index);
                    TagValue.OwnerType owner = isPlayer ? TagValue.OwnerType.Player : TagValue.OwnerType.OtherPlayer;
                    ClanTagValue tagValue = new ClanTagValue(
                        member.Id,
                        _tagDescription.Format(member.TagModel.Name, member.TagModel.Index),
                        member.TagModel.Name,
                        member.TagModel.Index,
                        owner);
                    messageValue = new MemberClanMessageValue(tagValue, msg.Id, BadWordsFilter(msg.Text), (long)_userNow.Get);
                }
                else
                {
                    messageValue = new DeletedMemberMessageValue(msg.Id, BadWordsFilter(msg.Text), (long)_userNow.Get);
                }
                if (messageValue != null)
                {
                    _clanChat.Add(messageValue);
                }
            }
            _clanChat.CheckForOverflow();
            _all.CheckForOverflow();
            CallUpdated();
        }

        // PORTED_RVA: 0x89dacac
        public void UpdateDormitoryChat(List<IChatMessage> list)
        {
            foreach (IChatMessage msg in list.OrderBy(msg => msg.Id))
            {
                IMessageValue messageValue;
                if (_dormitoryMembersModel.TryGetValue(msg.Index, out IDormitoryMemberModel member))
                {
                    if (ContainsInBlackList(member.TagModel.BattleTag))
                    {
                        continue;
                    }
                    bool isPlayer = _userModel.IsPlayer(member.TagModel.Name, member.TagModel.Index)
                        || msg.Index == _uidProvider.PlayerUid;
                    TagValue.OwnerType owner = isPlayer ? TagValue.OwnerType.Player : TagValue.OwnerType.OtherPlayer;
                    TagValue tagValue = new TagValue(
                        _tagDescription.Format(member.TagModel.Name, member.TagModel.Index),
                        member.TagModel.Name,
                        member.TagModel.Index,
                        owner);
                    messageValue = new DormitoryMessageValue(tagValue, msg.Id, BadWordsFilter(msg.Text), (long)_userNow.Get);
                }
                else
                {
                    messageValue = new DeletedDormitoryMemberMessageValue(msg.Id, BadWordsFilter(msg.Text), (long)_userNow.Get);
                }
                if (messageValue != null)
                {
                    _dormitoryChat.Add(messageValue);
                }
            }
            _dormitoryChat.CheckForOverflow();
            _all.CheckForOverflow();
            CallUpdated();
        }

        // PORTED_RVA: 0x89dbf10
        public void UpdateQuickRatingChat(List<IChatMessage> list)
        {
            foreach (IChatMessage msg in list.OrderBy(msg => msg.Id))
            {
                IQuickRatingParticipantModel participant = _quickRatingModel.Participants.GetParticipantsByIndex(msg.Index);
                string battleTag = _tagDescription.Format(participant.TagName, participant.TagIndex);
                if (ContainsInBlackList(battleTag))
                {
                    continue;
                }
                bool isPlayer = _userModel.IsPlayer(participant.TagName, participant.TagIndex)
                    || _quickRatingModel.Participants.IsIdBelongsToPlayer(msg.Index);
                TagValue.OwnerType owner = isPlayer ? TagValue.OwnerType.Player : TagValue.OwnerType.OtherPlayer;
                TagValue tagValue = new TagValue(battleTag, participant.TagName, participant.TagIndex, owner);
                QuickRatingMessageValue messageValue = new QuickRatingMessageValue(tagValue, msg.Id, BadWordsFilter(msg.Text), (long)_userNow.Get);
                if (messageValue != null)
                {
                    _quickRatingChat.Add(messageValue);
                }
            }
            _quickRatingChat.CheckForOverflow();
            _all.CheckForOverflow();
            CallUpdated();
        }

        // PORTED_RVA: 0x89dcc28
        public void UpdatePartyChat(List<IChatMessage> list)
        {
            foreach (IChatMessage msg in list.OrderBy(msg => msg.Id))
            {
                IEither<IValue, Tuple<string, long>> memberTag = _partyMembersModel.GetMemberTagByIndexInParty(Convert.ToInt32(msg.Index));
                if (memberTag.IsLeft)
                {
                    continue;
                }
                Tuple<string, long> tagTuple = memberTag.AsRight;
                string battleTag = _tagDescription.Format(tagTuple.Item1, tagTuple.Item2);
                if (msg.IsSystem)
                {
                    TagValue tagValue = new TagValue(battleTag, tagTuple.Item1.ToUpper(), tagTuple.Item2, TagValue.OwnerType.System);
                    CoopPartySystemMessageValue systemMessage = new CoopPartySystemMessageValue(tagValue, msg.Id, msg.Text, msg.Additional, (long)_userNow.Get);
                    _partyChat.Add(systemMessage);
                }
                else if (!ContainsInBlackList(battleTag))
                {
                    bool isPlayer = _userModel.IsPlayer(tagTuple.Item1, tagTuple.Item2);
                    TagValue.OwnerType owner = isPlayer ? TagValue.OwnerType.Player : TagValue.OwnerType.OtherPlayer;
                    TagValue tagValue = new TagValue(battleTag, tagTuple.Item1, tagTuple.Item2, owner);
                    CoopPartyMessageValue partyMessage = new CoopPartyMessageValue(tagValue, msg.Id, BadWordsFilter(msg.Text), (long)_userNow.Get);
                    _partyChat.Add(partyMessage);
                }
            }
            _partyChat.CheckForOverflow();
            _all.CheckForOverflow();
            CallUpdated();
        }

        // PORTED_RVA: 0x89dd960
        public void UpdateLocalChat(IList<LocalMessageValue> messages)
        {
            foreach (LocalMessageValue message in messages)
            {
                if (!ContainsInBlackList(message.TagValue.BattleTag))
                {
                    _localChat.Add(message);
                }
            }
            _localChat.CheckForOverflow();
            _all.CheckForOverflow();
            CallUpdated();
        }

        // PORTED_RVA: 0x89d98e0
        private void CallUpdated()
        {
            Updated?.Invoke();
        }

        // PORTED_RVA: 0x89ddc84
        private void OnFriendRemoved(IFriendModel friend)
        {
            PrivateChatModel chat = GetPrivateChat(friend);
            if (_currentChatModel != null && _currentChatModel.Id == chat.Id)
            {
                SetCurrentChatModel(_currentLocalChat);
            }
            RemovePrivateChat(chat);
        }

        // PORTED_RVA: 0x89d8b50
        private PrivateChatModel AddPrivateChat(IFriendModel friend)
        {
            PrivateChatModel chat = new PrivateChatModel("private", friend, _friendsModel, _maxMessageCount, _userNow, true);
            chat.Added += OnChatUpdated;
            _privateChats.Add(friend, chat);
            return chat;
        }

        // PORTED_RVA: 0x89ddd68
        private void RemovePrivateChat(PrivateChatModel chat)
        {
            MarkReaded(chat);
            chat.Added -= OnChatUpdated;
            _privateChats.Remove(chat.Friend);
            ChatRemoved?.Invoke();
        }

        // PORTED_RVA: 0x89de08c
        public bool ContainsPrivateChat(IFriendModel friendModel)
        {
            return _privateChats.ContainsKey(friendModel);
        }

        // PORTED_RVA: 0x89d9848
        public PrivateChatModel GetPrivateChat(IFriendModel friend)
        {
            return _privateChats.ContainsKey(friend) ? _privateChats[friend] : AddPrivateChat(friend);
        }

        // PORTED_RVA: 0x89de0e4
        public void SetPlayerModel(IPlayerEntityModel serverPlayerEntityModel)
        {
            _localChat.SetPlayerModel(serverPlayerEntityModel);
        }

        // PORTED_RVA: 0x89de0fc
        public LocalChatModel GetLocalChat()
        {
            return _localChat;
        }

        // PORTED_RVA: 0x89de104
        public ClanChatModel GetClanChat()
        {
            return _clanChat;
        }

        // PORTED_RVA: 0x89de10c
        public DormitoryChatModel GetDormitoryChat()
        {
            return _dormitoryChat;
        }

        // PORTED_RVA: 0x89de114
        public QuickRatingChatModel GetQuickRatingChat()
        {
            return _quickRatingChat;
        }

        // PORTED_RVA: 0x89de11c
        public PartyChatModel GetPartyChat()
        {
            return _partyChat;
        }

        // PORTED_RVA: 0x89de124
        public IChatModel GetAllChat()
        {
            return _all;
        }

        // PORTED_RVA: 0x89de12c
        public void ClearAllNewMessageCount()
        {
            MarkReaded(_localChat);
            MarkReaded(_clanChat);
            MarkReaded(_dormitoryChat);
            MarkReaded(_quickRatingChat);
            foreach (PrivateChatModel chat in _privateChats.Values)
            {
                MarkReaded(chat);
            }
            MarkReaded(_all);
        }

        // PORTED_RVA: 0x89de034
        public void MarkReaded(ChatModel chatModel)
        {
            chatModel.MarkReaded();
            _all.CallMessagesUpdate();
        }

        // PORTED_RVA: 0x89d8cc4
        public void SetCurrentChatModel(IChatModel chatModel)
        {
            if (_currentChatModel != chatModel)
            {
                _currentChatModel = chatModel;
                CurrentChatModelChanged?.Invoke(_currentChatModel);
            }
        }

        // PORTED_RVA: 0x89daad4
        public string BadWordsFilter(string input)
        {
            return _badWordsModel.Filter(input);
        }

        // PORTED_RVA: 0x89de650
        public IChatModel GetChatByMessage(IMessageValue message)
        {
            switch (message.Type)
            {
                case "dormitory":
                    return _dormitoryChat;
                case "clan":
                    return _clanChat;
                case "coop_party":
                case "coop_party_system":
                    return _partyChat;
                case "private":
                    PrivateMessageValue privateMessage = (PrivateMessageValue)message;
                    return _privateChats.ContainsKey(privateMessage.FriendModel) ? _privateChats[privateMessage.FriendModel] : null;
                case "local":
                    return _localChat;
                case "quick_ratings":
                    return _quickRatingChat;
                default:
                    return null;
            }
        }

        // PORTED_RVA: 0x89de9c0
        private void FilterChats()
        {
            _localChat.FilterMessage(_blackListModel);
            _clanChat.FilterMessage(_blackListModel);
            _dormitoryChat.FilterMessage(_blackListModel);
            _quickRatingChat.FilterMessage(_blackListModel);
            _all.FilterMessage(_blackListModel);
            foreach (PrivateChatModel chat in _privateChats.Values)
            {
                chat.FilterMessage(_blackListModel);
            }
        }
    }
}
