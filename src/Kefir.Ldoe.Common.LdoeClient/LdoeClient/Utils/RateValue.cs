// PORTED_CLASS: LdoeClient.Utils.RateValue
using System.Collections.Generic;
using Framework.Legacy.Core.Now;

namespace LdoeClient.Utils
{
    public class RateValue
    {
        private readonly INow _now;
        private readonly long _period;
        private long _value;
        private long _summ;
        private Queue<long> _ts;
        private Queue<long> _diff;

        public long PeriodDiff
        {
            // PORTED_RVA: 0x8924454
            get
            {
                RemoveOldValue();
                return _summ;
            }
        }

        private long Now
        {
            // PORTED_RVA: 0x8924398
            get => (long)_now.Get;
        }

        // PORTED_RVA: 0x89241c4
        public RateValue(INow now, long period)
        {
            _ts = new Queue<long>();
            _diff = new Queue<long>();
            _now = now;
            _period = period;
        }

        // PORTED_RVA: 0x8924298
        public void Reset()
        {
            _value = 0L;
            _summ = 0L;
            _ts.Clear();
            _diff.Clear();
        }

        // PORTED_RVA: 0x89242fc
        public void Add(long diff)
        {
            _value += diff;
            _diff.Enqueue(diff);
            _ts.Enqueue(Now);
            _summ += diff;
        }

        // PORTED_RVA: 0x892446c
        private void RemoveOldValue()
        {
            long now = Now;
            while (_ts.Count > 0 && _ts.Peek() < now - _period)
            {
                _ts.Dequeue();
                _summ -= _diff.Dequeue();
            }
        }
    }
}
