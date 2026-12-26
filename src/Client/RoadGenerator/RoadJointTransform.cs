// PORTED_CLASS: RoadGenerator.RoadJointTransform
using System;
using UnityEngine;

namespace RoadGenerator
{
    [Serializable]
    public struct RoadJointTransform
    {
        public Transform Center;
        public Transform LeftJoint;
        public Transform RightJoint;

        // PORTED_RVA: 0x54443c4
        public RoadJointTransform(Transform center, Transform left, Transform right)
        {
            Center = center;
            LeftJoint = left;
            RightJoint = right;
        }

        // PORTED_RVA: 0x5444d48
        public RoadJoint GetPositions()
        {
            return new RoadJoint(Center, LeftJoint, RightJoint);
        }
    }
}
