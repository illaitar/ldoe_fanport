// PORTED_CLASS: Assets.Core.Models.Builder.Grid.ExternalBuilderGridDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Builder.Grid
{
    public class ExternalBuilderGridDescription : TypedDescription, IBuilderGridDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly string _refId;

        // PORTED_RVA: 0x5ed72f8
        public IReadOnlyCollection<string> SpawnScenarioIds => throw new InvalidOperationException($"ExternalBuilderGridDescription '{Id}' must be Resolved before querying SpawnScenarioIds");

        // PORTED_RVA: 0x5ed7370
        public bool HasLockMechanism => throw new InvalidOperationException($"ExternalBuilderGridDescription '{Id}' must be Resolved before querying HasLockMechanism");

        // PORTED_RVA: 0x5ed73e8
        public IReadOnlyCollection<(int, int)> DefaultUnlockedCells => throw new InvalidOperationException($"ExternalBuilderGridDescription '{Id}' must be Resolved before querying DefaultUnlockedCells");

        // PORTED_RVA: 0x5ed74d8
        public IReadOnlyCollection<string> RegionNames => throw new InvalidOperationException($"ExternalBuilderGridDescription '{Id}' must be Resolved before querying RegionNames");

        // PORTED_RVA: 0x5ed75c8
        public IReadOnlyCollection<(int, int)> DisabledCells => throw new InvalidOperationException($"ExternalBuilderGridDescription '{Id}' must be Resolved before querying DisabledCells");

        // PORTED_RVA: 0x5ed710c
        public ExternalBuilderGridDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _refId = descrNode.GetString("id", string.Empty);
        }

        // PORTED_RVA: 0x5ed71ac
        public IBuilderGridDescription Resolve(IEntity player)
        {
            return player.Context.References.BuilderGrids[_refId].Resolve(player);
        }

        // PORTED_RVA: 0x5ed7460
        public bool IsCellLockedByDefault(int x, int y)
        {
            throw new InvalidOperationException($"ExternalBuilderGridDescription '{Id}' must be Resolved before querying IsCellLockedByDefault");
        }

        // PORTED_RVA: 0x5ed7550
        public bool TryGetRegionCells(string region, out IReadOnlyCollection<(int, int)> cells)
        {
            throw new InvalidOperationException($"ExternalBuilderGridDescription '{Id}' must be Resolved before querying TryGetRegionCells");
        }

        // PORTED_RVA: 0x5ed7640
        public bool IsCellDisabled(int x, int y)
        {
            throw new InvalidOperationException($"ExternalBuilderGridDescription '{Id}' must be Resolved before querying IsCellDisabled");
        }
    }
}
