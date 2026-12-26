// PORTED_CLASS: RoadGenerator.SplineBoundarySystem.BoundaryCurve
using System.Collections.Generic;
using RoadGenerator.Curves.CurveModels;
using UnityEngine;

namespace RoadGenerator.SplineBoundarySystem
{
    public class BoundaryCurve : Curve
    {
        // PORTED_RVA: 0x5444df4
        public BoundaryCurve(List<Vector3> points, bool isLeftSide = true) : base(points, 1)
        {
            IsLeft = isLeftSide;
            GenerateCurve(points);
        }

        // PORTED_RVA: 0x5444fe4
        protected sealed override void GenerateCurve(List<Vector3> controlPoints)
        {
            _curvePoints = controlPoints;
            _distances.Add(0f);
            for (int i = 0; i < _curvePoints.Count - 1; i++)
            {
                _distances.Add(Vector3.Distance(_curvePoints[i], _curvePoints[i + 1]));
            }
        }
    }
}
