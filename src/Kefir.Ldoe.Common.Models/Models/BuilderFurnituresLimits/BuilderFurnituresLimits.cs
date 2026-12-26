// PORTED_CLASS: Models.BuilderFurnituresLimits.BuilderFurnituresLimits
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Models.BuilderFurnituresCounters;
using Models.Model.Furniture;
using Models.Model.FurnitureDescription;

namespace Models.BuilderFurnituresLimits
{
    public class BuilderFurnituresLimits : IBuilderFurnituresLimits
    {
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IFurnitureDescription> _furnitureReferences;
        private readonly IBuilderFurnituresCounters _counters;
        private readonly IFurniture _furniture;

        // PORTED_RVA: 0x8c4ca34
        public IEnumerable<ValueTuple<IFurnitureDescription, int>> AvailableFurnituresForBuild
        {
            get
            {
                foreach (IFurnitureDescription furnitureRef in _furnitureReferences)
                {
                    if (_furniture.TryGetAmount(furnitureRef, out int amount))
                    {
                        int count = _counters.Get(furnitureRef);
                        if (amount - count > 0)
                        {
                            yield return new ValueTuple<IFurnitureDescription, int>(furnitureRef, amount - count);
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x8c4c9d4
        public BuilderFurnituresLimits(Framework.Legacy.Core.Collection.IReadOnlyCollection<IFurnitureDescription> furnitureReferences, IBuilderFurnituresCounters counters, IFurniture furniture)
        {
            _furnitureReferences = furnitureReferences;
            _counters = counters;
            _furniture = furniture;
        }
    }
}
