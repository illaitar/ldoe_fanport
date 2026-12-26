// PORTED_CLASS: Assets.Core.Models.PlayerInventories.PlayerWorkbenchDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.PlayerInventories
{
    public class PlayerWorkbenchDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5ca0770
        public string Workbench { get; }

        // PORTED_RVA: 0x5ca0778
        public PlayerWorkbenchDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Workbench = descrNode.GetString("workbench", "");
        }
    }
}
