using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoriesCheckers.InventoryCheckers
{
    public class InventoryToStackIdChecker : TypedDescription, IInventoryChecker, IDescription, IIdentified
    {
        private readonly HashSet<string> _stacks;
        private readonly bool _include;

        public InventoryToStackIdChecker(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _stacks = descrNode.GetHashSetString("stacks");
            _include = descrNode.GetBool("include", true);
        }

        public bool Check(IInventoryStack stack)
        {
            return _include == _stacks.Contains(stack.Id);
        }
    }
}
