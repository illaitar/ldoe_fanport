// PORTED_CLASS: Assets.Core.Models.Builder.EmptyBuilderDamageSnapshot
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Builder.Building;

namespace Assets.Core.Models.Builder
{
    public sealed class EmptyBuilderDamageSnapshot : IBuilderDamageSnapshot
    {
        // PORTED_RVA: 0x5e736f8
        public static readonly IBuilderDamageSnapshot Instance = new EmptyBuilderDamageSnapshot();

        // PORTED_RVA: 0x5e736e8
        private EmptyBuilderDamageSnapshot()
        {
        }

        // PORTED_RVA: 0x5e736f0
        public void Restore(Func<string, IEnumerable<IBuilding>> sectionBuildings)
        {
        }

        // PORTED_RVA: 0x5e736f4
        public void Serialize(ISerializeWriter writer)
        {
        }
    }
}
