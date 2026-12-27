// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.ResourceLocationRequirementDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public sealed class ResourceLocationRequirementDescription : LocationRequirementDescription
    {
        // PORTED_RVA: 0x5003590
        public string ResourceId { get; }

        // PORTED_RVA: 0x5003598
        public IAmount RequiredAmount { get; }

        // PORTED_RVA: 0x50035a0
        public ResourceLocationRequirementDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ResourceId = descrNode.GetString("resource_id", string.Empty);
            RequiredAmount = global::Assets.Core.Factory.FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("required_amount", 0));
        }
    }
}
