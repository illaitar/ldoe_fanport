// PORTED_CLASS: Assets.Core.Manager.RaidStartAnalyticsDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Manager
{
    public sealed class RaidStartAnalyticsDescription : Description
    {
        // PORTED_RVA: 0x5784964
        public bool SendToDevToDev { get; }

        // PORTED_RVA: 0x578496c
        public bool SendToFluent { get; }

        // PORTED_RVA: 0x5784974
        public string Category { get; }

        // PORTED_RVA: 0x578497c
        public HashSet<string> Locations { get; }

        // PORTED_RVA: 0x5784984
        public List<string> ObjectFields { get; }

        // PORTED_RVA: 0x578498c
        public Dictionary<string, string> FurnitureFieldsById { get; }

        // PORTED_RVA: 0x5784994
        public Dictionary<string, string> DragBoxFieldsById { get; }

        // PORTED_RVA: 0x578499c
        public Dictionary<string, string> WallFurnitureFieldsById { get; }

        // PORTED_RVA: 0x57849a4
        public RaidStartAnalyticsDescription(IDictionary<string, object> descrNode)
            : base("halloween_26_raid_start", descrNode)
        {
            SendToDevToDev = descrNode.GetBool("send_to_dev_to_dev", true);
            SendToFluent = descrNode.GetBool("send_to_fluent", true);
            Category = descrNode.GetString("category", "halloween_26_raid_start");
            Locations = descrNode.GetHashSetString("locations");
            ObjectFields = descrNode.GetStringList("object_fields");
            FurnitureFieldsById = BuildIdToFieldMap(descrNode.GetDictionaryStringList("furnitures"));
            DragBoxFieldsById = BuildIdToFieldMap(descrNode.GetDictionaryStringList("drag_boxes"));
            WallFurnitureFieldsById = BuildIdToFieldMap(descrNode.GetDictionaryStringList("wall_furnitures"));
        }

        // PORTED_RVA: 0x5784bc0
        private static Dictionary<string, string> BuildIdToFieldMap(Dictionary<string, IList<string>> idsByField)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            foreach (KeyValuePair<string, IList<string>> pair in idsByField)
            {
                foreach (string id in pair.Value)
                {
                    result[id] = pair.Key;
                }
            }

            return result;
        }
    }
}
