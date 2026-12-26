// PORTED_CLASS: RoadGenerator.RoadJoint
using UnityEngine;

namespace RoadGenerator
{
    public struct RoadJoint
    {
        public Vector3 Center;
        public Vector3 LeftJoint;
        public Vector3 RightJoint;

        // PORTED_RVA: 0x5444dd0
        public RoadJoint(Vector3 center, Vector3 left, Vector3 right)
        {
            Center = center;
            LeftJoint = left;
            RightJoint = right;
        }

        // PORTED_RVA: 0x5444d64
        public RoadJoint(Transform center, Transform left, Transform right)
        {
            Center = center.position;
            LeftJoint = left.position;
            RightJoint = right.position;
        }
    }
}
