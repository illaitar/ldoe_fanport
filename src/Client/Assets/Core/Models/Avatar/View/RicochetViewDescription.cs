// PORTED_CLASS: Assets.Core.Models.Avatar.View.RicochetViewDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Avatar.View
{
    public class RicochetViewDescription
    {
        // PORTED_RVA: 0x5f41814
        public string PrefabAddressable { get; }

        // PORTED_RVA: 0x5f4181c
        public Vector3 Offset { get; }

        // PORTED_RVA: 0x5f41828
        public float ObjectRadius { get; }

        // PORTED_RVA: 0x5f41830
        public RicochetViewDescription(IDictionary<string, object> descrNode)
        {
            PrefabAddressable = descrNode.GetString("prefab_addressable", "prefab_ricochet_standard");
            Offset = descrNode.GetVector3("offset", default);
            ObjectRadius = descrNode.GetFloat("radius", -1f);
        }

        // PORTED_RVA: 0x5f4192c
        private void DebugAddressables()
        {
        }
    }
}
