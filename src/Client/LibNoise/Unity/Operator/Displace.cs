// PORTED_CLASS: LibNoise.Unity.Operator.Displace
namespace LibNoise.Unity.Operator
{
    public class Displace : ModuleBase
    {
        public ModuleBase X
        {
            // PORTED_RVA: 0x510aea4
            get => m_modules[1];
            // PORTED_RVA: 0x510aed0
            set => m_modules[1] = value;
        }

        public ModuleBase Y
        {
            // PORTED_RVA: 0x510af34
            get => m_modules[2];
            // PORTED_RVA: 0x510af60
            set => m_modules[2] = value;
        }

        public ModuleBase Z
        {
            // PORTED_RVA: 0x510afc4
            get => m_modules[3];
            // PORTED_RVA: 0x510aff0
            set => m_modules[3] = value;
        }

        // PORTED_RVA: 0x510ad60
        public Displace()
            : base(4)
        {
        }

        // PORTED_RVA: 0x510ad68
        public Displace(ModuleBase input, ModuleBase x, ModuleBase y, ModuleBase z)
            : base(4)
        {
            m_modules[0] = input;
            m_modules[1] = x;
            m_modules[2] = y;
            m_modules[3] = z;
        }

        // PORTED_RVA: 0x510b054
        public override double GetValue(double x, double y, double z)
        {
            return m_modules[0].GetValue(x + m_modules[1].GetValue(x, y, z), y + m_modules[1].GetValue(x, y, z), z + m_modules[1].GetValue(x, y, z));
        }
    }
}
