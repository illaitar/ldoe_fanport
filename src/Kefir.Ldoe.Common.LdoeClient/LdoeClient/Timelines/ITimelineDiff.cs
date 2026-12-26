// PORTED_CLASS: LdoeClient.Timelines.ITimelineDiff
using System.Collections.Generic;
using Framework.Legacy.Core.Value;

namespace LdoeClient.Timelines
{
    public interface ITimelineDiff
    {
        int Count { get; }
        Queue<TimelineDataDiff> ExtractDiffsBefore(long ts);
        void Add(long serverTime, IValue from, IValue update, IValue removed, IValue worldEntityValue, IValue worldFrom, IValue worldUpdate, IValue worldRemoved);
        void Clear();
    }
}
