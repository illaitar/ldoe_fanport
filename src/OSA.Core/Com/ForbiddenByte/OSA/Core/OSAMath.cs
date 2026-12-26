// PORTED_CLASS: Com.ForbiddenByte.OSA.Core.OSAMath
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Com.ForbiddenByte.OSA.Core.Data.Animations;

namespace Com.ForbiddenByte.OSA.Core
{
    public class OSAMath
    {
        // PORTED_RVA: 0x90304f8
        public static double Lerp_SinSlowOut(double t01)
        {
            return Math.Sin(t01 * Math.PI * 0.5d);
        }

        // PORTED_RVA: 0x9030564
        public static double Lerp_SqrtFastInSlowOut(double t01)
        {
            return Math.Sqrt(t01);
        }

        // PORTED_RVA: 0x90305c0
        public static double Lerp_ExpSlowInOut(double t01)
        {
            return t01 * t01 * (3d - (t01 + t01));
        }

        // PORTED_RVA: 0x90305d8
        public static double Lerp_Linear(double t01)
        {
            return t01;
        }

        // PORTED_RVA: 0x90281e8
        public static Func<double, double> GetLerpFunction(AnimationFunctionType animationFunctionType)
        {
            switch (animationFunctionType)
            {
                case AnimationFunctionType.SLOW_OUT:
                    return Lerp_SinSlowOut;
                case AnimationFunctionType.FAST_IN_SLOW_OUT:
                    return Lerp_SqrtFastInSlowOut;
                case AnimationFunctionType.SLOW_IN_OUT:
                    return Lerp_ExpSlowInOut;
                case AnimationFunctionType.LINEAR:
                    return Lerp_Linear;
                default:
                    throw new OSAException("AnimationFunctionType not handled: " + animationFunctionType);
            }
        }

        // PORTED_RVA: 0x90305dc
        public OSAMath()
        {
        }
    }
}
