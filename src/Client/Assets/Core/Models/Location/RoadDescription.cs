// PORTED_CLASS: Assets.Core.Models.Location.RoadDescription
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public sealed class RoadDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5d0b788
        // PORTED_RVA: 0x5d0b790
        public string RoadSettings { get; set; }
        // PORTED_RVA: 0x5d0b798
        // PORTED_RVA: 0x5d0b7a0
        public int Density { get; set; }
        // PORTED_RVA: 0x5d0b7a8
        // PORTED_RVA: 0x5d0b7b0
        public Vector2 PrimaryMarking { get; set; }
        // PORTED_RVA: 0x5d0b7b8
        // PORTED_RVA: 0x5d0b7c0
        public Vector2 SecondaryMarking { get; set; }
        // PORTED_RVA: 0x5d0b7c8
        // PORTED_RVA: 0x5d0b7d0
        public IList<Vector3> Points { get; set; }
        // PORTED_RVA: 0x5d0b7d8
        // PORTED_RVA: 0x5d0b7e0
        public RoadJointDescription StartJoint { get; set; }
        // PORTED_RVA: 0x5d0b7e8
        // PORTED_RVA: 0x5d0b7f0
        public RoadJointDescription EndJoint { get; set; }

        // PORTED_RVA: 0x5d0b7f8
        public RoadDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            RoadSettings = descrNode.GetString("road_settings", string.Empty);
            Density = descrNode.GetInt("density", 0);
            PrimaryMarking = descrNode.GetVector2("primary_marking");
            SecondaryMarking = descrNode.GetVector2("secondary_marking");
            Points = descrNode.GetVector3List("points");
            if (descrNode.ContainsKey("start_joint"))
            {
                StartJoint = new RoadJointDescription("start_joint", descrNode.GetNode("start_joint"));
            }
            if (descrNode.ContainsKey("end_joint"))
            {
                EndJoint = new RoadJointDescription("end_joint", descrNode.GetNode("end_joint"));
            }
        }

        // PORTED_RVA: 0x5d0bc34
        public RoadDescription(string id)
            : base(id, null)
        {
            Points = new List<Vector3>();
        }
    }
}
