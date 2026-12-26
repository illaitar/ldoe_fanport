// PORTED_CLASS: LibNoise.Unity.Operator.Add
namespace LibNoise.Unity.Operator
{
    public class Add : ModuleBase
    {
        // PORTED_RVA: 0x5109fe0
        public Add()
            : base(2)
        {
        }

        // PORTED_RVA: 0x5109fe8
        public Add(ModuleBase lhs, ModuleBase rhs)
            : base(2)
        {
            m_modules[0] = lhs;
            m_modules[1] = rhs;
        }

        // PORTED_RVA: 0x510a09c
        public override double GetValue(double x, double y, double z)
        {
            return m_modules[0].GetValue(x, y, z) + m_modules[1].GetValue(x, y, z);
        }
    }
}
