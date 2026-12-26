// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.View.FuelWorkbenchView
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench.View
{
    public class FuelWorkbenchView : WorkbenchView
    {
        // PORTED_RVA: 0x5ea9bc4
        public string UseSound { get; }

        // PORTED_RVA: 0x5ea9bcc
        public FuelWorkbenchView(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            UseSound = descrNode.GetString("use_sound", "sounds/other/fire");
        }
    }
}
