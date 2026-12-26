// PORTED_CLASS: LibNoise.Unity.Generator.Spheres
using System;

namespace LibNoise.Unity.Generator
{
    public class Spheres : ModuleBase
    {
        private double m_frequency = 1.0;

        public double Frequency
        {
            // PORTED_RVA: 0x510e47c
            get => m_frequency;
            // PORTED_RVA: 0x510e484
            set => m_frequency = value;
        }

        // PORTED_RVA: 0x510e3d8
        public Spheres()
            : base(0)
        {
        }

        // PORTED_RVA: 0x510e420
        public Spheres(double frequency)
            : base(0)
        {
            Frequency = frequency;
        }

        // PORTED_RVA: 0x510e48c
        public override double GetValue(double x, double y, double z)
        {
            x *= m_frequency;
            y *= m_frequency;
            z *= m_frequency;
            double dfc = Math.Sqrt(x * x + y * y + z * z);
            double dfss = dfc - Math.Floor(dfc);
            double dfls = 1.0 - dfss;
            double nd = Math.Min(dfss, dfls);
            return 1.0 - (nd * 4.0);
        }
    }
}
