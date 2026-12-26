// PORTED_CLASS: LdoeClient.Timelines.TimelineDiff
using System.Collections.Generic;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Timelines
{
    public class TimelineDiff : ITimelineDiff
    {
        private readonly Queue<TimelineDataDiff> _timeline;

        public int Count
        {
            // PORTED_RVA: 0x892492c
            get => _timeline.Count;
        }

        // PORTED_RVA: 0x8924704
        public Queue<TimelineDataDiff> ExtractDiffsBefore(long ts)
        {
            Queue<TimelineDataDiff> queue = new Queue<TimelineDataDiff>();
            while (_timeline.Count > 0 && _timeline.Peek().Ts <= ts)
            {
                queue.Enqueue(_timeline.Dequeue());
            }

            return queue;
        }

        // PORTED_RVA: 0x8924844
        public void Add(long serverTime, IValue from, IValue update, IValue removed, IValue worldEntityValue, IValue worldFrom, IValue worldUpdate, IValue worldRemoved)
        {
            _timeline.Enqueue(new TimelineDataDiff(serverTime, from, update, removed, worldEntityValue, worldFrom, worldUpdate, worldRemoved));
        }

        // PORTED_RVA: 0x8924974
        public void Clear()
        {
            _timeline.Clear();
        }

        // PORTED_RVA: 0x89249c4
        public TimelineDiff()
        {
            _timeline = new Queue<TimelineDataDiff>();
        }
    }
}
