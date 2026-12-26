// PORTED_CLASS: LibNoise.Unity.Generator.Const
namespace LibNoise.Unity.Generator
{
    public class Const : ModuleBase
    {
        private double m_value;

        public double Value
        {
            // PORTED_RVA: 0x510d90c
            get => m_value;
            // PORTED_RVA: 0x510d914
            set => m_value = value;
        }

        // PORTED_RVA: 0x510d878
        public Const()
            : base(0)
        {
        }

        // PORTED_RVA: 0x510d8b8
        public Const(double value)
            : base(0)
        {
            Value = value;
        }

        // PORTED_RVA: 0x510d91c
        public override double GetValue(double x, double y, double z)
        {
            return m_value;
        }
    }
}
