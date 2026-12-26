// PORTED_CLASS: Models.Model.Ratings.Schedule.OnceEventSchedule
using System;
using Framework.Legacy.Core.Now;

namespace Models.Model.Ratings.Schedule
{
    public class OnceEventSchedule : ScheduleBase
    {
        private readonly int _count;

        // PORTED_RVA: 0x8b68d20
        public OnceEventSchedule(long startTs, TimeSpan period, int count = 1)
        {
            StartTs = startTs;
            Period = period;
            _count = count;
        }

        // PORTED_RVA: 0x8b68d64
        public override long GetNextOccurrence(INow from)
        {
            if (from.Get < StartTs)
            {
                return StartTs;
            }
            if (IsActive(from))
            {
                int nextIndex = GetIndex(from) + 1;
                if (nextIndex < _count)
                {
                    return StartTs + (long)(Period.TotalMilliseconds * nextIndex);
                }
            }
            return long.MinValue;
        }

        // PORTED_RVA: 0x8b68fcc
        public override long? GetCurrentOccurrence(INow at)
        {
            if (!IsActive(at))
            {
                return null;
            }
            return StartTs + (long)(Period.TotalMilliseconds * GetIndex(at));
        }

        // PORTED_RVA: 0x8b690c8
        public override bool IsActive(INow at)
        {
            if (at.Get < StartTs)
            {
                return false;
            }
            return at.Get < StartTs + Period.TotalMilliseconds * _count;
        }

        // PORTED_RVA: 0x8b69240
        public override int GetPeriod(INow at)
        {
            return IsActive(at) ? GetIndex(at) : -1;
        }

        // PORTED_RVA: 0x8b68ebc
        private int GetIndex(INow at)
        {
            return (int)((at.Get - StartTs) / Period.TotalMilliseconds);
        }
    }
}
