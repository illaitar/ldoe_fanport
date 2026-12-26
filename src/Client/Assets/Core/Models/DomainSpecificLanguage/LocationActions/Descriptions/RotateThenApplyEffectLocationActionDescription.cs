// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.RotateThenApplyEffectLocationActionDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class RotateThenApplyEffectLocationActionDescription : DelayLocationActionDescription
    {
        public Vector3 RotationOffset
        {
            // PORTED_RVA: 0x45e2468
            get;
        }

        public string EffectId
        {
            // PORTED_RVA: 0x45e2474
            get;
        }

        // PORTED_RVA: 0x45e247c
        public RotateThenApplyEffectLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            RotationOffset = descrNode.GetVector3("rotation_offset");
            EffectId = descrNode.GetString("effect_id");
        }
    }
}
