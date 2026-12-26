// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.WeaponDamageFilterObjectComponentDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class WeaponDamageFilterObjectComponentDescription : LocationObjectTriggerComponentDescription
    {
        // PORTED_RVA: 0x5fb8a80
        public List<string> WeaponIds { get; }

        // PORTED_RVA: 0x5fb8a88
        public WeaponDamageFilterObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            WeaponIds = descrNode.GetStringList("weapon_ids");
        }
    }
}
