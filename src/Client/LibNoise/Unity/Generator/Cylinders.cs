// PORTED_CLASS: LibNoise.Unity.Generator.Cylinders
using System;

namespace LibNoise.Unity.Generator
{
    public class Cylinders : ModuleBase
    {
        private double m_frequency = 1.0;

        public double Frequency
        {
            // PORTED_RVA: 0x510d9c8
            get => m_frequency;
            // PORTED_RVA: 0x510d9d0
            set => m_frequency = value;
        }

        // PORTED_RVA: 0x510d924
        public Cylinders()
            : base(0)
        {
        }

        // PORTED_RVA: 0x510d96c
        public Cylinders(double frequency)
            : base(0)
        {
            Frequency = frequency;
        }

        // PORTED_RVA: 0x510d9d8
        public override double GetValue(double x, double y, double z)
        {
            x *= m_frequency;
            z *= m_frequency;
            double dfc = Math.Sqrt(x * x + z * z);
            double dfss = dfc - Math.Floor(dfc);
            double dfls = 1.0 - dfss;
            double nd = Math.Min(dfss, dfls);
            return 1.0 - (nd * 4.0);
        }
    }
}
