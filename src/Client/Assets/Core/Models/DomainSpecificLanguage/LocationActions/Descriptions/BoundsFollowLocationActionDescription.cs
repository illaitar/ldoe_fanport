// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.BoundsFollowLocationActionDescription
using Extensions;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class BoundsFollowLocationActionDescription : FollowLocationActionDescription
    {
        public Vector3 Size
        {
            // PORTED_RVA: 0x45d7180
            get;
            // PORTED_RVA: 0x45d718c
            private set;
        }

        // PORTED_RVA: 0x45d7198
        public BoundsFollowLocationActionDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Size = descrNode.GetVector3("size");
        }
    }
}
