// PORTED_CLASS: Assets.Core.Models.Location.PoiGroupEntryDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public sealed class PoiGroupEntryDescription : global::Assets.Core.Models.Description.Description, ISlotSamplingEntry
    {
        // PORTED_RVA: 0x5d0b154
        // PORTED_RVA: 0x5d0b15c
        public float Weight { get; set; }
        // PORTED_RVA: 0x5d0b164
        // PORTED_RVA: 0x5d0b16c
        public string AvailableRequirementId { get; set; }
        // PORTED_RVA: 0x5d0b174
        // PORTED_RVA: 0x5d0b17c
        public Vector2 Position { get; set; }
        // PORTED_RVA: 0x5d0b184
        // PORTED_RVA: 0x5d0b18c
        public float Rotation { get; set; }
        // PORTED_RVA: 0x5d0b194
        // PORTED_RVA: 0x5d0b19c
        public int SamplingMin { get; set; } = 0;
        // PORTED_RVA: 0x5d0b1a4
        // PORTED_RVA: 0x5d0b1ac
        public int SamplingMax { get; set; } = 1;
        // PORTED_RVA: 0x5d0b1b4
        // PORTED_RVA: 0x5d0b1bc
        public IList<PoiEntryOverridenSlotOffset> OverridenOffsets { get; set; }
        // PORTED_RVA: 0x5d0b1c4
        // PORTED_RVA: 0x5d0b1cc
        public int RelatedSlotIndex { get; set; } = -1;
        // PORTED_RVA: 0x5d0b1d4
        // PORTED_RVA: 0x5d0b1dc
        public string RelatedSlotRequirementId { get; set; }
        // PORTED_RVA: 0x5d0b1e4
        // PORTED_RVA: 0x5d0b1ec
        public int FallbackSamplingMin { get; set; } = 0;

        // PORTED_RVA: 0x5d0aef8
        public PoiGroupEntryDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Weight = descrNode.GetFloat("weight", 1f);
            AvailableRequirementId = descrNode.GetString("available_requirement_id", string.Empty);
            Position = descrNode.GetVector2("position");
            Rotation = descrNode.GetFloat("rotation", 0f);
            SamplingMin = descrNode.GetInt("sampling_min", 0);
            SamplingMax = descrNode.GetInt("sampling_max", 1);
            OverridenOffsets = CreateOverrides(descrNode.GetNodeList("overriden_offsets"));
            RelatedSlotIndex = descrNode.GetInt("related_slot_index", -1);
            RelatedSlotRequirementId = descrNode.GetString("related_slot_requirement_id", string.Empty);
            FallbackSamplingMin = descrNode.GetInt("fallback_sampling_min", 0);
        }

        // PORTED_RVA: 0x5d0b6a0
        public PoiGroupEntryDescription(string id)
            : base(id, null)
        {
            OverridenOffsets = new List<PoiEntryOverridenSlotOffset>();
        }

        // PORTED_RVA: 0x5d0b1f4
        private static List<PoiEntryOverridenSlotOffset> CreateOverrides(IList<IDictionary<string, object>> nodeList)
        {
            List<PoiEntryOverridenSlotOffset> list = new List<PoiEntryOverridenSlotOffset>(nodeList.Count);
            foreach (IDictionary<string, object> node in nodeList)
            {
                list.Add(new PoiEntryOverridenSlotOffset
                {
                    SlotIndex = node.GetInt("slot_index", 0),
                    Position = node.GetVector2("position"),
                    Rotation = node.GetFloat("rotation", 0f),
                });
            }
            return list;
        }
    }
}
