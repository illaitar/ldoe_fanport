// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LocationObjectSetTriggerReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class LocationObjectSetTriggerReward : LocationSetTriggerReward
    {
        private readonly string _componentId;

        // PORTED_RVA: 0x4702858
        public LocationObjectSetTriggerReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _componentId = descrNode.GetString("component_id", "");
        }

        // PORTED_RVA: 0x47029ac
        protected override string GetTriggerId(LocationModel locationModel, IEntity entity, IArguments arguments = null)
        {
            if (arguments != null && arguments.ContainsKey("location_object"))
            {
                LocationObjectModel locationObject = (LocationObjectModel)arguments.GetObject("location_object");
                return locationObject.Description.Components.Get<ITriggerComponentDescription>(_componentId).GetTriggerId(locationModel, locationObject);
            }

            return base.GetTriggerId(locationModel, entity, arguments);
        }
    }
}
