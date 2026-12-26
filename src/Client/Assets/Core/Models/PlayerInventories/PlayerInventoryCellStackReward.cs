// PORTED_CLASS: Assets.Core.Models.PlayerInventories.PlayerInventoryCellStackReward
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.PlayerInventories
{
    public class PlayerInventoryCellStackReward : Reward, IStackReward, IReward, ITyped
    {
        private readonly string _inventory;
        private readonly string _stack;
        private readonly int _part;
        private readonly int _cell;

        // PORTED_RVA: 0x5c9ce0c
        public string Stack => _stack;

        // PORTED_RVA: 0x5c9ce14
        public PlayerInventoryCellStackReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _inventory = descrNode.GetString("inventory", "");
            _stack = descrNode.GetString("stack", "");
            _part = descrNode.GetInt("part", 0);
            _cell = descrNode.GetInt("cell", 0);
        }

        // PORTED_RVA: 0x5c9cf48
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = default)
        {
            IInventories inventories = entity.Get<PlayerInventoriesModel>("player_inventories").Get(_inventory);
            InventoryStackDescription description = References.Instance.InventoryStacks[_stack];
            IInventoryCell cell = inventories.InventoryParts[_part].Cells[_cell];
            IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(description.Type, _stack, description, EmptyRaw.Default);
            stack.SetAdditionalData(AdditionalData);
            if (!cell.IsEmpty())
            {
                cell.Clear();
            }

            cell.Add(stack);
            return new EmptyRewardResult(Type);
        }
    }
}
