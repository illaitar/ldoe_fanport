// PORTED_CLASS: Framework.Legacy.Core.Now.RealNow
using System;

namespace Framework.Legacy.Core.Now
{
    public class RealNow : Now
    {
        private readonly DateTime _start = new DateTime(1970, 1, 1);

        public override double Get
        {
            // PORTED_RVA: 0x88ed6c0
            get => DateTime.UtcNow.Subtract(_start).TotalMilliseconds;
        }

        // PORTED_RVA: 0x88ed770
        public RealNow()
        {
        }
    }
}
