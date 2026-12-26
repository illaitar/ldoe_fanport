// PORTED_CLASS: LibNoise.Unity.Operator.Invert
namespace LibNoise.Unity.Operator
{
    public class Invert : ModuleBase
    {
        // PORTED_RVA: 0x510b2d4
        public Invert()
            : base(1)
        {
        }

        // PORTED_RVA: 0x510b2dc
        public Invert(ModuleBase input)
            : base(1)
        {
            m_modules[0] = input;
        }

        // PORTED_RVA: 0x510b348
        public override double GetValue(double x, double y, double z)
        {
            return -m_modules[0].GetValue(x, y, z);
        }
    }
}
