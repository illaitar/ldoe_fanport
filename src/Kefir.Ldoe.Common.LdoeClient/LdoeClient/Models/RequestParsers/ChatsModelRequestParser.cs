// PORTED_CLASS: LdoeClient.Models.RequestParsers.ChatsModelRequestParser
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Value;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Chat;
using LdoeClient.Models.Chat.MessageValue;
using LdoeClient.Models.Chat.MessageValue.TagValues;
using LdoeClient.Models.Chat.ServerModels;
using LdoeClient.Models.Friends;
using Models.Model.ChatMessage;

namespace LdoeClient.Models.RequestParsers
{
    public class ChatsModelRequestParser : IChatsModelRequestParser
    {
        private readonly IChatsModel _chatsModel;
        private readonly IFriendsModel _friendsModel;
        private readonly IBattleWorldModel _worldModel;
        private readonly IChatMessagesModel _dormitoryChat;
        private readonly IChatMessagesModel _clanChat;
        private readonly IChatMessagesModel _quickRatingChat;
        private readonly IChangeableChatMessagesModel _partyChat;

        // PORTED_RVA: 0x8968338
        public ChatsModelRequestParser(IChatsModel chatsModel, IFriendsModel friendsModel, IBattleWorldModel worldModel, IChatMessagesModel dormitoryChat, IChatMessagesModel clanChat, IChatMessagesModel quickRatingChat, IChangeableChatMessagesModel partyChat)
        {
            _chatsModel = chatsModel;
            _friendsModel = friendsModel;
            _worldModel = worldModel;
            _dormitoryChat = dormitoryChat;
            _dormitoryChat.Added += OnDormitoryMessagesAdded;
            _clanChat = clanChat;
            _clanChat.Added += OnClanMessagesAdded;
            _quickRatingChat = quickRatingChat;
            _quickRatingChat.Added += OnQuickRatingMessagesAdded;
            _partyChat = partyChat;
            _partyChat.Added += OnPartyMessagesAdded;
        }

        // PORTED_RVA: 0x89686a4
        public void UpdatePrivateChat(IValue value)
        {
            IDictionary<string, IList<PrivateMessageValue>> dictionary = new Dictionary<string, IList<PrivateMessageValue>>();
            foreach (string key in value.Keys)
            {
                if (_friendsModel.TryGetValue(key, out IFriendModel friend))
                {
                    IList<PrivateMessageValue> list = new List<PrivateMessageValue>();
                    foreach (IValue item in value[key].AsList())
                    {
                        long ts = item[0].AsLong();
                        string text = item[1].AsString();
                        TagValue tag = new TagValue(friend.TagModel.BattleTag, friend.TagModel.Name, friend.TagModel.Index, TagValue.OwnerType.OtherPlayer);
                        list.Add(new PrivateMessageValue(friend, tag, _chatsModel.BadWordsFilter(text), ts));
                    }

                    dictionary.Add(key, list);
                }
            }

            _chatsModel.UpdatePrivateChat(dictionary);
        }

        // PORTED_RVA: 0x896958c
        private void OnClanMessagesAdded(List<IChatMessage> list)
        {
            _chatsModel.UpdateClanChat(list);
        }

        // PORTED_RVA: 0x8969638
        public void FromClanChat(bool isFirstClanFrom)
        {
            _clanChat.Reset();
            if (isFirstClanFrom)
            {
                _chatsModel.MarkReaded(_chatsModel.GetClanChat());
            }
        }

        // PORTED_RVA: 0x89697c8
        public void UpdateClanChat()
        {
            _clanChat.Update();
        }

        // PORTED_RVA: 0x896986c
        private void OnPartyMessagesAdded(List<IChatMessage> list)
        {
            _chatsModel.UpdatePartyChat(list);
        }

        // PORTED_RVA: 0x8969918
        public void UpdateLocalChat(long serverTime, IValue chat)
        {
            IList<LocalMessageValue> list = new List<LocalMessageValue>();
            if (!chat.IsNull)
            {
                foreach (IValue item in chat.TryAsList())
                {
                    int id = item[0].AsInt();
                    string text = item[1].AsString();
                    IWorldBattleCharacterModel character = _worldModel.Characters[Convert.ToString(id)];
                    TagValue tag = new TagValue(character.TagModel.BattleTag, character.TagModel.Name, character.TagModel.Index, TagValue.OwnerType.OtherPlayer);
                    list.Add(new LocalMessageValue(character.Id, tag, _chatsModel.BadWordsFilter(text), serverTime));
                }
            }

            _chatsModel.UpdateLocalChat(list);
        }

        // PORTED_RVA: 0x896a4e8
        private void OnDormitoryMessagesAdded(List<IChatMessage> list)
        {
            _chatsModel.UpdateDormitoryChat(list);
        }

        // PORTED_RVA: 0x896a594
        private void OnQuickRatingMessagesAdded(List<IChatMessage> list)
        {
            _chatsModel.UpdateQuickRatingChat(list);
        }

        // PORTED_RVA: 0x896a640
        public void FromDormitoryChat(bool isFirstDormitoryFrom)
        {
            _dormitoryChat.Reset();
            if (isFirstDormitoryFrom)
            {
                _chatsModel.MarkReaded(_chatsModel.GetDormitoryChat());
            }
        }

        // PORTED_RVA: 0x896a7d0
        public void UpdateDormitoryChat()
        {
            _dormitoryChat.Update();
        }

        // PORTED_RVA: 0x896a874
        public void FromQuickRatingChat(bool isFirstQuickRatingFrom)
        {
            _quickRatingChat.Reset();
            if (isFirstQuickRatingFrom)
            {
                _chatsModel.MarkReaded(_chatsModel.GetQuickRatingChat());
            }
        }

        // PORTED_RVA: 0x896aa04
        public void UpdateQuickRatingChat()
        {
            _quickRatingChat.Update();
        }
    }
}
