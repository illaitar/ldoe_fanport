// PORTED_CLASS: LdoeClient.Timelines.TimelineDataDiff
using Framework.Legacy.Core.Value;

namespace LdoeClient.Timelines
{
    public struct TimelineDataDiff
    {
        private readonly long _ts;
        private readonly IValue _from;
        private readonly IValue _update;
        private readonly IValue _removed;
        private readonly IValue _worldEntityValue;
        private readonly IValue _worldFrom;
        private readonly IValue _worldUpdate;
        private readonly IValue _worldRemoved;

        public long Ts
        {
            // PORTED_RVA: 0x89246c4
            get => _ts;
        }

        public IValue From
        {
            // PORTED_RVA: 0x89246cc
            get => _from;
        }

        public IValue Update
        {
            // PORTED_RVA: 0x89246d4
            get => _update;
        }

        public IValue Removed
        {
            // PORTED_RVA: 0x89246dc
            get => _removed;
        }

        public IValue WorldEntityValue
        {
            // PORTED_RVA: 0x89246e4
            get => _worldEntityValue;
        }

        public IValue WorldFrom
        {
            // PORTED_RVA: 0x89246ec
            get => _worldFrom;
        }

        public IValue WorldUpdate
        {
            // PORTED_RVA: 0x89246f4
            get => _worldUpdate;
        }

        public IValue WorldRemoved
        {
            // PORTED_RVA: 0x89246fc
            get => _worldRemoved;
        }

        // PORTED_RVA: 0x8924618
        public TimelineDataDiff(long ts, IValue from, IValue update, IValue removed, IValue worldEntityValue, IValue worldFrom, IValue worldUpdate, IValue worldRemoved)
        {
            _ts = ts;
            _from = from;
            _update = update;
            _removed = removed;
            _worldEntityValue = worldEntityValue;
            _worldFrom = worldFrom;
            _worldUpdate = worldUpdate;
            _worldRemoved = worldRemoved;
        }
    }
}
