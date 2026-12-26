// PORTED_CLASS: Assets.Core.Models.Builder.BuilderInitializers.BuilderBuildingsInitializer`1
using System.Collections.Generic;
using Assets.Core.Models.Builder.BuilderInitializers.Context;
using Assets.Core.Models.Entity;
using Extensions;
using Models.Model.PrimitiveBuilder.Descriptions;

namespace Assets.Core.Models.Builder.BuilderInitializers
{
    public abstract class BuilderBuildingsInitializer<TDescription> : IBuilderBuildingsInitializer where TDescription : IBuilderBuildingsInitializerDescription
    {
        protected readonly string _gridId;
        protected readonly EntityContext _context;
        protected readonly BuildingType _buildingType;
        protected readonly IDictionary<string, object> _guidToBuildingItem = new Dictionary<string, object>();
        protected readonly IDictionary<string, object> _buildingItemsById = new Dictionary<string, object>();
        protected readonly IDictionary<string, object> _rawBuildings = new Dictionary<string, object>();

        // PORTED_RVA: 0x80f0434
        public TDescription Description { get; }

        // PORTED_RVA: 0x80f043c
        protected BuilderBuildingsInitializer(TDescription description, IBuildingsInitializerContext initializerContext)
        {
            Description = description;
            _gridId = initializerContext.GridId;
            _context = initializerContext.Context;
            _buildingType = initializerContext.BuildingType;
            BuildRawBuildings(initializerContext);
            foreach (string key in _rawBuildings.Keys)
            {
                IDictionary<string, object> rawItem = _rawBuildings.GetNode(key);
                rawItem["index"] = key;
                _guidToBuildingItem[rawItem.GetNode("building").GetString("guid", string.Empty)] = rawItem;
                _buildingItemsById[rawItem.GetString("description_id", string.Empty)] = rawItem;
            }
        }

        // PORTED_RVA: 0x80f0bb8
        private void BuildRawBuildings(IBuildingsInitializerContext initializerContext)
        {
            IDictionary<string, object> items = initializerContext.RawBuildingsCollection.TryGetNode("items");
            foreach (KeyValuePair<string, object> kvp in items)
            {
                IDictionary<string, object> rawItem = (IDictionary<string, object>)kvp.Value;
                if (IsBuildingContainsInReferences(rawItem.GetString("description_id", string.Empty)))
                {
                    _rawBuildings.Add(kvp.Key, kvp.Value);
                }
            }
        }

        // PORTED_RVA: 0x80f1030
        private bool IsBuildingContainsInReferences(string buildingId)
        {
            switch (_buildingType)
            {
                case BuildingType.Furniture:
                case BuildingType.WallDecor:
                    return _context.References.BuilderFurnitures.ContainsKey(buildingId);
                case BuildingType.Wall:
                    return _context.References.BuilderWalls.ContainsKey(buildingId);
                case BuildingType.Foundation:
                    return _context.References.BuilderFoundaments.ContainsKey(buildingId);
                default:
                    return false;
            }
        }

        // PORTED_RVA: 0x80f111c
        public void Clear()
        {
            _rawBuildings.Clear();
            _guidToBuildingItem.Clear();
            _buildingItemsById.Clear();
            OnClear();
        }

        protected abstract void OnClear();
    }
}
