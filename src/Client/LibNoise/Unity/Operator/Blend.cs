// PORTED_CLASS: LibNoise.Unity.Operator.Blend
namespace LibNoise.Unity.Operator
{
    public class Blend : ModuleBase
    {
        public ModuleBase Controller
        {
            // PORTED_RVA: 0x510a22c
            get => m_modules[2];
            // PORTED_RVA: 0x510a258
            set => m_modules[2] = value;
        }

        // PORTED_RVA: 0x510a130
        public Blend()
            : base(3)
        {
        }

        // PORTED_RVA: 0x510a138
        public Blend(ModuleBase lhs, ModuleBase rhs, ModuleBase controller)
            : base(3)
        {
            m_modules[0] = lhs;
            m_modules[1] = rhs;
            m_modules[2] = controller;
        }

        // PORTED_RVA: 0x510a2bc
        public override double GetValue(double x, double y, double z)
        {
            double a = m_modules[0].GetValue(x, y, z);
            double b = m_modules[1].GetValue(x, y, z);
            double c = (m_modules[2].GetValue(x, y, z) + 1.0) / 2.0;
            return Utils.InterpolateLinear(a, b, c);
        }
    }
}
