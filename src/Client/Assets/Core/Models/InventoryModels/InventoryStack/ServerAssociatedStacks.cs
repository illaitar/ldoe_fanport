// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.ServerAssociatedStacks
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class ServerAssociatedStacks
    {
        private readonly HashSet<string> _stacks;

        // PORTED_RVA: 0x5d80c60
        public ServerAssociatedStacks(IDictionary<string, object> node)
        {
            _stacks = new HashSet<string>(node.GetStringList("stacks"));
        }

        // PORTED_RVA: 0x5d80d24
        public bool IsServerAssociated(string stackId)
        {
            return _stacks.Contains(stackId);
        }
    }
}
