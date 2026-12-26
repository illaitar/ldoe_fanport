// PORTED_CLASS: RoadGenerator.RibbonParams
using System;
using Assets.Core.Models.Location;
using UnityEngine;

namespace RoadGenerator
{
    [Serializable]
    public class RibbonParams
    {
        public RoadType RoadType;
        public float FrustrumPadding;
        public bool UseNormals;
        public float Width;
        public float Height;
        public float CenterLineDistance;
        public float SideLineDistance;
        public float SnapSecondPointDistance;
        public int LateralEdges;
        public float LeftRoadSideWidth;
        public float RightRoadSideWidth;
        public readonly float FullWidth;
        public readonly float WidthCoefficient;
        public readonly float LeftHalfWidth;
        public readonly float RightHalfWidth;
        public readonly int PointsPerProfile;
        public readonly int VerticesPerProfile;
        public readonly int CentralVertex;
        public Vector2 EmptyArea;
        public Vector2 SideLineArea;
        public Vector2 CenterLineArea;
        public Vector3 NoiseScale;
        public Vector4 OverrideScaleValue;
        public bool ForceEndColoring;
        public readonly float[] UV0Offsets;
        public readonly float[] UV1Offsets;
        public readonly bool[] EndVertexColors;

        // PORTED_RVA: 0x544339c
        public RibbonParams(Vector2 emptyArea, Vector2 sideLineArea, Vector2 centerLineArea, Vector3 noiseScale, Vector4 overrideScaleValue, float height = 1f, float width = 5f, float leftRoadSideWidth = 1f, float rightRoadSideWidth = 1f, float centerLineDistance = 0.5f, float sideLineDistance = 0.5f, float snapSecondPointDistance = 5f, int lateralEdges = 0, bool useNormals = true, float frustrumPadding = 1f, RoadType roadType = RoadType.MainRoad, bool forceEndColoring = true)
        {
            RoadType = roadType;
            FrustrumPadding = frustrumPadding;
            UseNormals = useNormals;
            Width = width;
            Height = height;
            CenterLineDistance = centerLineDistance;
            SideLineDistance = sideLineDistance;
            SnapSecondPointDistance = snapSecondPointDistance;
            LateralEdges = lateralEdges;
            LeftRoadSideWidth = leftRoadSideWidth;
            RightRoadSideWidth = rightRoadSideWidth;
            LeftHalfWidth = width + leftRoadSideWidth;
            RightHalfWidth = width + rightRoadSideWidth;
            FullWidth = LeftHalfWidth + RightHalfWidth;
            WidthCoefficient = 1f / FullWidth;
            PointsPerProfile = PointsPerProfile + lateralEdges * 2 + 9;
            VerticesPerProfile = PointsPerProfile * 2 - 3;
            CentralVertex = (PointsPerProfile * 2 - 4) >> 1;
            EmptyArea = emptyArea;
            SideLineArea = sideLineArea;
            CenterLineArea = centerLineArea;
            ForceEndColoring = forceEndColoring;
            UV0Offsets = new float[9]
            {
                0f,
                WidthCoefficient * rightRoadSideWidth,
                (rightRoadSideWidth + sideLineDistance) * WidthCoefficient,
                0.5f - WidthCoefficient * centerLineDistance,
                0.5f,
                WidthCoefficient * centerLineDistance + 0.5f,
                1f - (leftRoadSideWidth + sideLineDistance) * WidthCoefficient,
                1f - WidthCoefficient * leftRoadSideWidth,
                1f
            };
            UV1Offsets = new float[7]
            {
                emptyArea.x,
                emptyArea.y,
                sideLineArea.x,
                sideLineArea.y,
                centerLineArea.x,
                (centerLineArea.x + centerLineArea.y) * 0.5f,
                centerLineArea.y
            };
            EndVertexColors = new bool[VerticesPerProfile];
            int count = LateralEdges * 2 + 2;
            for (int i = 0; i < count; i++)
            {
                EndVertexColors[EndVertexColors.Length - 4 - i] = true;
                EndVertexColors[3 + i] = true;
            }
            NoiseScale = noiseScale;
            OverrideScaleValue = overrideScaleValue;
        }

        // PORTED_RVA: 0x544370c
        public static RibbonParams Instance(RibbonParams parameters)
        {
            return new RibbonParams(parameters.EmptyArea, parameters.SideLineArea, parameters.CenterLineArea, parameters.NoiseScale, parameters.OverrideScaleValue, parameters.Height, parameters.Width, parameters.LeftRoadSideWidth, parameters.RightRoadSideWidth, parameters.CenterLineDistance, parameters.SideLineDistance, parameters.SnapSecondPointDistance, parameters.LateralEdges, parameters.UseNormals, parameters.FrustrumPadding, parameters.RoadType, parameters.ForceEndColoring);
        }

        // PORTED_RVA: 0x5443850
        public static RibbonParams Instance(Vector2 sideLineArea, Vector2 centerLineArea, RibbonParams parameters)
        {
            return new RibbonParams(parameters.EmptyArea, sideLineArea, centerLineArea, parameters.NoiseScale, parameters.OverrideScaleValue, parameters.Height, parameters.Width, parameters.LeftRoadSideWidth, parameters.RightRoadSideWidth, parameters.CenterLineDistance, parameters.SideLineDistance, parameters.SnapSecondPointDistance, parameters.LateralEdges, parameters.UseNormals, parameters.FrustrumPadding, parameters.RoadType, parameters.ForceEndColoring);
        }

        // PORTED_RVA: 0x544398c
        public static RibbonParams Instance(RoadSettingsDescription description, Vector2 sideLineArea, Vector2 centerLineArea)
        {
            return new RibbonParams(description.EmptyArea, sideLineArea, centerLineArea, description.NoiseScale, description.OverrideScaleValue, description.Height, description.Width, description.LeftRoadSideWidth, description.RightRoadSideWidth, description.CenterLineDistance, description.SideLineDistance, description.SnapSecondPointDistance, description.LateralEdges, description.UseNormals, description.FrustrumPadding, description.RoadType, description.ForceEndColoring);
        }
    }
}
