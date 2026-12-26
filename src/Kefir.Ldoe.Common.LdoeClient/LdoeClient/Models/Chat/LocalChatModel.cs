// PORTED_CLASS: LdoeClient.Models.Chat.LocalChatModel
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Chat.MessageValue;
using LdoeClient.Models.Chat.MessageValue.TagValues;

namespace LdoeClient.Models.Chat
{
    public class LocalChatModel : SendChatModel
    {
        private IPlayerEntityModel _serverPlayerEntityModel;
        private string _playerIndex;
        private readonly IBadWordsModel _badWordsModel;

        // PORTED_RVA: 0x89df894
        public override bool IsCooldown => _now.Get < _serverPlayerEntityModel.LastChatTs;

        // PORTED_RVA: 0x89d80d4
        public LocalChatModel(string group, string id, int maxMessageCount, INow now, bool isCanSend, IBadWordsModel badWordsModel)
            : base(group, id, maxMessageCount, now, isCanSend)
        {
            _badWordsModel = badWordsModel;
        }

        // PORTED_RVA: 0x89df9c8
        public void AddMessage(string message)
        {
            TagValue tagValue = new TagValue(string.Empty, string.Empty, 0, TagValue.OwnerType.Player);
            LocalMessageValue messageValue = new LocalMessageValue(_playerIndex, tagValue, _badWordsModel.Filter(message), (long)_now.Get);
            Add(messageValue);
        }

        // PORTED_RVA: 0x89dfc3c
        public void SetPlayerModel(IPlayerEntityModel serverPlayerEntityModel)
        {
            _serverPlayerEntityModel = serverPlayerEntityModel;
        }

        // PORTED_RVA: 0x89dfc44
        public void SetPlayerEntityKey(string key)
        {
            _playerIndex = key;
        }
    }
}
