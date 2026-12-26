// PORTED_CLASS: Assets.Core.Models.Location.BuildingsDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class BuildingsDescription
    {
        // PORTED_RVA: 0x5ced4f0
        public IEnumerable<IBuildingGradeLocationDescription> Foundaments { get; }

        // PORTED_RVA: 0x5ced4f8
        public IEnumerable<IBuildingGradeLocationDescription> Walls { get; }

        // PORTED_RVA: 0x5ced500
        public IEnumerable<IBuildingFurnitureLocationDescription> Furnitures { get; }

        // PORTED_RVA: 0x5ced508
        public IEnumerable<IBuildingFurnitureLocationDescription> WallDecors { get; }

        // PORTED_RVA: 0x5ced510
        public IReadOnlyList<FurniturePoolDescription> FurniturePools { get; }

        // PORTED_RVA: 0x5ced518
        public IReadOnlyList<FurnitureSlotDescription> FurnitureSlots { get; }

        // PORTED_RVA: 0x5ced520
        public BuildingsDescription(IDictionary<string, object> descrNode)
        {
            Foundaments = GetBuildingList<IBuildingGradeLocationDescription>(descrNode.GetNodeList("foundaments"));
            Walls = GetBuildingList<IBuildingGradeLocationDescription>(descrNode.GetNodeList("walls"));
            Furnitures = GetTypedBuildingList<IBuildingFurnitureLocationDescription>(descrNode.GetNodeList("furnitures"));
            WallDecors = GetTypedBuildingList<IBuildingFurnitureLocationDescription>(descrNode.GetNodeList("wall_decors"));
            FurniturePools = GetFurniturePools(descrNode.GetNodeList("furniture_pools"));
            FurnitureSlots = GetFurnitureSlots(descrNode.GetNodeList("furniture_slots"));
        }

        // PORTED_RVA: 0x5ced720
        private static List<FurniturePoolDescription> GetFurniturePools(IList<IDictionary<string, object>> rawData)
        {
            List<FurniturePoolDescription> result = new List<FurniturePoolDescription>(rawData.Count);
            foreach (IDictionary<string, object> node in rawData)
            {
                string id = node.GetString("id", string.Empty);
                result.Add(new FurniturePoolDescription(id, node));
            }
            return result;
        }

        // PORTED_RVA: 0x5cedb70
        private static List<FurnitureSlotDescription> GetFurnitureSlots(IList<IDictionary<string, object>> rawData)
        {
            List<FurnitureSlotDescription> result = new List<FurnitureSlotDescription>(rawData.Count);
            foreach (IDictionary<string, object> node in rawData)
            {
                result.Add(new FurnitureSlotDescription(node));
            }
            return result;
        }

        // PORTED_RVA: 0x65c2498
        private List<TInterface> GetBuildingList<TInterface>(IList<IDictionary<string, object>> rawData)
        {
            List<TInterface> result = new List<TInterface>();
            foreach (IDictionary<string, object> node in rawData)
            {
                result.Add(FactoryManager.Factory.SimpleBuild<TInterface>(new object[] { node }));
            }
            return result;
        }

        // PORTED_RVA: 0x65c2d84
        private List<T> GetTypedBuildingList<T>(IList<IDictionary<string, object>> rawData)
        {
            List<T> result = new List<T>();
            foreach (IDictionary<string, object> node in rawData)
            {
                string type = node.GetString("type", string.Empty);
                result.Add(FactoryManager.Factory.Build<T>(type, new object[] { node }));
            }
            return result;
        }
    }
}
