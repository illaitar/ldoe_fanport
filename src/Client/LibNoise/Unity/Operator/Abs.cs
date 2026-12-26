// PORTED_CLASS: LibNoise.Unity.Operator.Abs
using System;

namespace LibNoise.Unity.Operator
{
    public class Abs : ModuleBase
    {
        // PORTED_RVA: 0x5109ec0
        public Abs()
            : base(1)
        {
        }

        // PORTED_RVA: 0x5109ec8
        public Abs(ModuleBase input)
            : base(1)
        {
            m_modules[0] = input;
        }

        // PORTED_RVA: 0x5109f34
        public override double GetValue(double x, double y, double z)
        {
            return Math.Abs(m_modules[0].GetValue(x, y, z));
        }
    }
}
