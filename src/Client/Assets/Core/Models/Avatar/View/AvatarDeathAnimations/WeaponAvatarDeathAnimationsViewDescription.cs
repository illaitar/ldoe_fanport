// PORTED_CLASS: Assets.Core.Models.Avatar.View.AvatarDeathAnimations.WeaponAvatarDeathAnimationsViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Avatar.View.AvatarDeathAnimations
{
    public class WeaponAvatarDeathAnimationsViewDescription : AvatarDeathAnimationsViewDescription
    {
        private readonly Dictionary<string, List<string>> _items;

        // PORTED_RVA: 0x5f42030
        public WeaponAvatarDeathAnimationsViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _items = new Dictionary<string, List<string>>();
            IDictionary<string, object> itemsNode = descrNode.GetNode("items");
            foreach (KeyValuePair<string, object> pair in itemsNode)
            {
                _items[pair.Key] = itemsNode.GetStringList(pair.Key);
            }
        }

        // PORTED_RVA: 0x5f423b8
        public override bool Contains(string key)
        {
            return _items.ContainsKey(key);
        }

        // PORTED_RVA: 0x5f42410
        public override List<string> GetDeathAnimations(string key)
        {
            return _items[key];
        }
    }
}
