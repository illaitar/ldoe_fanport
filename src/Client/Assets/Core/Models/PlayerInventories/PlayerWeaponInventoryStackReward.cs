// PORTED_CLASS: Assets.Core.Models.PlayerInventories.PlayerWeaponInventoryStackReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.PlayerInventories
{
    public class PlayerWeaponInventoryStackReward : PlayerInventoryDurabilityStackReward
    {
        private readonly IDictionary<string, string> _slots = new Dictionary<string, string>();

        // PORTED_RVA: 0x5ca011c
        public PlayerWeaponInventoryStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            foreach (KeyValuePair<string, object> pair in descrNode.TryGetNode("slots"))
            {
                _slots.Add(pair.Key, pair.Value.ToString());
            }
        }

        // PORTED_RVA: 0x5ca050c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = default)
        {
            WeaponInventoryStack weaponStack = GetWeaponStack(entity, arguments);
            entity.Context.Player.PlayerInventories.Get(_inventory).Add(weaponStack);
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x5ca06bc
        public WeaponInventoryStack GetWeaponStack(IEntity entity, IArguments arguments = default)
        {
            WeaponInventoryStack stack = (WeaponInventoryStack)CreateStack(entity, arguments);
            stack.SetModules(_slots);
            return stack;
        }
    }
}
