// PORTED_CLASS: Assets.Core.Extensions.MathHelper
namespace Assets.Core.Extensions
{
    public static class MathHelper
    {
        // PORTED_RVA: 0x5b5f868
        public static float ToRadians(this float val)
        {
            return val * 0.017453292f;
        }

        // PORTED_RVA: 0x5b5f880
        public static double Clamp(this double d, double minValue, double maxValue)
        {
            if (d < minValue)
            {
                return minValue;
            }
            if (d > maxValue)
            {
                return maxValue;
            }
            return d;
        }

        // PORTED_RVA: 0x5b5f8a0
        public static bool Approximately(double a, double b)
        {
            return global::System.Math.Abs(b - a) < global::System.Math.Max(1E-06f * global::System.Math.Max(global::System.Math.Abs(a), global::System.Math.Abs(b)), global::UnityEngine.Mathf.Epsilon * 8f);
        }
    }
}
