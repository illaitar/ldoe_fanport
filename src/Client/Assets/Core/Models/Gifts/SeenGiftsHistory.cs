// PORTED_CLASS: Assets.Core.Models.Gifts.SeenGiftsHistory
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Gifts
{
    public class SeenGiftsHistory : IModel, ISerializableObject
    {
        private const string IdsKey = "ids";
        private const string FirstInitPassedKey = "fip";
        private readonly HashSet<string> _seenGiftIds;

        // PORTED_RVA: 0x5dd2934
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5dd293c
        // PORTED_RVA: 0x5dd2944
        public bool FirstInitPassed { get; private set; }

        // PORTED_RVA: 0x5dd294c
        public SeenGiftsHistory(IDictionary<string, object> node)
        {
            _seenGiftIds = new HashSet<string>(node.GetStringList(IdsKey));
            FirstInitPassed = node.GetBool(FirstInitPassedKey, false);
        }

        // PORTED_RVA: 0x5dd2a44
        public bool Contains(string giftId)
        {
            return _seenGiftIds.Contains(giftId);
        }

        // PORTED_RVA: 0x5dd2a9c
        public bool Add(string giftId)
        {
            return _seenGiftIds.Add(giftId);
        }

        // PORTED_RVA: 0x5dd2af4
        public bool Remove(string giftId)
        {
            return _seenGiftIds.Remove(giftId);
        }

        // PORTED_RVA: 0x5dd2b4c
        public void MarkFirstInitPassed()
        {
            FirstInitPassed = true;
        }

        // PORTED_RVA: 0x5dd2b58
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue(IdsKey, _seenGiftIds);
            writer.NextValue();
            writer.WriteKeyValue(FirstInitPassedKey, FirstInitPassed);
            writer.WriteDictionaryEnd();
        }
    }
}
