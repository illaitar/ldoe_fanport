// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.CharacterDecorObjectComponentDescription
using System.Collections.Generic;
using System.Diagnostics;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class CharacterDecorObjectComponentDescription : LocationObjectTriggerComponentDescription
    {
        // PORTED_RVA: 0x5fae8e0
        public string AnimationId { get; }

        // PORTED_RVA: 0x5fae8e8
        public int AnimationIndex { get; }

        // PORTED_RVA: 0x5fae8f0
        public Dictionary<string, string> ItemsAddressables { get; }

        // PORTED_RVA: 0x5fae8f8
        public CharacterDecorObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            AnimationId = descrNode.GetString("animation_id", string.Empty);
            AnimationIndex = descrNode.GetInt("animation_index", 0);
            ItemsAddressables = new Dictionary<string, string>();
            foreach (KeyValuePair<string, object> pair in descrNode.GetNode("items_addressables"))
            {
                ItemsAddressables[pair.Key] = pair.Value.ToString();
            }
        }

        // PORTED_RVA: 0x5faedd4
        [Conditional("UNITY_EDITOR")]
        private void DebugAddressables()
        {
        }
    }
}
