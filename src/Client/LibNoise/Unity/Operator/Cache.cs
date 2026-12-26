// PORTED_CLASS: LibNoise.Unity.Operator.Cache
namespace LibNoise.Unity.Operator
{
    public class Cache : ModuleBase
    {
        private double m_value;
        private bool m_cached;
        private double m_x;
        private double m_y;
        private double m_z;

        public override ModuleBase this[int index]
        {
            // PORTED_RVA: 0x510a470
            get => base[index];
            // PORTED_RVA: 0x510a474
            set
            {
                base[index] = value;
                m_cached = false;
            }
        }

        // PORTED_RVA: 0x510a3fc
        public Cache()
            : base(1)
        {
        }

        // PORTED_RVA: 0x510a404
        public Cache(ModuleBase input)
            : base(1)
        {
            m_modules[0] = input;
        }

        // PORTED_RVA: 0x510a48c
        public override double GetValue(double x, double y, double z)
        {
            if (!(m_cached && m_x == x && m_y == y && m_z == z))
            {
                m_value = m_modules[0].GetValue(x, y, z);
                m_x = x;
                m_y = y;
                m_z = z;
            }
            m_cached = true;
            return m_value;
        }
    }
}
