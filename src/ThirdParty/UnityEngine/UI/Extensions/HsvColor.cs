// PORTED_CLASS: UnityEngine.UI.Extensions.HsvColor

namespace UnityEngine.UI.Extensions
{
    public struct HsvColor
    {
        public double H;

        public double S;

        public double V;

        // PORTED_RVA: 0x9564370
        public HsvColor(double h, double s, double v)
        {
            H = h;
            S = s;
            V = v;
        }

        // PORTED_RVA: 0x956437c
        public override string ToString()
        {
            return "{" + H + "," + S + "," + V + "}";
        }
    }
}
