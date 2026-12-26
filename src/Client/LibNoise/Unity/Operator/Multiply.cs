// PORTED_CLASS: LibNoise.Unity.Operator.Multiply
namespace LibNoise.Unity.Operator
{
    public class Multiply : ModuleBase
    {
        // PORTED_RVA: 0x510b6d4
        public Multiply()
            : base(2)
        {
        }

        // PORTED_RVA: 0x510b6dc
        public Multiply(ModuleBase lhs, ModuleBase rhs)
            : base(2)
        {
            m_modules[0] = lhs;
            m_modules[1] = rhs;
        }

        // PORTED_RVA: 0x510b790
        public override double GetValue(double x, double y, double z)
        {
            return m_modules[0].GetValue(x, y, z) * m_modules[1].GetValue(x, y, z);
        }
    }
}
