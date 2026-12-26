// PORTED_CLASS: Assets.Core.Models.PlayerPerks.PlayerPerks
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Game.Dialogs.PlayerPerks;
using Assets.Core.Models.Model;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.PlayerPerks
{
    public class PlayerPerks : IModel, ISerializableObject, IEnumerable<KeyValuePair<string, PlayerPerk>>, IEnumerable
    {
        private readonly Player _player;
        private readonly IRandomModel _random;
        private readonly IDictionary<string, PlayerPerk> _perks;

        // PORTED_RVA: 0x5c983b8
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5c968bc
        public PlayerPerk this[string key] => _perks[key];

        // PORTED_RVA: 0x5c983c0
        public PlayerPerkDescriptions Descriptions { get; }

        // PORTED_RVA: 0x5c983c8
        public IReadOnlyList<string> CurrentLevelUpPerkIds { get; private set; }

        // PORTED_RVA: 0x5c983d8
        public PlayerPerks(Player player, PlayerPerkDescriptions descriptions, IDictionary<string, object> initNode, IRandomModel random)
        {
            Descriptions = descriptions;
            _random = random;
            _player = player;
            _perks = new Dictionary<string, PlayerPerk>();
            foreach (KeyValuePair<string, PlayerPerkDescription> pair in descriptions.Perks)
            {
                IDictionary<string, object> perkNode = initNode.TryGetNode(pair.Key);
                _perks.Add(pair.Key, new PlayerPerk(pair.Value, perkNode));
            }
        }

        // PORTED_RVA: 0x5c9869c
        public void RestoreLastRandomPerks()
        {
            _random.DeactivateTempState(false);
            CurrentLevelUpPerkIds = PlayerPerksHelper.GetLevelUpPerkIds(_player, this, _random);
        }

        // PORTED_RVA: 0x5c98764
        public void SetNextRandomPerks()
        {
            _random.DeactivateTempState(true);
            CurrentLevelUpPerkIds = PlayerPerksHelper.GetLevelUpPerkIds(_player, this, _random);
        }

        // PORTED_RVA: 0x5c9882c
        public bool HasAvailablePerksMoreThan(int minAvailablePerksCount)
        {
            return PlayerPerksHelper.GetAvailablePerksCount(this) > minAvailablePerksCount;
        }

        // PORTED_RVA: 0x5c9884c
        public bool Contains(string key)
        {
            return _perks.ContainsKey(key);
        }

        // PORTED_RVA: 0x5c988f8
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (KeyValuePair<string, PlayerPerk> pair in _perks)
            {
                if (pair.Value.CurrentGradeIndex > 0)
                {
                    if (needNext)
                    {
                        writer.NextValue();
                    }
                    writer.WriteKeyValue(pair.Key, pair.Value);
                    needNext = true;
                }
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5c98d8c
        public IEnumerator<KeyValuePair<string, PlayerPerk>> GetEnumerator()
        {
            return _perks.GetEnumerator();
        }

        // PORTED_RVA: 0x5c98e2c
        IEnumerator IEnumerable.GetEnumerator()
        {
            return _perks.GetEnumerator();
        }
    }
}
