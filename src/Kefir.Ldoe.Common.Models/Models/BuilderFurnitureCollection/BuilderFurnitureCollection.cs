// PORTED_CLASS: Models.BuilderFurnitureCollection.BuilderFurnitureCollection
using System.Collections.Generic;
using Models.Model.FurnitureDescription;

namespace Models.BuilderFurnitureCollection
{
    public class BuilderFurnitureCollection : IBuilderFurnitureCollection
    {
        private readonly IDictionary<int, IFurnitureDescription> _furnitures = new Dictionary<int, IFurnitureDescription>();

        // PORTED_RVA: 0x8b03b1c
        public BuilderFurnitureCollection()
        {
        }
    }
}
