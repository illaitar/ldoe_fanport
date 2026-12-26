// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.WeaponInventoryStackReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class WeaponInventoryStackReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.DurabilityInventoryStackReward
    {
        // PORTED_RVA: 0x4736e60
        public IDictionary<string, string> Slots { get; }

        // PORTED_RVA: 0x4736e68
        public int SlotIndex { get; }

        // PORTED_RVA: 0x4736e70
        public WeaponInventoryStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            Slots = new Dictionary<string, string>();
            foreach (KeyValuePair<string, object> pair in descrNode.TryGetNode("slots"))
            {
                Slots.Add(pair.Key, pair.Value.ToString());
            }

            SlotIndex = descrNode.GetInt("slot_index", -1);
        }

        // PORTED_RVA: 0x4737298
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            WeaponInventoryStack stack = (WeaponInventoryStack)CreateStack(entity, arguments);
            stack.SetModules(Slots);
            IInventories inventories = GetInventories(entity, arguments);
            if (SlotIndex < 0)
            {
                inventories.Add(stack);
            }
            else
            {
                inventories.Add(stack, 0, SlotIndex);
            }

            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x47374a8
        public WeaponInventoryStack GetWeaponStack(IEntity entity, IArguments arguments = null)
        {
            WeaponInventoryStack stack = (WeaponInventoryStack)CreateStack(entity, arguments);
            stack.SetModules(Slots);
            return stack;
        }
    }
}
