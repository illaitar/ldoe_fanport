// PORTED_CLASS: Assets.Core.Models.Builder.Building.ImprovableContainerFurnitureBuildingDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class ImprovableContainerFurnitureBuildingDescription : ContainerFurnitureBuildingDescription
    {
        // PORTED_RVA: 0x5eee758
        public List<ImprovableFurnitureLevelDescription> Levels { get; }

        // PORTED_RVA: 0x5eee760
        public int MaxLevel { get; }

        // PORTED_RVA: 0x5eee768
        public ImprovableContainerFurnitureBuildingDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            IList<IDictionary<string, object>> levelNodes = descrNode.GetNodeList("levels");
            Levels = new List<ImprovableFurnitureLevelDescription>(levelNodes.Count);
            for (int i = 0; i < levelNodes.Count; i++)
            {
                Levels.Add(new ImprovableFurnitureLevelDescription(levelNodes[i]));
            }

            MaxLevel = Levels.Count - 1;
        }
    }
}
