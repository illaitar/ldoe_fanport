// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.WorkbenchSendRecipeAnalyticsDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class WorkbenchSendRecipeAnalyticsDescription
    {
        // PORTED_RVA: 0x5ea8328
        public bool SendAnalytics { get; }

        // PORTED_RVA: 0x5ea8330
        public string Category { get; }

        // PORTED_RVA: 0x5ea8338
        public string Action { get; }

        // PORTED_RVA: 0x5ea6a0c
        public WorkbenchSendRecipeAnalyticsDescription(IDictionary<string, object> descrNode)
        {
            SendAnalytics = descrNode.GetBool("send_analytics", false);
            Category = descrNode.GetString("category", string.Empty);
            Action = descrNode.GetString("action", string.Empty);
        }
    }
}
