// PORTED_CLASS: LdoeClient.Utils.PeriodAverageValue
using System.Collections.Generic;
using Framework.Legacy.Core.Now;

namespace LdoeClient.Utils
{
    public class PeriodAverageValue
    {
        private readonly INow _now;
        private readonly long _period;
        private long _currentValue;
        private long _summ;
        private Queue<long> _ts;
        private Queue<long> _values;

        public long Value
        {
            // PORTED_RVA: 0x8923da8
            get => _currentValue;
        }

        public float Average
        {
            // PORTED_RVA: 0x8923db0
            get
            {
                RemoveOldValues();
                if (_values.Count > 0)
                {
                    return (float)_summ / _values.Count;
                }

                return 0f;
            }
        }

        public long Min
        {
            // PORTED_RVA: 0x8923ef4
            get
            {
                RemoveOldValues();
                if (_values.Count == 0)
                {
                    return 0L;
                }

                long min = long.MaxValue;
                foreach (long value in _values)
                {
                    if (value < min)
                    {
                        min = value;
                    }
                }

                return min;
            }
        }

        public long Max
        {
            // PORTED_RVA: 0x892405c
            get
            {
                RemoveOldValues();
                if (_values.Count == 0)
                {
                    return 0L;
                }

                long max = long.MinValue;
                foreach (long value in _values)
                {
                    if (value > max)
                    {
                        max = value;
                    }
                }

                return max;
            }
        }

        private long Now
        {
            // PORTED_RVA: 0x8923c88
            get => (long)_now.Get;
        }

        // PORTED_RVA: 0x8923b28
        public PeriodAverageValue(INow now, long period)
        {
            _ts = new Queue<long>();
            _values = new Queue<long>();
            _now = now;
            _period = period;
        }

        // PORTED_RVA: 0x8923bfc
        public void Set(long value)
        {
            _currentValue = value;
        }

        // PORTED_RVA: 0x8923c04
        public void Update()
        {
            _values.Enqueue(_currentValue);
            _ts.Enqueue(Now);
            _summ += _currentValue;
        }

        // PORTED_RVA: 0x8923d44
        public void Reset()
        {
            _currentValue = 0L;
            _summ = 0L;
            _ts.Clear();
            _values.Clear();
        }

        // PORTED_RVA: 0x8923e20
        private void RemoveOldValues()
        {
            long now = Now;
            while (_ts.Count > 1 && _ts.Peek() < now - _period)
            {
                _ts.Dequeue();
                _summ -= _values.Dequeue();
            }
        }
    }
}
