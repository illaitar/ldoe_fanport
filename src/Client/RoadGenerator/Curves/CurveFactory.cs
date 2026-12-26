// PORTED_CLASS: RoadGenerator.Curves.CurveFactory
using System;
using System.Collections.Generic;
using RoadGenerator.Curves.CurveModels;
using UnityEngine;

namespace RoadGenerator.Curves
{
    public static class CurveFactory
    {
        // PORTED_RVA: 0x544b778
        public static Curve CreateCurve(List<Vector3> controlPoints, CurveType type, int density, CurveParams parameters = null)
        {
            if (parameters == null)
            {
                parameters = new CurveParams();
            }
            return type switch
            {
                CurveType.Linear => new LinearCurve(controlPoints, density),
                CurveType.CatmullRom => new CatmullRomCurve(controlPoints, density),
                CurveType.KochanekBartels => new KochanekBartelsCurve(controlPoints, density, parameters.Tension, parameters.Continuity, parameters.Bias),
                CurveType.Bezier => new BezierCurve(controlPoints, density),
                _ => throw new ArgumentException($"Unsupported curve type: {type}"),
            };
        }
    }
}
