// PORTED_CLASS: LibNoise.Unity.Operator.Power
using System;

namespace LibNoise.Unity.Operator
{
    public class Power : ModuleBase
    {
        // PORTED_RVA: 0x510b824
        public Power()
            : base(2)
        {
        }

        // PORTED_RVA: 0x510b82c
        public Power(ModuleBase lhs, ModuleBase rhs)
            : base(2)
        {
            m_modules[0] = lhs;
            m_modules[1] = rhs;
        }

        // PORTED_RVA: 0x510b8e0
        public override double GetValue(double x, double y, double z)
        {
            return Math.Pow(m_modules[0].GetValue(x, y, z), m_modules[1].GetValue(x, y, z));
        }
    }
}
