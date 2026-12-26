// PORTED_CLASS: Assets.Core.Models.PlayerPerks.PlayerPerkSlots
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Extensions;

namespace Assets.Core.Models.PlayerPerks
{
    public class PlayerPerkSlots : IModel, ISerializableObject
    {
        private readonly IDictionary<string, IPlayerPerkSlot> _slots;

        // PORTED_RVA: 0x5c97a90
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5c98310
        public IPlayerPerkSlot this[string key] => _slots[key];

        // PORTED_RVA: 0x5c97a98
        public PlayerPerkSlots(Descriptions<PlayerPerkSlotDescription> descriptions, IDictionary<string, object> initNode, ITsNow tsNow)
        {
            _slots = new Dictionary<string, IPlayerPerkSlot>();
            foreach (KeyValuePair<string, PlayerPerkSlotDescription> pair in descriptions)
            {
                _slots[pair.Key] = FactoryManager.Factory.Build<IPlayerPerkSlot>(pair.Value.Type, new object[] { pair.Value, initNode.TryGetNode(pair.Key), tsNow });
            }
        }

        // PORTED_RVA: 0x5c97e94
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (KeyValuePair<string, IPlayerPerkSlot> pair in _slots)
            {
                if (needNext)
                {
                    writer.NextValue();
                }
                writer.WriteKeyValue(pair.Key, pair.Value);
                needNext = true;
            }
            writer.WriteDictionaryEnd();
        }
    }
}
