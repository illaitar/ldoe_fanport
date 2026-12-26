// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.FishFromPondInventoryObjectComponentDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public class FishFromPondInventoryObjectComponentDescription : FakeTriggerComponentDescription
    {
        // PORTED_RVA: 0x5fb0114
        public string Trigger { get; }

        // PORTED_RVA: 0x5fb011c
        public FishFromPondInventoryObjectComponentDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Trigger = descrNode.GetString("trigger", string.Empty);
        }
    }
}
