// PORTED_CLASS: LibNoise.Unity.Operator.Select
namespace LibNoise.Unity.Operator
{
    public class Select : ModuleBase
    {
        private double m_fallOff;
        private double m_raw;
        private double m_min = -1.0;
        private double m_max = 1.0;

        public ModuleBase Controller
        {
            // PORTED_RVA: 0x510c010
            get => m_modules[2];
            // PORTED_RVA: 0x510c03c
            set => m_modules[2] = value;
        }

        public double FallOff
        {
            // PORTED_RVA: 0x510c0a0
            get => m_fallOff;
            // PORTED_RVA: 0x510bff0
            set
            {
                double bs = m_max - m_min;
                m_raw = value;
                m_fallOff = (value > bs / 2.0) ? (bs / 2.0) : value;
            }
        }

        public double Maximum
        {
            // PORTED_RVA: 0x510c0a8
            get => m_max;
            // PORTED_RVA: 0x510c0b0
            set
            {
                m_max = value;
                FallOff = m_raw;
            }
        }

        public double Minimum
        {
            // PORTED_RVA: 0x510c0d8
            get => m_min;
            // PORTED_RVA: 0x510c0e0
            set
            {
                m_min = value;
                FallOff = m_raw;
            }
        }

        // PORTED_RVA: 0x510bee0
        public Select()
            : base(2)
        {
        }

        // PORTED_RVA: 0x510bef4
        public Select(double min, double max, double fallOff, ModuleBase input, ModuleBase controller)
            : base(2)
        {
            m_modules[0] = input;
            m_modules[1] = controller;
            m_min = min;
            m_max = max;
            FallOff = fallOff;
        }

        // PORTED_RVA: 0x510c108
        public void SetBounds(double min, double max)
        {
            m_min = min;
            m_max = max;
            FallOff = m_fallOff;
        }

        // PORTED_RVA: 0x510c12c
        public override double GetValue(double x, double y, double z)
        {
            double cv = m_modules[2].GetValue(x, y, z);
            if (m_fallOff > 0.0)
            {
                double a;
                if (cv < (m_min - m_fallOff))
                {
                    return m_modules[0].GetValue(x, y, z);
                }
                if (cv < (m_min + m_fallOff))
                {
                    double lc = m_min - m_fallOff;
                    double uc = m_min + m_fallOff;
                    a = Utils.MapCubicSCurve((cv - lc) / (uc - lc));
                    return Utils.InterpolateLinear(m_modules[0].GetValue(x, y, z), m_modules[1].GetValue(x, y, z), a);
                }
                if (cv < (m_max - m_fallOff))
                {
                    return m_modules[1].GetValue(x, y, z);
                }
                if (cv < (m_max + m_fallOff))
                {
                    double lc = m_max - m_fallOff;
                    double uc = m_max + m_fallOff;
                    a = Utils.MapCubicSCurve((cv - lc) / (uc - lc));
                    return Utils.InterpolateLinear(m_modules[1].GetValue(x, y, z), m_modules[0].GetValue(x, y, z), a);
                }
                return m_modules[0].GetValue(x, y, z);
            }
            if (cv < m_min || cv > m_max)
            {
                return m_modules[0].GetValue(x, y, z);
            }
            return m_modules[1].GetValue(x, y, z);
        }
    }
}
