// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerInventoryStackTagAmountRequirement
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.PlayerInventories;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlayerInventoryStackTagAmountRequirement : Requirement
    {
        private readonly IAmount _amount;
        private readonly string _inventory;
        private readonly string _tag;
        private readonly int _part;
        private readonly int _cell;

        // PORTED_RVA: 0x476f934
        public string Inventory => _inventory;

        // PORTED_RVA: 0x476f93c
        public int Part => _part;

        // PORTED_RVA: 0x476f944
        public int Cell => _cell;

        // PORTED_RVA: 0x476f6bc
        public PlayerInventoryStackTagAmountRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _amount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("amount", 0));
            _inventory = descrNode.GetString("inventory", "");
            _tag = descrNode.GetString("tag", "");
            _part = descrNode.GetInt("part", 0);
            _cell = descrNode.GetInt("cell", 0);
        }

        // PORTED_RVA: 0x476f94c
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            IInventories inventories = entity.Get<PlayerInventoriesModel>("player_inventories").Get(_inventory);
            int targetAmount = (int)_amount.Generate(entity, arguments);
            IInventoryCell cell = inventories.InventoryParts[_part].Cells[_cell];
            if (cell.IsEmpty() || !cell.Stack.GetDescription().Tags.Contains(_tag))
            {
                return false;
            }
            return cell.Stack.GetAmount() >= targetAmount;
        }

        // PORTED_RVA: 0x476fe60
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            bool exists = references.PlayerInventoryDescriptions.ContainsKey(_inventory);
            if (!exists)
            {
                logFunc(this, "There is no " + _inventory + " player inventory");
            }
            return exists;
        }
    }
}
