// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.ProducerLocationRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.GlobalMapMovementModel;
using Extensions;
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class ProducerLocationRequirement : Requirement
    {
        private const string ProducerLocationsKey = "producer_locations";
        private readonly string _locationName;

        // PORTED_RVA: 0x4780680
        public ProducerLocationRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _locationName = descrNode.GetString("location_name", "");
        }

        // PORTED_RVA: 0x4780730
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (arguments == null)
            {
                return false;
            }
            IProducerContext producerContext = arguments.Get<IProducerContext>("producer_context");
            if (producerContext == null)
            {
                return false;
            }
            Dictionary<string, string> producerLocations = producerContext.Get<Dictionary<string, string>>(ProducerLocationsKey);
            if (producerLocations == null || producerLocations.Count == 0)
            {
                return false;
            }
            GlobalMapMovement globalMap = entity.Context.Player.Get<GlobalMapMovement>("global_map");
            if (globalMap?.GlobalMapLocationDescription == null)
            {
                return false;
            }
            string currentLocationId = globalMap.GlobalMapLocationDescription.Id;
            if (string.IsNullOrEmpty(_locationName))
            {
                foreach (string value in producerLocations.Values)
                {
                    if (value == currentLocationId)
                    {
                        return true;
                    }
                }
                return false;
            }
            return producerLocations.TryGetValue(_locationName, out string location) && location == currentLocationId;
        }
    }
}
