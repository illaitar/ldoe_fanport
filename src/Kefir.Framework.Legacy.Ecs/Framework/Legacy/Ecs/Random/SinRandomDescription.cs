// PORTED_CLASS: Framework.Legacy.Ecs.Random.SinRandomDescription
using System;
using Framework.Legacy.Ecs.Seed;

namespace Framework.Legacy.Ecs.Random
{
    public class SinRandomDescription : RandomDescription
    {
        // PORTED_RVA: 0x88f5db0
        public SinRandomDescription(string id, string type, ISeed seed)
            : base(id, type, seed)
        {
        }

        // PORTED_RVA: 0x88f7514
        public override double GetNext(uint shift)
        {
            return (double)((long)(Math.Sin(shift) * 4294967296.0) & 0xFFFF) / 65536.0;
        }
    }
}
