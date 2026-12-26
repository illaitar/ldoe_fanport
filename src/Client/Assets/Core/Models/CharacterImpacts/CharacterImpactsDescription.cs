// PORTED_CLASS: Assets.Core.Models.CharacterImpacts.CharacterImpactsDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Models.CharacterImpacts
{
    public class CharacterImpactsDescription : Description.Description
    {
        // PORTED_RVA: 0x5e5d744
        public Descriptions<CharacterImpactDescription> Impacts { get; }

        // PORTED_RVA: 0x5e5d74c
        public Descriptions<CharacterImpactSystemDescription> ImpactSystems { get; }

        // PORTED_RVA: 0x5e5d754
        public Descriptions<RoadCharacterImpactSystemDescription> RoadsImpactSystems { get; }

        // PORTED_RVA: 0x5e5d75c
        public Descriptions<ICharacterImpactModifierDescription> Modifiers { get; }

        // PORTED_RVA: 0x5e5d764
        public CharacterImpactsDescription(IDictionary<string, object> impactsNode)
            : base(string.Empty, EmptyRaw.Default)
        {
            Impacts = CreateDescriptions(impactsNode.GetNode("impacts"), (nodeId, node) => new CharacterImpactDescription(nodeId, node));
            ImpactSystems = CreateDescriptions(impactsNode.GetNode("systems"), (nodeId, node) => new CharacterImpactSystemDescription(nodeId, node));
            RoadsImpactSystems = CreateDescriptions(impactsNode.GetNode("roads_systems"), (nodeId, node) => new RoadCharacterImpactSystemDescription(nodeId, node));
            Modifiers = CreateDescriptions(impactsNode.GetNode("stat_modifiers"), (nodeId, node) => BuildTypedDescription<ICharacterImpactModifierDescription>(node));
        }
    }
}
