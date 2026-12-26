// PORTED_CLASS: Assets.Core.Models.Location.CollectionBuildingFurnitureLocationDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class CollectionBuildingFurnitureLocationDescription : BuildingFurnitureLocationDescription
    {
        private readonly Dictionary<string, int> _collection = new Dictionary<string, int>();

        // PORTED_RVA: 0x5ceebec
        public IReadOnlyDictionary<string, int> Collection => _collection;

        // PORTED_RVA: 0x5cee7fc
        public CollectionBuildingFurnitureLocationDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IDictionary<string, object> node = descrNode.GetNode("collection");
            foreach (string key in node.Keys)
            {
                _collection.Add(key, node.GetInt(key, 0));
            }
        }
    }
}
