// PORTED_CLASS: Assets.Core.Models.Location.EntitySlotDescription
using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public sealed class EntitySlotDescription : global::Assets.Core.Models.Description.Description
    {
        public enum SlotType
        {
            Poi = 0,
            MicroPoi = 1,
            Crossroad = 2,
            TemporaryObject = 3,
            PoiSlot = 4,
        }

        // PORTED_RVA: 0x5d08db8
        // PORTED_RVA: 0x5d08dc0
        public string Parent { get; set; }

        // PORTED_RVA: 0x5d08dc8
        // PORTED_RVA: 0x5d08dd0
        public string Name { get; set; }

        // PORTED_RVA: 0x5d08dd8
        // PORTED_RVA: 0x5d08de0
        public IList<Vector3> Positions { get; set; }

        // PORTED_RVA: 0x5d08de8
        // PORTED_RVA: 0x5d08df0
        public SlotType Type { get; set; }

        // PORTED_RVA: 0x5d08df8
        public EntitySlotDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Parent = descrNode.GetString("parent", string.Empty);
            Name = descrNode.GetString("name", string.Empty);
            Type = descrNode.GetEnum<SlotType>("type").AssertIsTrue("Slot type is not specified '{0}'", id);
            Positions = descrNode.GetVector3List("positions");
        }

        // PORTED_RVA: 0x5d08f8c
        public EntitySlotDescription(string id)
            : base(id, null)
        {
            Positions = new List<Vector3>();
        }
    }
}
