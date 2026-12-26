// PORTED_CLASS: Assets.Core.Models.LocationEventAction.RequirementLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.LocationEventAction
{
    public class RequirementLocationEventActionDescription : LocationEventActionDescription
    {
        protected readonly IRequirement _locationRequirement;
        protected readonly IRequirement _playerRequirement;
        protected readonly ILocationEventActionDescription _action;

        // PORTED_RVA: 0x5ce0294
        public RequirementLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IDictionary<string, object> locationReqNode = descrNode.TryGetNode("location_requirement");
            IDictionary<string, object> playerReqNode = descrNode.TryGetNode("player_requirement");
            IDictionary<string, object> actionNode = descrNode.GetNode("action");
            _action = FactoryManager.Factory.Build<ILocationEventActionDescription>(actionNode.GetString("type", ""), new object[] { actionNode });
            if (playerReqNode.Count != 0)
            {
                _playerRequirement = FactoryManager.Factory.Build<IRequirement>(playerReqNode.GetString("type", ""), new object[] { playerReqNode });
            }
            if (locationReqNode.Count != 0)
            {
                _locationRequirement = FactoryManager.Factory.Build<IRequirement>(locationReqNode.GetString("type", ""), new object[] { locationReqNode });
            }
        }

        // PORTED_RVA: 0x5ce0970
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            if (Check(player, location, arguments))
            {
                _action.Make(player, location, arguments);
            }
        }

        // PORTED_RVA: 0x5ce081c
        protected bool Check(IEntity player, IEntity location, IArguments arguments)
        {
            bool locationOk = _locationRequirement == null || _locationRequirement.Check(location, arguments);
            bool playerOk = _playerRequirement == null || _playerRequirement.Check(player, arguments);
            return playerOk && locationOk;
        }
    }
}
