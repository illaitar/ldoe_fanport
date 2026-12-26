// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Price.ArgumentsPlayerInventoryStackPrice
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Price
{
    public class ArgumentsPlayerInventoryStackPrice : Price
    {
        private readonly IAmount _amount;

        // PORTED_RVA: 0x45050a4
        public ArgumentsPlayerInventoryStackPrice(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _amount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("amount", 0));
        }

        // PORTED_RVA: 0x4505298
        public override bool Check(IEntity entity, IArguments arguments = default, int count = 1)
        {
            if (arguments?.GetObject("stack") is IInventoryStack inventoryStack)
            {
                return inventoryStack.GetAmount() >= GetAmountValue(entity, arguments);
            }

            return false;
        }

        // PORTED_RVA: 0x4505408
        private int GetAmountValue(IEntity entity, IArguments arguments = default)
        {
            return (int)_amount.Generate(entity, arguments);
        }

        // PORTED_RVA: 0x45054dc
        public override PaymentResult Pay(IEntity entity, IArguments arguments = default, int count = 1)
        {
            if (arguments?.GetObject("stack") is IInventoryStack inventoryStack && entity is Player player)
            {
                IInventories inventories = player.Character.Inventories;
                int amount = inventoryStack.GetAmount();
                int amountValue = GetAmountValue(entity, arguments);
                if (amount - amountValue > 0)
                {
                    inventoryStack.SetAmount(amount - amountValue);
                    return new PaymentResult(true);
                }

                return new PaymentResult(inventories.RemoveStack(inventoryStack) && amount == amountValue);
            }

            return new PaymentResult(false);
        }
    }
}
