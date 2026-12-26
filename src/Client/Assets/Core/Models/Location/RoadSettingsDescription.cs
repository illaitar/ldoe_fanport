// PORTED_CLASS: Assets.Core.Models.Location.RoadSettingsDescription
using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using RoadGenerator;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public sealed class RoadSettingsDescription : global::Assets.Core.Models.Description.Description
    {
        // PORTED_RVA: 0x5d0bdb0
        // PORTED_RVA: 0x5d0bdb8
        public RoadType RoadType { get; set; }
        // PORTED_RVA: 0x5d0bdc0
        // PORTED_RVA: 0x5d0bdc8
        public string Material { get; set; }
        // PORTED_RVA: 0x5d0bdd0
        // PORTED_RVA: 0x5d0bdd8
        public float FrustrumPadding { get; set; }
        // PORTED_RVA: 0x5d0bde0
        // PORTED_RVA: 0x5d0bde8
        public bool UseNormals { get; set; }
        // PORTED_RVA: 0x5d0bdf0
        // PORTED_RVA: 0x5d0bdf8
        public float Width { get; set; }
        // PORTED_RVA: 0x5d0be00
        // PORTED_RVA: 0x5d0be08
        public float Height { get; set; }
        // PORTED_RVA: 0x5d0be10
        // PORTED_RVA: 0x5d0be18
        public float CenterLineDistance { get; set; }
        // PORTED_RVA: 0x5d0be20
        // PORTED_RVA: 0x5d0be28
        public float SideLineDistance { get; set; }
        // PORTED_RVA: 0x5d0be30
        // PORTED_RVA: 0x5d0be38
        public float SnapSecondPointDistance { get; set; }
        // PORTED_RVA: 0x5d0be40
        // PORTED_RVA: 0x5d0be48
        public int LateralEdges { get; set; }
        // PORTED_RVA: 0x5d0be50
        // PORTED_RVA: 0x5d0be58
        public float LeftRoadSideWidth { get; set; }
        // PORTED_RVA: 0x5d0be60
        // PORTED_RVA: 0x5d0be68
        public float RightRoadSideWidth { get; set; }
        // PORTED_RVA: 0x5d0be70
        // PORTED_RVA: 0x5d0be7c
        public Vector3 NoiseScale { get; set; }
        // PORTED_RVA: 0x5d0be88
        // PORTED_RVA: 0x5d0be94
        public Vector4 OverrideScaleValue { get; set; }
        // PORTED_RVA: 0x5d0bea0
        // PORTED_RVA: 0x5d0bea8
        public bool ForceEndColoring { get; set; }
        // PORTED_RVA: 0x5d0beb0
        // PORTED_RVA: 0x5d0beb8
        public Vector2 EmptyArea { get; set; }
        // PORTED_RVA: 0x5d0bec0
        // PORTED_RVA: 0x5d0bec8
        public IList<Vector2> SideLineArea { get; set; }
        // PORTED_RVA: 0x5d0bed0
        // PORTED_RVA: 0x5d0bed8
        public IList<Vector2> CenterLineArea { get; set; }

        // PORTED_RVA: 0x5d0a1fc
        public RoadSettingsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            RoadType = descrNode.GetEnum<RoadType>("road_type").AssertIsTrue("Road type is not specified '{0}'", id);
            Material = descrNode.GetString("material", string.Empty);
            FrustrumPadding = descrNode.GetFloat("frustrum_padding", 0f);
            UseNormals = descrNode.GetBool("use_normals", false);
            Width = descrNode.GetFloat("width", 0f);
            Height = descrNode.GetFloat("height", 0f);
            NoiseScale = descrNode.GetVector3("noise_scale", Vector3.zero);
            OverrideScaleValue = descrNode.GetVector4("override_scale_value", -Vector4.one);
            CenterLineDistance = descrNode.GetFloat("center_line_distance", 0f);
            SideLineDistance = descrNode.GetFloat("side_line_distance", 0f);
            SnapSecondPointDistance = descrNode.GetFloat("snap_second_point_distance", 0f);
            LateralEdges = descrNode.GetInt("lateral_edges", 0);
            LeftRoadSideWidth = descrNode.GetFloat("left_road_side_width", 0f);
            RightRoadSideWidth = descrNode.GetFloat("right_road_side_width", 0f);
            EmptyArea = descrNode.GetVector2("empty_area");
            SideLineArea = descrNode.GetVector2List("side_line_area");
            CenterLineArea = descrNode.GetVector2List("center_line_area");
            ForceEndColoring = descrNode.GetBool("force_end_coloring", true);
        }

        // PORTED_RVA: 0x5d0bee0
        public RoadSettingsDescription()
            : base(string.Empty, null)
        {
        }
    }
}
