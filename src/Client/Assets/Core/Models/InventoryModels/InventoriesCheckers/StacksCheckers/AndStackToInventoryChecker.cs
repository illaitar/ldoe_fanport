using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.Inventory;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoriesCheckers.StacksCheckers
{
    public class AndStackToInventoryChecker : TypedDescription, IInventoryStacksChecker, IDescription, IIdentified
    {
        private readonly IList<IInventoryStacksChecker> _checkers;

        public AndStackToInventoryChecker(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _checkers = CreateTypedDescriptionList<IInventoryStacksChecker>(descrNode.GetNodeList("checkers"));
        }

        public bool Check(IInventory inventory)
        {
            return _checkers.All(checker => checker.Check(inventory));
        }
    }
}
