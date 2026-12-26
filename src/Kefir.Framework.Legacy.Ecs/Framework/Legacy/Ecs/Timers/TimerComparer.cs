// PORTED_CLASS: Framework.Legacy.Ecs.Timers.TimerComparer
using System.Collections.Generic;
using Framework.Legacy.Ecs.Timer;

namespace Framework.Legacy.Ecs.Timers
{
    public class TimerComparer : Comparer<ITimer>
    {
        // PORTED_RVA: 0x88f351c
        public override int Compare(ITimer first, ITimer second)
        {
            int result = first.Time.CompareTo(second.Time);
            if (result == 0)
            {
                return first.Index.CompareTo(second.Index);
            }
            return result;
        }

        // PORTED_RVA: 0x88f370c
        public TimerComparer()
        {
        }
    }
}
