// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.ProcessingLocationObjectDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.LocationObject
{
    public class ProcessingLocationObjectDescription : LocationObjectDescription
    {
        // PORTED_RVA: 0x607e368
        public string StartSound { get; }

        // PORTED_RVA: 0x607e370
        public string LoopSound { get; }

        // PORTED_RVA: 0x607e378
        public string AnalyticsCategory { get; }

        // PORTED_RVA: 0x607e380
        public string AnalyticsAction { get; }

        // PORTED_RVA: 0x607e388
        public string AnalyticsWorkbenchId { get; }

        // PORTED_RVA: 0x607e390
        public string OutputInventoryId { get; }

        // PORTED_RVA: 0x607e398
        public ProcessingLocationObjectDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StartSound = descrNode.GetString("start_sound", "");
            LoopSound = descrNode.GetString("loop_sound", "");
            AnalyticsCategory = descrNode.GetString("analytics_category", "");
            AnalyticsAction = descrNode.GetString("analytics_action", "");
            AnalyticsWorkbenchId = descrNode.GetString("analytics_workbench_id", "");
            OutputInventoryId = descrNode.GetString("output_inventory_id", "");
        }
    }
}
