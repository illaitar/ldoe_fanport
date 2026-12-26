// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.ItemPerkBonusesDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class ItemPerkBonusesDescription : Description.Description
    {
        public Dictionary<string, List<ItemPerkBonusDescription>> DragBoxes { get; } = new Dictionary<string, List<ItemPerkBonusDescription>>();
        public Dictionary<string, List<ItemPerkBonusDescription>> Avatars { get; } = new Dictionary<string, List<ItemPerkBonusDescription>>();
        public Dictionary<string, List<ItemPerkBonusDescription>> Chests { get; } = new Dictionary<string, List<ItemPerkBonusDescription>>();

        // PORTED_RVA: 0x5e83eb0
        public ItemPerkBonusesDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            foreach (string stackId in descrNode.Keys)
            {
                IDictionary<string, object> stackNode = descrNode.GetNode(stackId);
                AddSources(DragBoxes, stackId, stackNode.TryGetNode("drag_boxes"));
                AddSources(Avatars, stackId, stackNode.TryGetNode("avatars"));
                AddSources(Chests, stackId, stackNode.TryGetNode("chests"));
            }
        }

        // PORTED_RVA: 0x5e84354
        private static void AddSources(Dictionary<string, List<ItemPerkBonusDescription>> target, string stackId, IDictionary<string, object> sourcesNode)
        {
            foreach (string sourceId in sourcesNode.Keys)
            {
                if (!target.TryGetValue(sourceId, out List<ItemPerkBonusDescription> list))
                {
                    list = new List<ItemPerkBonusDescription>();
                    target.Add(sourceId, list);
                }
                list.Add(new ItemPerkBonusDescription(sourceId, stackId, sourcesNode.GetNode(sourceId)));
            }
        }
    }
}
