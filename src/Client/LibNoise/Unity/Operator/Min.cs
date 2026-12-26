// PORTED_CLASS: LibNoise.Unity.Operator.Min
using System;

namespace LibNoise.Unity.Operator
{
    public class Min : ModuleBase
    {
        // PORTED_RVA: 0x510b52c
        public Min()
            : base(2)
        {
        }

        // PORTED_RVA: 0x510b534
        public Min(ModuleBase lhs, ModuleBase rhs)
            : base(2)
        {
            m_modules[0] = lhs;
            m_modules[1] = rhs;
        }

        // PORTED_RVA: 0x510b5e8
        public override double GetValue(double x, double y, double z)
        {
            double a = m_modules[0].GetValue(x, y, z);
            double b = m_modules[1].GetValue(x, y, z);
            return Math.Min(a, b);
        }
    }
}
