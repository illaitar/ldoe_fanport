// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.ComponentIntAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class ComponentIntAmount : Amount
    {
        private readonly string _componentId;

        // PORTED_RVA: 0x47cc37c
        public ComponentIntAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _componentId = descrNode.GetString("component_id", string.Empty);
        }

        // PORTED_RVA: 0x47cc408
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            LocationModel location = (LocationModel)arguments.GetEntity("location");
            LocationObjectModel locationObject = (LocationObjectModel)arguments.GetObject("location_object");
            return locationObject.Description.Components.Get<LocationIntObjectComponentDescription>(_componentId).GetAmount(location, locationObject);
        }
    }
}
