// PORTED_CLASS: Assets.Core.Models.LocationEvent.SingleRequirementLocationEventDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.LocationEvent
{
    public class SingleRequirementLocationEventDescription : SingleLocationEventDescription
    {
        private readonly IRequirement _playerRequirement;
        private readonly IRequirement _locationRequirement;

        // PORTED_RVA: 0x5ceb0c4
        public IRequirement PlayerRequirement => _playerRequirement;

        // PORTED_RVA: 0x5ceb0cc
        public IRequirement LocationRequirement => _locationRequirement;

        // PORTED_RVA: 0x5ceafe8
        public SingleRequirementLocationEventDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _playerRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("player_requirement"));
            _locationRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("location_requirement"));
        }
    }
}
