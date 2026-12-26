// PORTED_CLASS: Assets.Core.Models.WeaponStats.CharacterModifyWeaponStatDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.WeaponStats
{
    public class CharacterModifyWeaponStatDescription : WeaponStatDescription
    {
        public string Stat { get; private set; }

        // PORTED_RVA: 0x5b746e4
        public CharacterModifyWeaponStatDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Stat = descrNode.GetString("stat");
        }
    }
}
