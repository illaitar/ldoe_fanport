// PORTED_CLASS: Assets.Core.Models.Characters.Levels.CharacterLevelModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Characters.Levels
{
    public class CharacterLevelModel
    {
        // PORTED_RVA: 0x5e5b7fc
        // PORTED_RVA: 0x5e5b804
        public string Id { get; private set; }

        // PORTED_RVA: 0x5e5b80c
        // PORTED_RVA: 0x5e5b814
        public int PriceAmount { get; private set; }

        // PORTED_RVA: 0x5e5b81c
        public CharacterLevelModel(string id, IDictionary<string, object> descrNode, IDictionary<string, object> initNode)
        {
            Id = id;
            PriceAmount = descrNode.GetInt("price_amount", 0);
        }

        // PORTED_RVA: 0x5e5b8a0
        public Dictionary<string, object> Serialize()
        {
            return new Dictionary<string, object>();
        }
    }
}
