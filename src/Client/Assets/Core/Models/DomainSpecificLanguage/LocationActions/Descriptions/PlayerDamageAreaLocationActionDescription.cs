// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.PlayerDamageAreaLocationActionDescription
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Client.Models.Filters.Characters;
using Extensions;
using System.Collections.Generic;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class PlayerDamageAreaLocationActionDescription : TickLocationActionDescription
    {
        public float Time
        {
            // PORTED_RVA: 0x45e0c50
            get;
            // PORTED_RVA: 0x45e0c58
            protected set;
        }

        public float Distance
        {
            // PORTED_RVA: 0x45e0c60
            get;
        }

        public IAmount Damage
        {
            // PORTED_RVA: 0x45e0c68
            get;
        }

        public int PartId
        {
            // PORTED_RVA: 0x45e0c70
            get;
        }

        public int CellId
        {
            // PORTED_RVA: 0x45e0c78
            get;
        }

        public HashSet<string> SaveEquips
        {
            // PORTED_RVA: 0x45e0c80
            get;
        }

        public int EquipReceiveDamage
        {
            // PORTED_RVA: 0x45e0c88
            get;
        }

        public int Angle
        {
            // PORTED_RVA: 0x45e0c90
            get;
        }

        public ICharacterFilter TargetRewardFilter
        {
            // PORTED_RVA: 0x45e0c98
            get;
        }

        public bool AllCharacter
        {
            // PORTED_RVA: 0x45e0ca0
            get;
        }

        // PORTED_RVA: 0x45db350
        public PlayerDamageAreaLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Time = descrNode.GetFloat("time");
            float distance = descrNode.GetFloat("distance");
            Distance = distance * distance;
            Damage = BuildTypedDescription<IAmount>(descrNode.GetValue("damage", 0));
            PartId = descrNode.GetInt("part_id");
            CellId = descrNode.GetInt("cell_id");
            SaveEquips = descrNode.GetHashSetString("save_equips");
            EquipReceiveDamage = descrNode.GetInt("equip_receive_damage", 1);
            Angle = descrNode.GetInt("angle");
            AllCharacter = descrNode.GetBool("all_character");
            TargetRewardFilter = BuildTypedDescription<ICharacterFilter>(descrNode.TryGetNode("target_reward_filter"));
        }
    }
}
