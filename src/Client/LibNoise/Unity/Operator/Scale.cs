// PORTED_CLASS: LibNoise.Unity.Operator.Scale
namespace LibNoise.Unity.Operator
{
    public class Scale : ModuleBase
    {
        private double m_x = 1.0;
        private double m_y = 1.0;
        private double m_z = 1.0;

        public double X
        {
            // PORTED_RVA: 0x510bd60
            get => m_x;
            // PORTED_RVA: 0x510bd68
            set => m_x = value;
        }

        public double Y
        {
            // PORTED_RVA: 0x510bd70
            get => m_y;
            // PORTED_RVA: 0x510bd78
            set => m_y = value;
        }

        public double Z
        {
            // PORTED_RVA: 0x510bd80
            get => m_z;
            // PORTED_RVA: 0x510bd88
            set => m_z = value;
        }

        // PORTED_RVA: 0x510bca4
        public Scale()
            : base(1)
        {
        }

        // PORTED_RVA: 0x510bcbc
        public Scale(double x, double y, double z, ModuleBase input)
            : base(1)
        {
            m_modules[0] = input;
            X = x;
            Y = y;
            Z = z;
        }

        // PORTED_RVA: 0x510bd90
        public override double GetValue(double x, double y, double z)
        {
            return m_modules[0].GetValue(x * m_x, y * m_y, z * m_z);
        }
    }
}
