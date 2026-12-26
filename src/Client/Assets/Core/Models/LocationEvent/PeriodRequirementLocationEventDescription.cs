// PORTED_CLASS: Assets.Core.Models.LocationEvent.PeriodRequirementLocationEventDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.LocationEvent
{
    public class PeriodRequirementLocationEventDescription : PeriodLocationEventDescription
    {
        private readonly IRequirement _playerRequirement;
        private readonly IRequirement _locationRequirement;

        // PORTED_RVA: 0x5ce99d0
        public IRequirement PlayerRequirement => _playerRequirement;

        // PORTED_RVA: 0x5ce99d8
        public IRequirement LocationRequirement => _locationRequirement;

        // PORTED_RVA: 0x5ce951c
        public PeriodRequirementLocationEventDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _playerRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("player_requirement"));
            _locationRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("location_requirement"));
        }
    }
}
