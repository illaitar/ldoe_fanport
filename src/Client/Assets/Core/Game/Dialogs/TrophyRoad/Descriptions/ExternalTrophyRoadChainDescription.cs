// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Descriptions.ExternalTrophyRoadChainDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Descriptions
{
    public class ExternalTrophyRoadChainDescription : TypedDescription, ITrophyRoadChainDescription, ITypedDescription, IDescription, global::Assets.Core.Models.Identified.IIdentified, ITyped
    {
        private readonly string _refId;

        // PORTED_RVA: 0x4e135a4
        public IReadOnlyList<string> ChapterIds
        {
            get => throw new InvalidOperationException("ExternalTrophyRoadChainDescription '" + _refId + "' must be Resolved before querying ChapterIds");
        }

        // PORTED_RVA: 0x4e132e8
        public ExternalTrophyRoadChainDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _refId = descrNode.GetString("id", string.Empty);
        }

        // PORTED_RVA: 0x4e13388
        public ITrophyRoadChainDescription Resolve(IEntity player)
        {
            return Find(player.Context.References.TrophyRoad.Chains).Resolve(player);
        }

        // PORTED_RVA: 0x4e134c0
        private ITrophyRoadChainDescription Find(Descriptions<ITrophyRoadChainDescription> chains)
        {
            if (chains.TryGetValue(_refId, out ITrophyRoadChainDescription chain))
            {
                return chain;
            }
            throw new InvalidOperationException("ExternalTrophyRoadChainDescription refers to chain '" + _refId + "' that is missing in trophy_road_chains");
        }

        // PORTED_RVA: 0x4e1361c
        public IEnumerable<ITrophyRoadChainDescription> Leaves(Descriptions<ITrophyRoadChainDescription> chains)
        {
            return Find(chains).Leaves(chains);
        }
    }
}
