// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Descriptions.SwitchTrophyRoadChainDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Descriptions
{
    public class SwitchTrophyRoadChainDescription : TypedDescription, ITrophyRoadChainDescription, ITypedDescription, IDescription, global::Assets.Core.Models.Identified.IIdentified, ITyped
    {
        private readonly TrophyRoadChainSwitchCase[] _cases;

        // PORTED_RVA: 0x4e13df4
        public IReadOnlyList<TrophyRoadChainSwitchCase> Cases => _cases;

        // PORTED_RVA: 0x4e14288
        public IReadOnlyList<string> ChapterIds => throw new InvalidOperationException("SwitchTrophyRoadChainDescription '" + Id + "' must be Resolved before querying ChapterIds");

        // PORTED_RVA: 0x4e13dfc
        public SwitchTrophyRoadChainDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            _cases = descrNode.GetNodeList("cases").Select(raw => new TrophyRoadChainSwitchCase(raw)).ToArray();
            if (_cases.Length == 0)
            {
                throw new ArgumentException("SwitchTrophyRoadChainDescription '" + Id + "' has no cases");
            }
        }

        // PORTED_RVA: 0x4e14004
        public ITrophyRoadChainDescription Resolve(IEntity player)
        {
            foreach (TrophyRoadChainSwitchCase switchCase in _cases)
            {
                if (switchCase.Requirement.Check(player, player?.Context.Arguments))
                {
                    return switchCase.Chain.Resolve(player);
                }
            }
            return _cases[_cases.Length - 1].Chain.Resolve(player);
        }

        // PORTED_RVA: 0x4e14300
        public IEnumerable<ITrophyRoadChainDescription> Leaves(Descriptions<ITrophyRoadChainDescription> chains)
        {
            return _cases.SelectMany(switchCase => switchCase.Chain.Leaves(chains));
        }
    }
}
