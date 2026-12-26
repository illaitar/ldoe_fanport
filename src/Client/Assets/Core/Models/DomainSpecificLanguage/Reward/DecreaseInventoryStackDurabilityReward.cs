// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.DecreaseInventoryStackDurabilityReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class DecreaseInventoryStackDurabilityReward : Reward
    {
        private readonly int _cellIndex;
        private readonly IAmount _durability;

        // PORTED_RVA: 0x46e4ef8
        public DecreaseInventoryStackDurabilityReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _cellIndex = descrNode.GetInt("cell_index");
            _durability = BuildTypedDescription<IAmount>(descrNode.GetNode("durability"));
        }

        // PORTED_RVA: 0x46e4fc8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            Inventories equip = entity.Get<Inventories>("equip");
            IInventoryCell cell = equip.InventoryParts[0].Cells[_cellIndex];
            if (!cell.IsEmpty() && cell.Stack is IDurabilityInventoryStack durabilityStack)
            {
                durabilityStack.ChangeDurability(-(int)_durability.Generate(entity, arguments));
                if (durabilityStack.Durability == 0 && durabilityStack.DurabilityStackDescription.Brokeable)
                {
                    equip.RemoveStack(durabilityStack);
                }
            }
            return EmptyRewardResult.Instance;
        }
    }
}
