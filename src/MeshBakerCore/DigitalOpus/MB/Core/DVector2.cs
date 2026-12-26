// PORTED_CLASS: DigitalOpus.MB.Core.DVector2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace DigitalOpus.MB.Core
{
    public struct DVector2
    {
        private static double epsilon = 0.00001;
        public double x;
        public double y;

        // PORTED_RVA: 0x8d18d14
        public static DVector2 Subtract(DVector2 a, DVector2 b)
        {
            return new DVector2(a.x - b.x, a.y - b.y);
        }

        // PORTED_RVA: 0x8d18d20
        public DVector2(double xx, double yy)
        {
            x = xx;
            y = yy;
        }

        // PORTED_RVA: 0x8d18d28
        public override string ToString()
        {
            return string.Format("({0},{1})", x, y);
        }
    }
}
