// PORTED_CLASS: LibNoise.Unity.Operator.Translate
namespace LibNoise.Unity.Operator
{
    public class Translate : ModuleBase
    {
        private double m_x = 1.0;
        private double m_y = 1.0;
        private double m_z = 1.0;

        public double X
        {
            // PORTED_RVA: 0x510cc40
            get => m_x;
            // PORTED_RVA: 0x510cc48
            set => m_x = value;
        }

        public double Y
        {
            // PORTED_RVA: 0x510cc50
            get => m_y;
            // PORTED_RVA: 0x510cc58
            set => m_y = value;
        }

        public double Z
        {
            // PORTED_RVA: 0x510cc60
            get => m_z;
            // PORTED_RVA: 0x510cc68
            set => m_z = value;
        }

        // PORTED_RVA: 0x510cb84
        public Translate()
            : base(1)
        {
        }

        // PORTED_RVA: 0x510cb9c
        public Translate(double x, double y, double z, ModuleBase input)
            : base(1)
        {
            m_modules[0] = input;
            X = x;
            Y = y;
            Z = z;
        }

        // PORTED_RVA: 0x510cc70
        public override double GetValue(double x, double y, double z)
        {
            return m_modules[0].GetValue(x + m_x, y + m_y, z + m_z);
        }
    }
}
