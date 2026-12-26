// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.GramophoneWorkbenchDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public sealed class GramophoneWorkbenchDescription : WorkbenchDescription
    {
        public bool SendTriggerAnalytics { get; }
        public string AnalyticsTriggerLabel { get; }

        // PORTED_RVA: 0x5e83744
        public GramophoneWorkbenchDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SendTriggerAnalytics = descrNode.GetBool("send_trigger_analytics", false);
            AnalyticsTriggerLabel = descrNode.GetString("analytics_trigger_label");
        }
    }
}
