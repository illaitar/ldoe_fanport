// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.WorkerBuildingsLocationComponent
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models
{
    public class WorkerBuildingsLocationComponent : LocationComponentBase<SimpleLocationComponentDescription>
    {
        private readonly List<string> _workerBuildings;

        // PORTED_RVA: 0x5d3c4f4
        // PORTED_RVA: 0x5d3c5a4
        public event Action<string> BuildingAdded;

        // PORTED_RVA: 0x5d3c654
        // PORTED_RVA: 0x5d3c704
        public event Action<string> BuildingRemoved;

        // PORTED_RVA: 0x5d3c7b4
        public IEnumerable<string> Buildings => _workerBuildings;

        // PORTED_RVA: 0x5d3c7bc
        public WorkerBuildingsLocationComponent(SimpleLocationComponentDescription description, LocationModel location, IDictionary<string, object> initNode)
            : base(description, location, initNode)
        {
            _workerBuildings = initNode.GetStringList("buildings");
        }

        // PORTED_RVA: 0x5d3c860
        public void AddBuilding(string buildingId)
        {
            _workerBuildings.Add(buildingId);
            BuildingAdded?.Invoke(buildingId);
        }

        // PORTED_RVA: 0x5d3c930
        public void RemoveBuilding(string buildingId)
        {
            _workerBuildings.Remove(buildingId);
            BuildingRemoved?.Invoke(buildingId);
        }

        // PORTED_RVA: 0x5d3c9b0
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("buildings", _workerBuildings);
            writer.WriteDictionaryEnd();
        }
    }
}
