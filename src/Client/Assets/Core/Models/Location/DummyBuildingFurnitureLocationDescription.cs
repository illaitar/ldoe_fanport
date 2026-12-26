// PORTED_CLASS: Assets.Core.Models.Location.DummyBuildingFurnitureLocationDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Location
{
    public class DummyBuildingFurnitureLocationDescription : BuildingFurnitureLocationDescription
    {
        // PORTED_RVA: 0x5cf0830
        public IReadOnlyList<string> InventoryStackIds { get; }

        // PORTED_RVA: 0x5cf0838
        public int Pose { get; }

        // PORTED_RVA: 0x5cf0840
        public int Gender { get; }

        // PORTED_RVA: 0x5cf0848
        public IDictionary<string, string> Skins { get; }

        // PORTED_RVA: 0x5cf0850
        public DummyBuildingFurnitureLocationDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            InventoryStackIds = BuildInventoryStackIds(descrNode);
            Pose = descrNode.GetInt("pose", 0);
            Gender = descrNode.GetInt("gender", 0);
            Skins = descrNode.GetDictionaryStringString("skins");
        }

        // PORTED_RVA: 0x5cf093c
        private static IReadOnlyList<string> BuildInventoryStackIds(IDictionary<string, object> descrNode)
        {
            List<string> result = new List<string>();
            IDictionary<string, object> cells = descrNode.GetNode("inventories").GetNode("0").GetNode("inventory").GetNode("cells");
            foreach (KeyValuePair<string, object> kvp in cells)
            {
                IDictionary<string, object> cellNode = (IDictionary<string, object>)kvp.Value;
                string stackId = cellNode.GetString("stack_id", string.Empty);
                if (!string.IsNullOrEmpty(stackId))
                {
                    result.Add(stackId);
                }
            }
            return result;
        }
    }
}
