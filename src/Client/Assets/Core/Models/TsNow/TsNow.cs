// PORTED_CLASS: Assets.Core.Models.TsNow.TsNow
namespace Assets.Core.Models.TsNow
{
    public class TsNow : ITsNow
    {
        private double _maxAberration;
        private double _now;
        private long _nowMilliseconds;
        private double _serverTime;

        // PORTED_RVA: 0x5b80400
        public double Now => _now;

        // PORTED_RVA: 0x5b80408
        public long NowMilliseconds => _nowMilliseconds;

        // PORTED_RVA: 0x5b80410
        public TsNow(double ts, double maxAberration)
        {
            UpdateInitProperties(ts, maxAberration);
        }

        // PORTED_RVA: 0x5b80468
        public void UpdateInitProperties(double serverTs, double maxAberration)
        {
            _serverTime = serverTs;
            _maxAberration = maxAberration;
            SetNow(serverTs);
        }

        // PORTED_RVA: 0x5b804cc
        public void Sync(double ts)
        {
            _serverTime = ts;
            if (_now < ts)
            {
                SetNow(ts);
            }
        }

        // PORTED_RVA: 0x5b8050c
        public void Update(double dt)
        {
            if (double.IsPositiveInfinity(_maxAberration))
            {
                SetNow(_now + dt);
                _serverTime = _now;
                return;
            }
            if (_now <= _serverTime + _maxAberration)
            {
                SetNow(_now + dt);
            }
        }

        // PORTED_RVA: 0x5b8049c
        private void SetNow(double now)
        {
            _now = now;
            _nowMilliseconds = (long)(now * 1000.0);
        }
    }
}
