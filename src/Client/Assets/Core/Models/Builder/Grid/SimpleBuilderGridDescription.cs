// PORTED_CLASS: Assets.Core.Models.Builder.Grid.SimpleBuilderGridDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Core.Models.Typed;

namespace Assets.Core.Models.Builder.Grid
{
    public class SimpleBuilderGridDescription : TypedDescription, IBuilderGridDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private static readonly HashSet<(int, int)> EmptyCells;
        private static readonly HashSet<string> EmptyRegionNames;
        private static readonly string[] EmptyScenarioIds;
        public static readonly SimpleBuilderGridDescription Fallback;

        // PORTED_RVA: 0x5ed84f0
        public bool HasLockMechanism => false;
        // PORTED_RVA: 0x5ed84f8
        public IReadOnlyCollection<string> SpawnScenarioIds => EmptyScenarioIds;
        // PORTED_RVA: 0x5ed8550
        public IReadOnlyCollection<(int, int)> DefaultUnlockedCells => EmptyCells;
        // PORTED_RVA: 0x5ed85a8
        public IReadOnlyCollection<string> RegionNames => EmptyRegionNames;
        // PORTED_RVA: 0x5ed8600
        public IReadOnlyCollection<(int, int)> DisabledCells => EmptyCells;

        // PORTED_RVA: 0x5ed86e0
        static SimpleBuilderGridDescription()
        {
            EmptyCells = new HashSet<(int, int)>();
            EmptyRegionNames = new HashSet<string>();
            EmptyScenarioIds = Array.Empty<string>();
            Fallback = new SimpleBuilderGridDescription("_simple_fallback_", new Dictionary<string, object> { { "type", "simple" } });
        }

        // PORTED_RVA: 0x5ed8658
        public SimpleBuilderGridDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5ed8660
        public IBuilderGridDescription Resolve(IEntity player)
        {
            return this;
        }

        // PORTED_RVA: 0x5ed8664
        public bool IsCellLockedByDefault(int x, int y)
        {
            return false;
        }

        // PORTED_RVA: 0x5ed866c
        public bool IsCellDisabled(int x, int y)
        {
            return false;
        }

        // PORTED_RVA: 0x5ed8674
        public bool TryGetRegionCells(string region, out IReadOnlyCollection<(int, int)> cells)
        {
            cells = EmptyCells;
            return false;
        }
    }
}
