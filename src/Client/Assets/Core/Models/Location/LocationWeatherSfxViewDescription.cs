// PORTED_CLASS: Assets.Core.Models.Location.LocationWeatherSfxViewDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Location
{
    public sealed class LocationWeatherSfxViewDescription
    {
        // PORTED_RVA: 0x5d12248
        public string PrefabId { get; }
        // PORTED_RVA: 0x5d12250
        public string DynamicLightDataAddressables { get; }
        // PORTED_RVA: 0x5d12258
        public string FixedLightDataAddressables { get; }
        // PORTED_RVA: 0x5d12260
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5d10af0
        public LocationWeatherSfxViewDescription(IDictionary<string, object> descrNode)
        {
            PrefabId = descrNode.GetString("prefab_id", string.Empty);
            DynamicLightDataAddressables = descrNode.GetString("dynamic_light_data_addressables", string.Empty);
            FixedLightDataAddressables = descrNode.GetString("fixed_light_data_addressables", string.Empty);
            IDictionary<string, object> reqNode = descrNode.TryGetNode("requirement");
            Requirement = FactoryManager.Factory.Build<IRequirement>(reqNode.GetString("type", string.Empty), reqNode);
        }

        // PORTED_RVA: 0x5d12268
        private void DebugAddressables()
        {
        }
    }
}
