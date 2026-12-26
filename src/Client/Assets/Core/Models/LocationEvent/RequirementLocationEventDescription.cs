// PORTED_CLASS: Assets.Core.Models.LocationEvent.RequirementLocationEventDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.LocationEventAction;
using Extensions;

namespace Assets.Core.Models.LocationEvent
{
    public class RequirementLocationEventDescription : LocationEventDescription
    {
        private readonly IRequirement _playerRequirement;
        private readonly IRequirement _locationRequirement;
        private readonly ILocationEventActionDescription _action;

        // PORTED_RVA: 0x5cea960
        public IRequirement PlayerRequirement => _playerRequirement;

        // PORTED_RVA: 0x5cea968
        public IRequirement LocationRequirement => _locationRequirement;

        // PORTED_RVA: 0x5cea970
        public ILocationEventActionDescription Action => _action;

        // PORTED_RVA: 0x5cea5dc
        public RequirementLocationEventDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _playerRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("player_requirement"));
            _locationRequirement = BuildTypedDescription<IRequirement>(descrNode.GetNode("location_requirement"));
            _action = BuildTypedDescription<ILocationEventActionDescription>(descrNode.GetNode("action"));
        }
    }
}
