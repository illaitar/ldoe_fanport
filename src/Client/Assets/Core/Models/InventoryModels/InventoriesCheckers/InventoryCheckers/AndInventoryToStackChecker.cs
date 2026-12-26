using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoriesCheckers.InventoryCheckers
{
    public class AndInventoryToStackChecker : TypedDescription, IInventoryChecker, IDescription, IIdentified
    {
        private readonly IList<IInventoryChecker> _checkers;

        public AndInventoryToStackChecker(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _checkers = CreateTypedDescriptionList<IInventoryChecker>(descrNode.GetNodeList("checkers"));
        }

        public bool Check(IInventoryStack stack)
        {
            return _checkers.All(checker => checker.Check(stack));
        }
    }
}
