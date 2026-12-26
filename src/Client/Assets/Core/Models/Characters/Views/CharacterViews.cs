// PORTED_CLASS: Assets.Core.Models.Characters.Views.CharacterViews
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Description;

namespace Assets.Core.Models.Characters.Views
{
    public class CharacterViews : DebugDictionary<string, CharacterView>
    {
        // PORTED_RVA: 0x5e4f4e4
        public CharacterViews(IDictionary<string, object> descrNode)
        {
            foreach (KeyValuePair<string, object> pair in descrNode)
            {
                Add(pair.Key, new CharacterView(pair.Key, pair.Value as IDictionary<string, object>));
            }
        }
    }
}
