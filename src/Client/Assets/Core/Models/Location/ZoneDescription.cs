// PORTED_CLASS: Assets.Core.Models.Location.ZoneDescription
using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public abstract class ZoneDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5d0ca98
        // PORTED_RVA: 0x5d0caa0
        public LsdZoneType ZoneType { get; set; }
        // PORTED_RVA: 0x5d0caa8
        // PORTED_RVA: 0x5d0cab0
        public bool IsGeneral { get; set; }
        // PORTED_RVA: 0x5d0cab8
        // PORTED_RVA: 0x5d0cac0
        public IList<Vector3> Points { get; set; }

        // PORTED_RVA: 0x5d0c060
        protected ZoneDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ZoneType = descrNode.GetEnum<LsdZoneType>("zone_type").AssertIsTrue("Zone type is not specified '{0}'", id);
            IsGeneral = descrNode.GetBool("is_general", false);
            Points = descrNode.GetVector3List("points");
        }

        // PORTED_RVA: 0x5d0c1a4
        protected ZoneDescription(string id)
            : base(id, null)
        {
            Points = new List<Vector3>();
        }
    }
}
