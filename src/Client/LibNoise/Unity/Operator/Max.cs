// PORTED_CLASS: LibNoise.Unity.Operator.Max
using System;

namespace LibNoise.Unity.Operator
{
    public class Max : ModuleBase
    {
        // PORTED_RVA: 0x510b384
        public Max()
            : base(2)
        {
        }

        // PORTED_RVA: 0x510b38c
        public Max(ModuleBase lhs, ModuleBase rhs)
            : base(2)
        {
            m_modules[0] = lhs;
            m_modules[1] = rhs;
        }

        // PORTED_RVA: 0x510b440
        public override double GetValue(double x, double y, double z)
        {
            double a = m_modules[0].GetValue(x, y, z);
            double b = m_modules[1].GetValue(x, y, z);
            return Math.Max(a, b);
        }
    }
}
