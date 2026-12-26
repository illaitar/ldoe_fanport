// PORTED_CLASS: LibNoise.Unity.Operator.Exponent
using System;

namespace LibNoise.Unity.Operator
{
    public class Exponent : ModuleBase
    {
        private double m_exponent = 1.0;

        public double Value
        {
            // PORTED_RVA: 0x510b1f0
            get => m_exponent;
            // PORTED_RVA: 0x510b1f8
            set => m_exponent = value;
        }

        // PORTED_RVA: 0x510b158
        public Exponent()
            : base(1)
        {
        }

        // PORTED_RVA: 0x510b168
        public Exponent(double exponent, ModuleBase input)
            : base(1)
        {
            m_modules[0] = input;
            Value = exponent;
        }

        // PORTED_RVA: 0x510b200
        public override double GetValue(double x, double y, double z)
        {
            double v = m_modules[0].GetValue(x, y, z);
            return (Math.Pow(Math.Abs((v + 1.0) / 2.0), m_exponent) * 2.0 - 1.0);
        }
    }
}
