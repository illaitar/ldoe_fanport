// PORTED_CLASS: Assets.Core.Models.Location.ZoneSettingsDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public sealed class ZoneSettingsDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5d0bf30
        // PORTED_RVA: 0x5d0bf3c
        public Color DisplayColor { get; set; }
        // PORTED_RVA: 0x5d0bf48
        // PORTED_RVA: 0x5d0bf50
        public string ZoneType { get; set; }

        // PORTED_RVA: 0x5d0a6c8
        public ZoneSettingsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DisplayColor = descrNode.GetColor("display_color");
            ZoneType = descrNode.GetString("zone_type", string.Empty);
        }

        // PORTED_RVA: 0x5d0bf58
        public ZoneSettingsDescription()
            : base(string.Empty, null)
        {
        }
    }
}
