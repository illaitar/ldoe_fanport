// PORTED_CLASS: Framework.Legacy.Core.Tick.Tick
namespace Framework.Legacy.Core.Tick
{
    public class Tick : ITick
    {
        private long _elapsedTime;
        private long _ts;
        private long _tickIndex;

        // PORTED_RVA: 0x88e4438
        public long Period { get; }

        // PORTED_RVA: 0x88e43fc
        public Tick(long ts, long tickIndex, long period)
        {
            _ts = ts;
            _tickIndex = tickIndex;
            Period = period;
        }

        // PORTED_RVA: 0x88e4440
        public void Inc()
        {
            _tickIndex++;
            _ts += Period;
            _elapsedTime += Period;
        }
    }
}
