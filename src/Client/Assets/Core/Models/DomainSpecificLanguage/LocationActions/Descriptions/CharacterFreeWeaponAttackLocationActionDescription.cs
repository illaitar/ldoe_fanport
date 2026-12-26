// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CharacterFreeWeaponAttackLocationActionDescription
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class CharacterFreeWeaponAttackLocationActionDescription : LocationActionDescriptionBase
    {
        public string StackId
        {
            // PORTED_RVA: 0x45d8f34
            get;
        }

        public string WeaponId
        {
            // PORTED_RVA: 0x45d8f3c
            get;
        }

        public string PrefabId
        {
            // PORTED_RVA: 0x45d8f44
            get;
        }

        public int ShotCost
        {
            // PORTED_RVA: 0x45d8f4c
            get;
        }

        // PORTED_RVA: 0x45d8f54
        public CharacterFreeWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StackId = descrNode.GetString("stack_id", string.Empty);
            WeaponId = descrNode.GetString("weapon", string.Empty);
            PrefabId = descrNode.GetString("prefab_name", string.Empty);
            ShotCost = descrNode.GetInt("shot_cost");
        }
    }
}
