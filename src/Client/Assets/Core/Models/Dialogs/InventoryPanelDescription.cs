// PORTED_CLASS: Assets.Core.Models.Dialogs.InventoryPanelDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Dialogs
{
    public class InventoryPanelDescription : global::Assets.Core.Models.Description.Description
    {
        public string PathBundle { get; }
        public bool Unload { get; }

        // PORTED_RVA: 0x5f6eda4
        public InventoryPanelDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            PathBundle = descrNode.GetString("path_bundle", string.Empty);
            Unload = descrNode.GetBool("unload", true);
        }

        // PORTED_RVA: 0x5f6ee78
        private void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x5f6ee7c
        public InventoryPanelDescription(string id, bool unload)
            : base(id, null)
        {
            Unload = unload;
        }
    }
}
