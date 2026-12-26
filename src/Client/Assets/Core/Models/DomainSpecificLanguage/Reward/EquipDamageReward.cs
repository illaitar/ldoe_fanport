// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.EquipDamageReward
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class EquipDamageReward : Reward
    {
        private readonly HashSet<string> _equip;
        private readonly HashSet<string> _equipTags;
        private readonly IAmount _damage;

        // PORTED_RVA: 0x46ea9a4
        public EquipDamageReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _equip = descrNode.GetHashSetString("equip");
            _equipTags = descrNode.GetHashSetString("equip_tags");
            _damage = BuildTyped<IAmount>(descrNode.GetValue("damage", 0));
        }

        // PORTED_RVA: 0x46eab48
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            int damage = (int)_damage.Generate(entity, arguments);
            Inventories equip = entity.Get<Inventories>("equip");
            foreach (IInventory part in equip.InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (!cell.IsEmpty() && (_equip.Contains(cell.Stack.Id) || _equipTags.ContainsAny(cell.Stack.GetDescription().Tags)))
                    {
                        if (cell.Stack is IDurabilityInventoryStack durabilityStack)
                        {
                            durabilityStack.ChangeDurability(-damage);
                            if (durabilityStack.Durability <= 0)
                            {
                                equip.RemoveStack(durabilityStack);
                            }
                        }
                    }
                }
            }
            return EmptyRewardResult.Instance;
        }
    }
}
