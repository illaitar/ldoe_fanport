// PORTED_CLASS: Models.BuilderFurnitures.BuilderFurnitures
using System;
using Framework.Legacy.Core.Collection;
using Models.BuilderFurnitureCollection;
using Models.BuilderFurnituresCounters;
using Models.BuilderFurnituresLimits;
using Models.Model.Furniture;
using Models.Model.FurnitureDescription;

namespace Models.BuilderFurnitures
{
    public class BuilderFurnitures : IBuilderFurnitures
    {
        private readonly IReadOnlyCollection<IFurnitureDescription> _furnitureReferences;
        private IBuilderFurnituresLimits _limits;
        private readonly IBuilderFurnitureCollection FurnitureCollection;

        // PORTED_RVA: 0x8b03a24
        public IBuilderFurnituresCounters Counters { get; }

        // PORTED_RVA: 0x8b03a2c
        public IBuilderFurnituresLimits Limits => _limits;

        // PORTED_RVA: 0x8b039c4
        public BuilderFurnitures(IBuilderFurnitureCollection furnitureCollection, IBuilderFurnituresCounters counters, IReadOnlyCollection<IFurnitureDescription> furnitureReferences)
        {
            _furnitureReferences = furnitureReferences;
            FurnitureCollection = furnitureCollection;
            Counters = counters;
        }

        // PORTED_RVA: 0x8b03a34
        public void SetFurniture(IFurniture furniture)
        {
            if (_limits != null)
            {
                throw new InvalidOperationException("limits already created");
            }
            _limits = new BuilderFurnituresLimits.BuilderFurnituresLimits(_furnitureReferences, Counters, furniture);
        }

        // PORTED_RVA: 0x8b03b10
        public void UnsetFurniture()
        {
            _limits = null;
        }
    }
}
