// PORTED_CLASS: LibNoise.Unity.Generator.Checker
using System;

namespace LibNoise.Unity.Generator
{
    public class Checker : ModuleBase
    {
        // PORTED_RVA: 0x510d5e4
        public Checker()
            : base(0)
        {
        }

        // PORTED_RVA: 0x510d624
        public override double GetValue(double x, double y, double z)
        {
            int ix = (int)Math.Floor(Utils.MakeInt32Range(x));
            int iy = (int)Math.Floor(Utils.MakeInt32Range(y));
            int iz = (int)Math.Floor(Utils.MakeInt32Range(z));
            return (((ix & 1) ^ (iy & 1) ^ (iz & 1)) != 0) ? -1.0 : 1.0;
        }
    }
}
