// PORTED_CLASS: LdoeClient.Utils.GoodUpdatesValue
using System.Collections.Generic;
using Framework.Legacy.Core.Now;

namespace LdoeClient.Utils
{
    public class GoodUpdatesValue
    {
        private readonly ISetNow _setNow;
        private readonly long _period;
        private readonly Queue<long> _queue;
        private readonly Queue<long> _ts;
        private readonly SmoothChangeValue _value;
        private long _sum;

        private float Percent
        {
            // PORTED_RVA: 0x8923000
            get
            {
                RemoveOldValues();
                if (_queue.Count > 0)
                {
                    return (float)_sum / _queue.Count;
                }

                return 0f;
            }
        }

        public float Value
        {
            // PORTED_RVA: 0x892338c
            get => _value.Value;
        }

        public int Count
        {
            // PORTED_RVA: 0x89233a8
            get => _queue.Count;
        }

        // PORTED_RVA: 0x8922d18
        public GoodUpdatesValue(ISetNow setNow, long period)
        {
            _queue = new Queue<long>();
            _ts = new Queue<long>();
            _setNow = setNow;
            _period = period;
            _value = new SmoothChangeValue(setNow, 0L, 8L, 16.667f);
        }

        // PORTED_RVA: 0x8922ea4
        public void Add(long value)
        {
            _sum += value;
            _queue.Enqueue(value);
            _ts.Enqueue((long)_setNow.Get);
        }

        // PORTED_RVA: 0x8922fa8
        public void Update()
        {
            _value.SetTargetValue((long)(Percent * 100f));
            _value.Update();
        }

        // PORTED_RVA: 0x89231ac
        private void RemoveOldValues()
        {
            long now = (long)_setNow.Get;
            while (_ts.Count > 0 && _ts.Peek() < now - _period)
            {
                _ts.Dequeue();
                _sum -= _queue.Dequeue();
            }
        }

        // PORTED_RVA: 0x8923308
        public void Reset()
        {
            _sum = 0L;
            _queue.Clear();
            _ts.Clear();
            _value.Reset();
        }
    }
}
