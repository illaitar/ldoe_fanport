// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ImpactReactionActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ImpactReactionActionDescription : LocationActionDescriptionBase
    {
        public float MinDamageSpeed
        {
            // PORTED_RVA: 0x45dd62c
            get;
        }

        public float AngularVelocityDamageDivider
        {
            // PORTED_RVA: 0x45dd634
            get;
        }

        public string WeaponId
        {
            // PORTED_RVA: 0x45dd63c
            get;
        }

        public IAmount DamageToArmorModifier
        {
            // PORTED_RVA: 0x45dd644
            get;
        }

        public IAmount KillVelocityMultiplier
        {
            // PORTED_RVA: 0x45dd64c
            get;
        }

        public bool InstanceKillAnimalWithStunResist
        {
            // PORTED_RVA: 0x45dd654
            get;
        }

        public HashSet<string> ExcludedAnimals
        {
            // PORTED_RVA: 0x45dd65c
            get;
        }

        public bool UseMinDamage
        {
            // PORTED_RVA: 0x45dd664
            get;
        }

        // PORTED_RVA: 0x45d777c
        public ImpactReactionActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            MinDamageSpeed = descrNode.GetFloat("min_damage_speed");
            AngularVelocityDamageDivider = descrNode.GetFloat("angular_velocity_damage_divider", 100f);
            WeaponId = descrNode.GetString("weapon_id", string.Empty);
            DamageToArmorModifier = BuildTypedDescription<IAmount>(descrNode.GetValue("damage_to_armor_modifier", 1));
            KillVelocityMultiplier = BuildTypedDescription<IAmount>(descrNode.GetValue("kill_velocity_multiplier", 1));
            InstanceKillAnimalWithStunResist = descrNode.GetBool("instance_kill_animal_with_stun_resist");
            ExcludedAnimals = descrNode.GetHashSetString("excluded_animals");
            UseMinDamage = descrNode.GetBool("use_min_damage");
        }
    }
}
