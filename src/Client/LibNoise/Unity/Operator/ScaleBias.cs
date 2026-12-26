// PORTED_CLASS: LibNoise.Unity.Operator.ScaleBias
namespace LibNoise.Unity.Operator
{
    public class ScaleBias : ModuleBase
    {
        private double m_scale = 1.0;
        private double m_bias;

        public double Bias
        {
            // PORTED_RVA: 0x510be78
            get => m_bias;
            // PORTED_RVA: 0x510be80
            set => m_bias = value;
        }

        public double Scale
        {
            // PORTED_RVA: 0x510be88
            get => m_scale;
            // PORTED_RVA: 0x510be90
            set => m_scale = value;
        }

        // PORTED_RVA: 0x510bddc
        public ScaleBias()
            : base(1)
        {
        }

        // PORTED_RVA: 0x510bdec
        public ScaleBias(double scale, double bias, ModuleBase input)
            : base(1)
        {
            m_modules[0] = input;
            Bias = bias;
            Scale = scale;
        }

        // PORTED_RVA: 0x510be98
        public override double GetValue(double x, double y, double z)
        {
            return m_modules[0].GetValue(x, y, z) * m_scale + m_bias;
        }
    }
}
