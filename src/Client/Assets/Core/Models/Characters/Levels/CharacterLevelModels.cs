// PORTED_CLASS: Assets.Core.Models.Characters.Levels.CharacterLevelModels
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.Characters.Levels
{
    public class CharacterLevelModels : DebugDictionary<string, CharacterLevelModel>
    {
        // PORTED_RVA: 0x5e5b908
        public CharacterLevelModels(IDictionary<string, object> descrNode, IDictionary<string, object> initNode)
        {
            foreach (KeyValuePair<string, object> pair in descrNode)
            {
                IDictionary<string, object> levelInitNode = initNode.TryGetNode(pair.Key);
                Add(pair.Key, new CharacterLevelModel(pair.Key, pair.Value as IDictionary<string, object>, levelInitNode));
            }
        }

        // PORTED_RVA: 0x5e5bca8
        public Dictionary<string, object> Serialize()
        {
            Dictionary<string, object> serialized = new Dictionary<string, object>();
            foreach (KeyValuePair<string, CharacterLevelModel> pair in this)
            {
                serialized.Add(pair.Key, pair.Value.Serialize());
            }

            return serialized;
        }
    }
}
