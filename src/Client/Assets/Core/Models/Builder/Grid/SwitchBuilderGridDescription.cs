// PORTED_CLASS: Assets.Core.Models.Builder.Grid.SwitchBuilderGridDescription
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Builder.Grid
{
    public class SwitchBuilderGridDescription : TypedDescription, IBuilderGridDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly List<BuilderGridSwitchCase> _cases;

        // PORTED_RVA: 0x5ed8e08
        public IReadOnlyCollection<string> SpawnScenarioIds => throw new InvalidOperationException($"SwitchBuilderGridDescription '{Id}' must be Resolved before querying SpawnScenarioIds");

        // PORTED_RVA: 0x5ed8e80
        public bool HasLockMechanism => throw new InvalidOperationException($"SwitchBuilderGridDescription '{Id}' must be Resolved before querying HasLockMechanism");

        // PORTED_RVA: 0x5ed8ef8
        public IReadOnlyCollection<(int, int)> DefaultUnlockedCells => throw new InvalidOperationException($"SwitchBuilderGridDescription '{Id}' must be Resolved before querying DefaultUnlockedCells");

        // PORTED_RVA: 0x5ed8fe8
        public IReadOnlyCollection<string> RegionNames => throw new InvalidOperationException($"SwitchBuilderGridDescription '{Id}' must be Resolved before querying RegionNames");

        // PORTED_RVA: 0x5ed90d8
        public IReadOnlyCollection<(int, int)> DisabledCells => throw new InvalidOperationException($"SwitchBuilderGridDescription '{Id}' must be Resolved before querying DisabledCells");

        // PORTED_RVA: 0x5ed8924
        public SwitchBuilderGridDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _cases = descrNode.GetNodeList("cases").Select(raw => new BuilderGridSwitchCase(raw)).ToList();
        }

        // PORTED_RVA: 0x5ed8aa4
        public IBuilderGridDescription Resolve(IEntity player)
        {
            foreach (BuilderGridSwitchCase switchCase in _cases)
            {
                if (switchCase.Requirement.Check(player, player?.Context.Arguments))
                {
                    return switchCase.Grid.Resolve(player);
                }
            }
            return SimpleBuilderGridDescription.Fallback;
        }

        // PORTED_RVA: 0x5ed8f70
        public bool IsCellLockedByDefault(int x, int y)
        {
            throw new InvalidOperationException($"SwitchBuilderGridDescription '{Id}' must be Resolved before querying IsCellLockedByDefault");
        }

        // PORTED_RVA: 0x5ed9060
        public bool TryGetRegionCells(string region, out IReadOnlyCollection<(int, int)> cells)
        {
            throw new InvalidOperationException($"SwitchBuilderGridDescription '{Id}' must be Resolved before querying TryGetRegionCells");
        }

        // PORTED_RVA: 0x5ed9150
        public bool IsCellDisabled(int x, int y)
        {
            throw new InvalidOperationException($"SwitchBuilderGridDescription '{Id}' must be Resolved before querying IsCellDisabled");
        }
    }
}
