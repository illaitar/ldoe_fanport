// PORTED_CLASS: Assets.Core.Models.Location.RoadJointDescription
using System.Collections.Generic;
using Extensions;
using RoadGenerator;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public class RoadJointDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5d0bcc8
        // PORTED_RVA: 0x5d0bcd4
        public Vector3 Center { get; set; }
        // PORTED_RVA: 0x5d0bce0
        // PORTED_RVA: 0x5d0bcec
        public Vector3 Left { get; set; }
        // PORTED_RVA: 0x5d0bcf8
        // PORTED_RVA: 0x5d0bd04
        public Vector3 Right { get; set; }

        // PORTED_RVA: 0x5d0bb34
        public RoadJointDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Center = descrNode.GetVector3("center", Vector3.zero);
            Left = descrNode.GetVector3("left", Vector3.zero);
            Right = descrNode.GetVector3("right", Vector3.zero);
        }

        // PORTED_RVA: 0x5d0bd10
        public RoadJointDescription(string id, RoadJoint joint)
            : base(id, null)
        {
            Center = joint.Center;
            Left = joint.LeftJoint;
            Right = joint.RightJoint;
        }

        // PORTED_RVA: 0x5d0bd68
        public RoadJoint Get()
        {
            return new RoadJoint(Center, Left, Right);
        }
    }
}
