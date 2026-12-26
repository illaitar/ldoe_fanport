// PORTED_CLASS: Assets.Core.Models.Companions.CompanionLocationCampDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Companions
{
    public sealed class CompanionLocationCampDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x44f74d4
        public string BrainProducerId { get; }

        // PORTED_RVA: 0x44f74dc
        public string PurchaseActionId { get; }

        // PORTED_RVA: 0x44f4be4
        public CompanionLocationCampDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            BrainProducerId = descrNode.GetString("brain", string.Empty);
            PurchaseActionId = descrNode.GetString("purchase_action", string.Empty);
        }
    }
}
