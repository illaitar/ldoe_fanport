// PORTED_CLASS: Client.Models.Resources.Behaviour.ResourceChangeOnHitBehaviourDescription
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Resources;
using Extensions;

namespace Client.Models.Resources.Behaviour
{
    public sealed class ResourceChangeOnHitBehaviourDescription : Description, IStatBehaviourDescription, IDescription, IIdentified
    {
        // PORTED_RVA: 0x4a2ed24
        public HashSet<string> IgnoreWeaponIds { get; }
        // PORTED_RVA: 0x4a2ed2c
        public bool IsInverted { get; }
        // PORTED_RVA: 0x4a2ed34
        public bool IgnoreDamageLessOrEqualThanZero { get; }
        // PORTED_RVA: 0x4a2ed3c
        public bool IgnoreDamageWithoutWeapon { get; }
        // PORTED_RVA: 0x4a2ed44
        public IAmount ResourceChangeAmount { get; }
        // PORTED_RVA: 0x4a2ed4c
        public IReward ResourceChangeReward { get; }

        // PORTED_RVA: 0x4a2ed54
        public ResourceChangeOnHitBehaviourDescription(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("type", string.Empty), descrNode)
        {
            IgnoreWeaponIds = descrNode.GetHashSetString("ignore_weapon_ids");
            IsInverted = descrNode.GetBool("is_inverted", false);
            IgnoreDamageLessOrEqualThanZero = descrNode.GetBool("ignore_damage_less_or_equal_than_zero", false);
            IgnoreDamageWithoutWeapon = descrNode.GetBool("ignore_damage_without_weapon", false);
            object changeAmountNode = descrNode.GetValue<object>("resource_change_amount");
            ResourceChangeAmount = BuildTypedDescription<IAmount>(changeAmountNode, 0);
            ResourceChangeReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("resource_change_reward"));
        }

        // PORTED_RVA: 0x4a2f040
        public IStatBehaviour BuildBehaviour(IResource resource, IDictionary<string, object> _, IReadOnlyArguments arguments)
        {
            return new ResourceChangeOnHitBehaviour(resource, this, arguments);
        }
    }
}
