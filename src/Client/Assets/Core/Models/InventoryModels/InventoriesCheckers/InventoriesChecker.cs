using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoriesCheckers.InventoryCheckers;
using Assets.Core.Models.InventoryModels.InventoriesCheckers.StacksCheckers;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoriesCheckers
{
    public class InventoriesChecker : global::Assets.Core.Models.Description.Description, IInventoriesChecker, IDescription, IIdentified
    {
        private readonly Descriptions<IInventoryChecker> _inventoryCheckers;
        private readonly Descriptions<IInventoryStacksChecker> _stacksCheckers;

        public InventoriesChecker(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _inventoryCheckers = BuildTypedDescriptions<IInventoryChecker>(descrNode.GetNode("inventory_checkers"));
            _stacksCheckers = BuildTypedDescriptions<IInventoryStacksChecker>(descrNode.GetNode("stack_checkers"));
        }

        private Descriptions<T> BuildTypedDescriptions<T>(IDictionary<string, object> descrNode)
            where T : IDescription
        {
            Descriptions<T> descriptions = new Descriptions<T>();
            foreach (string key in descrNode.Keys)
            {
                IDictionary<string, object> node = descrNode.GetNode(key);
                string type = node.GetString("type", "");
                T item = FactoryManager.Factory.Build<T>(type, new object[] { node });
                descriptions.Add(key, item);
            }
            return descriptions;
        }

        public bool Check(IInventory inventory, IInventoryStack stack)
        {
            IInventoryChecker inventoryChecker = GetInventoryChecker(inventory);
            IInventoryStacksChecker stacksChecker = GetStacksChecker(stack);
            if (!inventoryChecker.Check(stack))
            {
                return false;
            }
            return stacksChecker.Check(inventory);
        }

        private IInventoryStacksChecker GetStacksChecker(IInventoryStack stack)
        {
            if (!_stacksCheckers.TryGetValue(stack.Id, out IInventoryStacksChecker value))
            {
                return TrueStacksChecker.Instance;
            }
            return value;
        }

        private IInventoryChecker GetInventoryChecker(IInventory inventory)
        {
            if (!_inventoryCheckers.TryGetValue(inventory.Id, out IInventoryChecker value))
            {
                return TrueInventoryChecker.Instance;
            }
            return value;
        }
    }
}
