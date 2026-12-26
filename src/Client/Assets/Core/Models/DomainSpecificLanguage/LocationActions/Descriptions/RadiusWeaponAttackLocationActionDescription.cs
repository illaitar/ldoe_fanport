// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.RadiusWeaponAttackLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class RadiusWeaponAttackLocationActionDescription : WeaponAttackLocationActionDescription
    {
        public float Radius
        {
            // PORTED_RVA: 0x45e18e4
            get;
        }

        public string WaterExplosionReward
        {
            // PORTED_RVA: 0x45e18ec
            get;
        }

        public IAmount ShiftX
        {
            // PORTED_RVA: 0x45e18f4
            get;
        }

        public IAmount ShiftZ
        {
            // PORTED_RVA: 0x45e18fc
            get;
        }

        public bool AllCharacter
        {
            // PORTED_RVA: 0x45e1904
            get;
        }

        // PORTED_RVA: 0x45dcdbc
        public RadiusWeaponAttackLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Radius = descrNode.GetFloat("radius");
            WaterExplosionReward = descrNode.GetString("water_explosion_reward", "fill_shocked_fish_inventory");
            ShiftX = BuildTypedDescription<IAmount>(descrNode.GetValue("shift_x", 0));
            ShiftZ = BuildTypedDescription<IAmount>(descrNode.GetValue("shift_z", 0));
            AllCharacter = descrNode.GetBool("all_character", true);
        }
    }
}
