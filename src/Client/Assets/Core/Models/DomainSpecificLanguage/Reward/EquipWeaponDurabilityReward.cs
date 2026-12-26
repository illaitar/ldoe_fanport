// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.EquipWeaponDurabilityReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class EquipWeaponDurabilityReward : Reward
    {
        private readonly int _durability;

        // PORTED_RVA: 0x46eb3d8
        public EquipWeaponDurabilityReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _durability = descrNode.GetInt("durability");
        }

        // PORTED_RVA: 0x46eb44c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            WeaponInventoryStack weaponStack = (WeaponInventoryStack)entity.Get<CharacterModel>("character").WeaponStack;
            weaponStack.ChangeDurability(-_durability);
            return new EmptyRewardResult(Type);
        }
    }
}
