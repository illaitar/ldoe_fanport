// PORTED_CLASS: Assets.Core.Models.Location.AutoPassingLocationViewDescription
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class AutoPassingLocationViewDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5cecab4
        public IReadOnlyDictionary<string, string> ResourcesToApply { get; }

        // PORTED_RVA: 0x5cecabc
        public string OpenAutoPassingDialogRewardId { get; }

        // PORTED_RVA: 0x5cecac4
        public AutoPassingLocationViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ResourcesToApply = BuildResourcesToApply(descrNode.GetNode("resources_to_apply"));
            OpenAutoPassingDialogRewardId = descrNode.GetString("open_autopassing_dialog_reward_id", "null");
        }

        // PORTED_RVA: 0x5cecb9c
        private static IReadOnlyDictionary<string, string> BuildResourcesToApply(IDictionary<string, object> node)
        {
            if (node == null || node.Count == 0)
            {
                return new Dictionary<string, string>();
            }

            Dictionary<string, string> result = new Dictionary<string, string>(node.Count, StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, object> pair in node)
            {
                result[pair.Key] = pair.Value?.ToString() ?? string.Empty;
            }
            return result;
        }
    }
}
