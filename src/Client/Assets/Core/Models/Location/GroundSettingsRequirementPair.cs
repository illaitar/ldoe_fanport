// PORTED_CLASS: Assets.Core.Models.Location.GroundSettingsRequirementPair
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class GroundSettingsRequirementPair
    {
        // PORTED_RVA: 0x5cf3eac
        public string GroundSettingsId { get; }

        // PORTED_RVA: 0x5cf3eb4
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x5cf3ebc
        public GroundSettingsRequirementPair(IDictionary<string, object> descrNode)
        {
            GroundSettingsId = descrNode.GetString("ground_settings_id", string.Empty);
            IDictionary<string, object> reqNode = descrNode.TryGetNode("requirement");
            Requirement = FactoryManager.Factory.Build<IRequirement>(reqNode.GetString("type", string.Empty), reqNode);
        }
    }
}
