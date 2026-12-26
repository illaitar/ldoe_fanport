// PORTED_CLASS: Assets.Core.Models.Builder.Collections.UpdateCollectionAnalyticsConfig
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Collections
{
    public class UpdateCollectionAnalyticsConfig
    {
        // PORTED_RVA: 0x5edf83c
        public bool NeedToSend { get; }
        // PORTED_RVA: 0x5edf844
        public string Category { get; }
        // PORTED_RVA: 0x5edf84c
        public string Action { get; }
        // PORTED_RVA: 0x5edf854
        public string Label { get; }

        // PORTED_RVA: 0x5edf364
        public UpdateCollectionAnalyticsConfig(IDictionary<string, object> descrNode)
        {
            NeedToSend = descrNode.GetBool("need_to_send", false);
            Category = descrNode.GetString("category", string.Empty);
            Action = descrNode.GetString("action", string.Empty);
            Label = descrNode.GetString("label", string.Empty);
        }
    }
}
