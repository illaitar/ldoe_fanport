// PORTED_CLASS: Assets.Core.Models.Builder.BuildingCollections.FurnitureBuildings.FurnitureBuildings
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderInitializers;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Grid;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Assets.Core.Factory;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Builder.BuildingCollections.FurnitureBuildings
{
    public class FurnitureBuildings : IFurnitureBuildings, IModel, ISerializableObject, IEnumerable<IFurnitureBuilding>, IEnumerable, IBuildingsCollection
    {
        private readonly EntityContext _entityContext;
        private readonly ITsNow _tsNow;
        private readonly IDictionary<string, IFurnitureBuilding> _buildings;
        private readonly IDictionary<string, IList<IFurnitureBuilding>> _typedBuildings = new Dictionary<string, IList<IFurnitureBuilding>>();

        // PORTED_RVA: 0x5ee20ac
        // PORTED_RVA: 0x5ee215c
        public event Action<IFurnitureBuilding> Removed;

        // PORTED_RVA: 0x5ee220c
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5ee2214
        public int Count => _buildings.Count;

        // PORTED_RVA: 0x5ee22b4
        public IEnumerable<string> Keys => _buildings.Keys;

        // PORTED_RVA: 0x5ee2358
        public IEnumerable<IFurnitureBuilding> Values => _buildings.Values;

        // PORTED_RVA: 0x5ee23fc
        public IFurnitureBuilding this[string key] => _buildings[key];

        // PORTED_RVA: 0x5ee24a4
        public IDictionary<string, IList<IFurnitureBuilding>> TypedBuildings => _typedBuildings;

        // PORTED_RVA: 0x5ee24ac
        public FurnitureBuildings(EntityContext entityContext, IFurnitureBuildingsInitializer buildingsInitializer, ITsNow tsNow)
        {
            _entityContext = entityContext;
            _tsNow = tsNow;
            _buildings = new Dictionary<string, IFurnitureBuilding>();
            foreach ((IFurnitureBuilding building, BuildingsInitializerAddRule _) in buildingsInitializer.GetBuildings().Where(item => item.Item2 == BuildingsInitializerAddRule.ExistItem))
            {
                _buildings.Add(building.UId, building);
                if (_typedBuildings.Keys.Contains(building.Id))
                {
                    _typedBuildings[building.Id].Add(building);
                }
                else
                {
                    _typedBuildings.Add(building.Id, new List<IFurnitureBuilding> { building });
                }
            }
        }

        // PORTED_RVA: 0x5ee2edc
        public void Attach()
        {
            foreach (IFurnitureBuilding building in _buildings.Values)
            {
                AttachBuilding(building);
            }
        }

        // PORTED_RVA: 0x5ee3340
        public void Detach()
        {
            foreach (IFurnitureBuilding building in _buildings.Values)
            {
                DetachBuilding(building);
            }
        }

        // PORTED_RVA: 0x5ee37a8
        private static string GetNewUniqueIndex()
        {
            return Guid.NewGuid().ToString();
        }

        // PORTED_RVA: 0x5ee31e8
        private static void AttachBuilding(IFurnitureBuilding building)
        {
            building.Attach();
            building.Changed += OnBuildingChanged;
        }

        // PORTED_RVA: 0x5ee37d8
        private static void OnBuildingChanged(IBuilding building)
        {
            MarkChanged();
        }

        // PORTED_RVA: 0x5ee364c
        private static void DetachBuilding(IFurnitureBuilding building)
        {
            building.Changed -= OnBuildingChanged;
            building.Detach();
        }

        // PORTED_RVA: 0x5ee38a4
        public int CountFurniture(IFurnitureBuildingDescription description)
        {
            return this.Count(furniture => furniture.Description.CountTag == description.CountTag);
        }

        // PORTED_RVA: 0x5ee3990
        public IEnumerable<IFurnitureBuilding> GetByType(string type)
        {
            return this.Where(building => building.Description.Type == type);
        }

        // PORTED_RVA: 0x5ee3a7c
        public IEnumerable<IFurnitureBuilding> GetById(string id)
        {
            return this.Where(building => building.Description.Id == id);
        }

        // PORTED_RVA: 0x5ee3b68
        public string AddItem(string newBuildingGuid, IFurnitureBuildingDescription description)
        {
            if (string.IsNullOrEmpty(newBuildingGuid))
            {
                newBuildingGuid = GetNewUniqueIndex();
            }
            Dictionary<string, object> initNode = new Dictionary<string, object> { { "guid", newBuildingGuid } };
            IFurnitureBuilding building = Build(description, initNode);
            return AddItem(building, newBuildingGuid);
        }

        // PORTED_RVA: 0x5ee447c
        public string AddItem(IFurnitureBuilding building)
        {
            string uniqueIndex = GetNewUniqueIndex();
            CallAdded();
            return AddItem(building, uniqueIndex);
        }

        // PORTED_RVA: 0x5ee3f18
        private string AddItem(IFurnitureBuilding building, string newUniqueIndex)
        {
            building.SetUId(newUniqueIndex);
            AttachBuilding(building);
            _buildings.Add(newUniqueIndex, building);
            if (_typedBuildings.Keys.Contains(building.Id))
            {
                _typedBuildings[building.Id].Add(building);
            }
            else
            {
                _typedBuildings.Add(building.Id, new List<IFurnitureBuilding> { building });
            }
            MarkChanged();
            return newUniqueIndex;
        }

        // PORTED_RVA: 0x5ee44dc
        public void RemoveItem(string index)
        {
            IFurnitureBuilding building = _buildings[index];
            _typedBuildings.Remove(building.Id);
            DetachBuilding(building);
            _buildings.Remove(index);
            CallRemoved(building);
        }

        // PORTED_RVA: 0x5ee3c80
        private IFurnitureBuilding Build(IFurnitureBuildingDescription description, IDictionary<string, object> initNode)
        {
            return FactoryManager.Factory.Build<IFurnitureBuilding>(
                description.Type,
                initNode.GetString("guid", string.Empty),
                _entityContext,
                description,
                _tsNow,
                initNode);
        }

        // PORTED_RVA: 0x5ee4770
        public void Clear()
        {
            Detach();
            _buildings.Clear();
            MarkChanged();
        }

        // PORTED_RVA: 0x5ee4820
        public void FillGrid(IBuilderGridModel grid)
        {
            foreach (KeyValuePair<string, IFurnitureBuilding> kvp in _buildings)
            {
                IFurnitureBuilding building = kvp.Value;
                RectInt rect = building.FurnitureDescription.CalcNecessaryPlace(building.X, building.Y, building.RotationIndex);
                grid.SetRectItem(rect, new IndexedItem(building.Id, kvp.Key));
            }
        }

        // PORTED_RVA: 0x5ee4e70
        public bool ContainsBuilding(IBuilding building)
        {
            if (building is IFurnitureBuilding furnitureBuilding)
            {
                return _buildings.Values.Contains(furnitureBuilding);
            }
            return false;
        }

        // PORTED_RVA: 0x5ee4fd4
        public bool TryGetBuilding(string id, out IBuilding building)
        {
            bool found = _buildings.TryGetValue(id, out IFurnitureBuilding furnitureBuilding);
            building = furnitureBuilding;
            return found;
        }

        // PORTED_RVA: 0x5ee50b0
        public IEnumerator<IFurnitureBuilding> GetEnumerator()
        {
            return _buildings.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x5ee51c8
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x5ee44d8
        private static void CallAdded()
        {
            MarkChanged();
        }

        // PORTED_RVA: 0x5ee472c
        private void CallRemoved(IFurnitureBuilding building)
        {
            MarkChanged();
            Removed?.Invoke(building);
        }

        // PORTED_RVA: 0x5ee37dc
        private static void MarkChanged()
        {
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5ee51cc
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKey("items");
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (KeyValuePair<string, IFurnitureBuilding> kvp in _buildings)
            {
                if (needNext)
                {
                    writer.NextValue();
                }
                writer.WriteKey(kvp.Key);
                writer.WriteDictionaryStart();
                writer.WriteKeyValue("description_id", kvp.Value.Description.Id);
                writer.NextValue();
                writer.WriteKeyValue("building", kvp.Value);
                writer.WriteDictionaryEnd();
                needNext = true;
            }
            writer.WriteDictionaryEnd();
            writer.WriteDictionaryEnd();
        }
    }
}
