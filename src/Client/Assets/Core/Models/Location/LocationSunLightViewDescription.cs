// PORTED_CLASS: Assets.Core.Models.Location.LocationSunLightViewDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class LocationSunLightViewDescription
    {
        // PORTED_RVA: 0x5d0cb18
        public string Addressables { get; }
        // PORTED_RVA: 0x5d0cb20
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5d0cb28
        public LocationSunLightViewDescription(IDictionary<string, object> descrNode)
        {
            Addressables = descrNode.GetString("addressables", string.Empty);
            IDictionary<string, object> reqNode = descrNode.TryGetNode("requirement");
            Requirement = FactoryManager.Factory.Build<IRequirement>(reqNode.GetString("type", string.Empty), reqNode);
        }

        // PORTED_RVA: 0x5d0ccf0
        private void DebugAddressables()
        {
        }
    }
}
