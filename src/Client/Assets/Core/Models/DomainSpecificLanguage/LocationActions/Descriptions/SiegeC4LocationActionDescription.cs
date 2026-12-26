// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.SiegeC4LocationActionDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class SiegeC4LocationActionDescription : LocationActionDescriptionBase
    {
        public float BuildingDamageDelay
        {
            // PORTED_RVA: 0x45e304c
            get;
            // PORTED_RVA: 0x45e3054
            private set;
        }

        public float CharactersDamageDelay
        {
            // PORTED_RVA: 0x45e305c
            get;
            // PORTED_RVA: 0x45e3064
            private set;
        }

        public string WeaponId
        {
            // PORTED_RVA: 0x45e306c
            get;
            // PORTED_RVA: 0x45e3074
            private set;
        }

        public IReward MakeReward
        {
            // PORTED_RVA: 0x45e307c
            get;
            // PORTED_RVA: 0x45e3084
            private set;
        }

        // PORTED_RVA: 0x45e308c
        public SiegeC4LocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            BuildingDamageDelay = descrNode.GetFloat("building_damage_delay");
            CharactersDamageDelay = descrNode.GetFloat("characters_damage_delay");
            WeaponId = descrNode.GetString("weapon_id");
            MakeReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("make_reward"));
        }
    }
}
