// PORTED_CLASS: Assets.Core.Models.Placement.BuilderFurnitureCandidate
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Location;
using Assets.Core.Models.Location.FurnitureInitializer;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Placement
{
    public sealed class BuilderFurnitureCandidate : IPlacementCandidateDescription, ITyped
    {
        private const float _defaultWeight = 1f;
        private const string _weightKey = "weight";
        private const string _objectKey = "object_id";
        private readonly IDictionary<string, object> _descrNode;
        private IBuildingFurnitureLocationDescription _building;
        private IFurnitureBuildingDescription _view;
        private string _buildError;

        // PORTED_RVA: 0x5ca8eec
        public string Type => "builder_furniture";

        public string Id { get; }
        public float Weight { get; }
        public string ObjectId { get; }
        public bool SetsPlace { get; }

        // PORTED_RVA: 0x5ca8f4c
        public ICollection<string> AuthoredKeys => _descrNode.Keys;

        // PORTED_RVA: 0x5ca8ff0
        public IBuildingFurnitureLocationDescription Building => _building;

        // PORTED_RVA: 0x5ca8ff8
        public IFurnitureBuildingDescription View => _view;

        // PORTED_RVA: 0x5ca9000
        public string BuildError => _buildError;

        // PORTED_RVA: 0x5ca9008
        public BuilderFurnitureCandidate(string id, IDictionary<string, object> descrNode)
        {
            if (descrNode == null)
            {
                throw new InvalidCastException("loot group candidates['" + id + "'] must be a node, and it is 'null'");
            }
            Id = id;
            Weight = descrNode.GetFloat(_weightKey, _defaultWeight);
            ObjectId = descrNode.GetString(_objectKey, "");
            SetsPlace = descrNode.ContainsKey("position") || descrNode.ContainsKey("rotation");
            _descrNode = descrNode;
        }

        // PORTED_RVA: 0x5ca9290
        public string GetAuthoredString(string key)
        {
            if (_descrNode.TryGetValue(key, out object value))
            {
                return value == null ? string.Empty : value.ToString();
            }
            return "";
        }

        // PORTED_RVA: 0x5ca92ec
        public bool TryPrepare(IClientReferences references)
        {
            if (_building != null)
            {
                return true;
            }
            if (references == null || _buildError != null)
            {
                return false;
            }
            if (!references.BuilderFurnitures.TryGetValue(ObjectId, out IFurnitureBuildingDescription view) || !CanHoldAPlacement(references, view))
            {
                return false;
            }
            _view = view;
            return TryBuild(view);
        }

        // PORTED_RVA: 0x5ca9970
        public bool TryPlace(in PlacementContext context, in BuilderPlaceDescription place)
        {
            if (!TryPrepare(context.References))
            {
                return false;
            }
            if (!context.Grid.CanPutFurniture(_view, place.Position.Item1, place.Position.Item2, place.Rotation))
            {
                return false;
            }
            context.Grid.PutFurniture(_building, context.Location, place.Position.Item1, place.Position.Item2, place.Rotation);
            return true;
        }

        // PORTED_RVA: 0x5ca9420
        public static bool CanHoldAPlacement(IClientReferences references, IFurnitureBuildingDescription view)
        {
            if (!FactoryManager.Factory.HasVariant<IFurnitureInitializer>(view.Type))
            {
                return false;
            }
            if (!FactoryManager.Factory.HasVariant<IBuildingFurnitureLocationDescription>(view.Type))
            {
                return false;
            }
            if (view is IContainerFurnitureBuildingDescription container)
            {
                return HasInventory(references, container);
            }
            return true;
        }

        // PORTED_RVA: 0x5ca962c
        private bool TryBuild(IFurnitureBuildingDescription view)
        {
            try
            {
                Dictionary<string, object> node = new Dictionary<string, object>(_descrNode);
                node["type"] = view.Type;
                node["id"] = ObjectId;
                _building = FactoryManager.Factory.Build<IBuildingFurnitureLocationDescription>(view.Type, node);
                return true;
            }
            catch (Exception ex)
            {
                _buildError = ex.Message;
                return false;
            }
        }

        // PORTED_RVA: 0x5ca9af4
        public static bool HasInventory(IClientReferences references, IContainerFurnitureBuildingDescription container)
        {
            if (string.IsNullOrEmpty(container.Inventory))
            {
                return false;
            }
            return references.Inventories.ContainsKey(container.Inventory);
        }

        // PORTED_RVA: 0x5ca9ca8
        bool IPlacementCandidateDescription.TryPlace(in PlacementContext context, in BuilderPlaceDescription place)
        {
            return TryPlace(in context, in place);
        }
    }
}
