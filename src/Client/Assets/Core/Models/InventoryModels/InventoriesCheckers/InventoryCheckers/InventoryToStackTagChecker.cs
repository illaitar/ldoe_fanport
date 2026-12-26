using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoriesCheckers.InventoryCheckers
{
    public class InventoryToStackTagChecker : TypedDescription, IInventoryChecker, IDescription, IIdentified
    {
        private readonly HashSet<string> _tags;
        private readonly bool _include;

        public InventoryToStackTagChecker(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _tags = descrNode.GetHashSetString("tags");
            _include = descrNode.GetBool("include", true);
        }

        public bool Check(IInventoryStack stack)
        {
            return _include == stack.GetDescription().Tags.ContainsAny(_tags);
        }
    }
}
