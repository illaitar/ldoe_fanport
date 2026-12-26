// PORTED_CLASS: Client.Models.Builder.BuilderEventsDispatcher
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.Builder.Building;

namespace Client.Models.Builder
{
    public class BuilderEventsDispatcher
    {
        // PORTED_RVA: 0x4d7acf8
        // PORTED_RVA: 0x4d7ada8
        public event Action<string> BuildingBuilt;

        // PORTED_RVA: 0x4d7ae58
        // PORTED_RVA: 0x4d7af08
        public event Action<IBuilding, IBuilding> BuildingUpgraded;

        // PORTED_RVA: 0x4d7afb8
        // PORTED_RVA: 0x4d7b068
        public event Action<string> BuildingMoved;

        // PORTED_RVA: 0x4d7b118
        public void CallBuildingBuilt(string buildingId)
        {
            BuildingBuilt?.Invoke(buildingId);
        }

        // PORTED_RVA: 0x4d7b134
        public void CallBuildingMoved(string furnitureId)
        {
            BuildingMoved?.Invoke(furnitureId);
        }

        // PORTED_RVA: 0x4d7b150
        public void CallBuildingUpgraded(IBuilding oldBuilding, IBuilding newBuilding)
        {
            BuildingUpgraded?.Invoke(oldBuilding, newBuilding);
        }

        // PORTED_RVA: 0x4d7b16c
        public BuilderEventsDispatcher()
        {
        }
    }
}
