// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.ThrowItemLocationActionDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class ThrowItemLocationActionDescription : LocationActionDescriptionBase
    {
        public string Slot
        {
            // PORTED_RVA: 0x45e613c
            get;
        }

        public Vector3 ThrowPointCheck
        {
            // PORTED_RVA: 0x45e6144
            get;
        }

        public float CheckDistance
        {
            // PORTED_RVA: 0x45e6150
            get;
        }

        // PORTED_RVA: 0x45e6158
        public ThrowItemLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Slot = descrNode.GetString("slot");
            ThrowPointCheck = descrNode.GetVector3("throw_point_check");
            CheckDistance = descrNode.GetFloat("check_distance", 2f);
        }
    }
}
