// PORTED_CLASS: Assets.Core.Models.Builder.BuildingCollections.GradableBuildings.GradableBuildingsCollectionCollection
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.BuilderInitializers;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Grid;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.Builder.BuildingCollections.GradableBuildings
{
    public class GradableBuildingsCollectionCollection : IGradableBuildingsCollection, IModel, ISerializableObject, IEnumerable<IGradableBuilding>, IEnumerable, IBuildingsCollection
    {
        private readonly IDictionary<string, IGradableBuilding> _buildings;
        private readonly EntityContext _context;

        // PORTED_RVA: 0x5edf85c
        // PORTED_RVA: 0x5edf8f8
        public event GradeableBuildingsHandler Added;

        // PORTED_RVA: 0x5edf994
        // PORTED_RVA: 0x5edfa30
        public event GradeableBuildingsHandler Removed;

        // PORTED_RVA: 0x5edfacc
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5edfad4
        public IGradableBuilding this[string key] => _buildings[key];

        // PORTED_RVA: 0x5edfb7c
        public int Count => _buildings.Count;

        // PORTED_RVA: 0x5edfc1c
        public IEnumerable<string> Keys => _buildings.Keys;

        // PORTED_RVA: 0x5edfcc0
        public IEnumerable<IGradableBuilding> Values => _buildings.Values;

        // PORTED_RVA: 0x5edfd64
        public GradableBuildingsCollectionCollection(EntityContext context, IGradableBuildingsInitializer buildingsInitializer)
        {
            _context = context;
            _buildings = new Dictionary<string, IGradableBuilding>();
            foreach ((IGradableBuilding building, BuildingsInitializerAddRule addRule, int _) in buildingsInitializer.GetBuildings())
            {
                if (addRule == BuildingsInitializerAddRule.ExistItem)
                {
                    AttachBuilding(building);
                    _buildings.Add(building.UId, building);
                }
            }
        }

        // PORTED_RVA: 0x5ee0210
        private void AttachBuilding(IGradableBuilding building)
        {
            building.Changed += OnBuildingChanged;
        }

        // PORTED_RVA: 0x5ee0404
        private void OnBuildingChanged(IBuilding building)
        {
            MarkChanged();
        }

        // PORTED_RVA: 0x5ee04d0
        private void DetachBuilding(IGradableBuilding building)
        {
            building.Changed -= OnBuildingChanged;
        }

        // PORTED_RVA: 0x5ee05c0
        private static string GetNewUniqueIndex()
        {
            return Guid.NewGuid().ToString();
        }

        // PORTED_RVA: 0x5ee05f0
        public string AddItem(string buildingGuid, IGradableBuildingDescription description, int gradeIndex, bool isBroken = false)
        {
            Dictionary<string, object> initNode = new Dictionary<string, object>
            {
                { "grade", gradeIndex },
                { "broken", isBroken }
            };
            return AddItem(new GradableBuilding(buildingGuid, _context, description, initNode));
        }

        // PORTED_RVA: 0x5ee0814
        public string AddItem(IGradableBuilding building)
        {
            string uniqueIndex = GetNewUniqueIndex();
            building.SetUId(uniqueIndex);
            AttachBuilding(building);
            _buildings.Add(uniqueIndex, building);
            CallAdded(building);
            return uniqueIndex;
        }

        // PORTED_RVA: 0x5ee09ec
        public void RemoveItem(string index)
        {
            IGradableBuilding building = _buildings[index];
            DetachBuilding(building);
            _buildings.Remove(index);
            CallRemoved(building);
        }

        // PORTED_RVA: 0x5ee0b90
        public void Clear()
        {
            foreach (IGradableBuilding building in _buildings.Values)
            {
                DetachBuilding(building);
            }
            _buildings.Clear();
            MarkChanged();
        }

        // PORTED_RVA: 0x5ee0f2c
        public void FillGrid(IBuilderGridModel grid)
        {
            foreach (KeyValuePair<string, IGradableBuilding> kvp in _buildings)
            {
                IGradableBuilding building = kvp.Value;
                grid.SetItem(building.X, building.Y, new IndexedItem(building.Id, kvp.Key));
            }
        }

        // PORTED_RVA: 0x5ee1410
        public bool ContainsBuilding(IBuilding building)
        {
            if (building is IGradableBuilding gradableBuilding)
            {
                return _buildings.Values.Contains(gradableBuilding);
            }
            return false;
        }

        // PORTED_RVA: 0x5ee1574
        public IEnumerator<IGradableBuilding> GetEnumerator()
        {
            return _buildings.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x5ee168c
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x5ee09a4
        private void CallAdded(IGradableBuilding building)
        {
            MarkChanged();
            Added?.Invoke(this, building);
        }

        // PORTED_RVA: 0x5ee0b48
        private void CallRemoved(IGradableBuilding building)
        {
            MarkChanged();
            Removed?.Invoke(this, building);
        }

        // PORTED_RVA: 0x5ee0408
        private static void MarkChanged()
        {
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5ee1690
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKey("items");
            writer.WriteDictionaryStart();
            bool needNext = false;
            foreach (KeyValuePair<string, IGradableBuilding> kvp in _buildings)
            {
                if (needNext)
                {
                    writer.NextValue();
                }
                writer.WriteKey(kvp.Key);
                writer.WriteDictionaryStart();
                writer.WriteKeyValue("description_id", kvp.Value.GradableBuildingDescription.Id);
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
