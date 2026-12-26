// PORTED_CLASS: Assets.Core.Any.TimerComparer
using System.Collections.Generic;

namespace Assets.Core.Any
{
    public sealed class TimerComparer : Comparer<ISystemTimer>
    {
        // PORTED_RVA: 0x532c768
        public override int Compare(ISystemTimer first, ISystemTimer second)
        {
            int result = first.TargetTsMilliseconds.CompareTo(second.TargetTsMilliseconds);
            if (result != 0)
            {
                return result;
            }

            return first.Index.CompareTo(second.Index);
        }

        // PORTED_RVA: 0x532c958
        public TimerComparer()
        {
        }
    }
}
