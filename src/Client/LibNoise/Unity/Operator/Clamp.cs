// PORTED_CLASS: LibNoise.Unity.Operator.Clamp
namespace LibNoise.Unity.Operator
{
    public class Clamp : ModuleBase
    {
        private double m_min = -1.0;
        private double m_max = 1.0;

        public double Maximum
        {
            // PORTED_RVA: 0x510a5d8
            get => m_max;
            // PORTED_RVA: 0x510a5e0
            set => m_max = value;
        }

        public double Minimum
        {
            // PORTED_RVA: 0x510a5e8
            get => m_min;
            // PORTED_RVA: 0x510a5f0
            set => m_min = value;
        }

        // PORTED_RVA: 0x510a538
        public Clamp()
            : base(1)
        {
        }

        // PORTED_RVA: 0x510a54c
        public Clamp(double min, double max, ModuleBase input)
            : base(1)
        {
            Minimum = min;
            Maximum = max;
            m_modules[0] = input;
        }

        // PORTED_RVA: 0x510a5f8
        public override double GetValue(double x, double y, double z)
        {
            if (m_min > m_max)
            {
                double t = m_min;
                m_min = m_max;
                m_max = t;
            }
            double v = m_modules[0].GetValue(x, y, z);
            if (v < m_min)
            {
                return m_min;
            }
            if (v > m_max)
            {
                return m_max;
            }
            return v;
        }
    }
}
