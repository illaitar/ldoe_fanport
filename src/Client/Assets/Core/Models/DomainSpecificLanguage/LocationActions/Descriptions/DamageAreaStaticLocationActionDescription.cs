// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.DamageAreaStaticLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Client.Models.Filters.Characters;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class DamageAreaStaticLocationActionDescription : PlayerDamageAreaLocationActionDescription
    {
        public string ElementalAttackId
        {
            // PORTED_RVA: 0x45dadc8
            get;
            // PORTED_RVA: 0x45dadd0
            private set;
        }

        public IAmount Heal
        {
            // PORTED_RVA: 0x45dadd8
            get;
        }

        public float ShotLength
        {
            // PORTED_RVA: 0x45dade0
            get;
        }

        private float Delay
        {
            // PORTED_RVA: 0x45dade8
            get;
        }

        public ICharacterFilter HealAvatarsFilter
        {
            // PORTED_RVA: 0x45dadf0
            get;
        }

        public ICharacterFilter DamageAvatarsFilter
        {
            // PORTED_RVA: 0x45dadf8
            get;
        }

        public IReward HealReward
        {
            // PORTED_RVA: 0x45dae00
            get;
        }

        public IReward DamageReward
        {
            // PORTED_RVA: 0x45dae08
            get;
        }

        public bool GetPositionOnOwner
        {
            // PORTED_RVA: 0x45dae10
            get;
        }

        public string[] ObstacleMask
        {
            // PORTED_RVA: 0x45dae18
            get;
        }

        public bool UsePointOfInterest
        {
            // PORTED_RVA: 0x45dae20
            get;
        }

        public IPointOfInterest Point
        {
            // PORTED_RVA: 0x45dae28
            get;
        }

        public string AnalyticsWeaponId
        {
            // PORTED_RVA: 0x45dae30
            get;
        }

        public IAmount MaxTargets
        {
            // PORTED_RVA: 0x45dae38
            get;
        }

        // PORTED_RVA: 0x45dae40
        public DamageAreaStaticLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ElementalAttackId = descrNode.GetString("elemental_attack_id", string.Empty);
            Heal = BuildTypedDescription<IAmount>(descrNode.GetValue("heal", 0));
            ShotLength = descrNode.GetFloat("shot_length");
            Delay = descrNode.GetFloat("delay");
            Time += Delay;
            HealAvatarsFilter = BuildTypedDescription<ICharacterFilter>(descrNode.TryGetNode("heal_avatars_filter"));
            DamageAvatarsFilter = BuildTypedDescription<ICharacterFilter>(descrNode.TryGetNode("damage_avatars_filter"));
            HealReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("heal_reward"));
            DamageReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("damage_reward"));
            GetPositionOnOwner = descrNode.GetBool("get_position_on_owner", true);
            ObstacleMask = descrNode.GetStringList("obstacle_mask").ToArray();
            UsePointOfInterest = descrNode.GetBool("use_point_of_interest");
            Point = BuildTypedDescription<IPointOfInterest>(descrNode.TryGetNode("point"));
            AnalyticsWeaponId = descrNode.GetString("analytics_weapon_id", string.Empty);
            MaxTargets = BuildTypedDescription<IAmount>(descrNode.GetValue("max_targets", 0));
        }
    }
}
