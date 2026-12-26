// PORTED_CLASS: LibNoise.Unity.Operator.Subtract
namespace LibNoise.Unity.Operator
{
    public class Subtract : ModuleBase
    {
        // PORTED_RVA: 0x510c3a8
        public Subtract()
            : base(2)
        {
        }

        // PORTED_RVA: 0x510c3b0
        public Subtract(ModuleBase lhs, ModuleBase rhs)
            : base(2)
        {
            m_modules[0] = lhs;
            m_modules[1] = rhs;
        }

        // PORTED_RVA: 0x510c464
        public override double GetValue(double x, double y, double z)
        {
            return m_modules[0].GetValue(x, y, z) - m_modules[1].GetValue(x, y, z);
        }
    }
}
