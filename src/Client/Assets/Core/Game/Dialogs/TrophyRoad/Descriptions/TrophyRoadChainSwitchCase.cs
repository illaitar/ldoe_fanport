// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Descriptions.TrophyRoadChainSwitchCase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Descriptions
{
    public class TrophyRoadChainSwitchCase
    {
        // PORTED_RVA: 0x4e14a98
        public IRequirement Requirement { get; }

        // PORTED_RVA: 0x4e14aa0
        public ITrophyRoadChainDescription Chain { get; }

        // PORTED_RVA: 0x4e144b8
        public TrophyRoadChainSwitchCase(IDictionary<string, object> descrNode)
        {
            Requirement = FactoryManager.Factory.Build<IRequirement>(descrNode.TryGetNode("requirement"));
            IDictionary<string, object> chainNode = descrNode.GetNode("chain");
            Chain = FactoryManager.Factory.Build<ITrophyRoadChainDescription>(chainNode.GetString("type", string.Empty), string.Empty, chainNode);
        }
    }
}
