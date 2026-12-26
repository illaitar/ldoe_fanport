// PORTED_CLASS: Assets.Core.Models.Characters.Levels.Views.CharacterLevelViews
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Characters.Levels.Views
{
    public class CharacterLevelViews : DebugDictionary<string, CharacterLevelView>
    {
        // PORTED_RVA: 0x5e5bf94
        public CharacterLevelViews(IDictionary<string, object> descrNode)
        {
            foreach (KeyValuePair<string, object> pair in descrNode)
            {
                Add(pair.Key, new CharacterLevelView(pair.Key, pair.Value as IDictionary<string, object>));
            }
        }
    }
}
