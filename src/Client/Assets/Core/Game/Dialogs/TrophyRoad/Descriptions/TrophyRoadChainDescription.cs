// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Descriptions.TrophyRoadChainDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Descriptions
{
    public class TrophyRoadChainDescription : TypedDescription, ITrophyRoadChainDescription, ITypedDescription, IDescription, global::Assets.Core.Models.Identified.IIdentified, ITyped
    {
        // PORTED_RVA: 0x4e1480c
        public IReadOnlyList<string> ChapterIds { get; }

        // PORTED_RVA: 0x4e14814
        public TrophyRoadChainDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            ChapterIds = descrNode.GetStringList("chapters");
        }

        // PORTED_RVA: 0x4e14894
        public ITrophyRoadChainDescription Resolve(IEntity player)
        {
            return this;
        }

        // PORTED_RVA: 0x4e14898
        public IEnumerable<ITrophyRoadChainDescription> Leaves(Descriptions<ITrophyRoadChainDescription> chains)
        {
            yield return this;
        }
    }
}
