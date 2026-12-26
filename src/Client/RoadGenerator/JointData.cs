// PORTED_CLASS: RoadGenerator.JointData
using System;
using UnityEngine;

namespace RoadGenerator
{
    [Serializable]
    public class JointData
    {
        public Transform Transform;
        public RoadJointTransform Joint;
        public RoadType RoadType;
        public bool IsBusy;
        public float Length;

        // PORTED_RVA: 0x543e44c
        public JointData()
        {
        }
    }
}
