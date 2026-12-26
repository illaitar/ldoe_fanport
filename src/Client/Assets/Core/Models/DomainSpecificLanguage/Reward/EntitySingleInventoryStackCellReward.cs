// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.EntitySingleInventoryStackCellReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class EntitySingleInventoryStackCellReward : EntitySingleInventoryStackReward
    {
        private readonly int _part;
        private readonly int _cell;

        // PORTED_RVA: 0x46ea4bc
        public EntitySingleInventoryStackCellReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _part = descrNode.GetInt("part");
            _cell = descrNode.GetInt("cell");
        }

        // PORTED_RVA: 0x46ea564
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IInventoryCell cell = GetInventories(entity).InventoryParts[_part].Cells[_cell];
            IInventoryStack stack = GetInventoryStack();
            if (cell.IsEmpty())
            {
                cell.Add(stack);
            }
            return new EmptyRewardResult(Type);
        }
    }
}
