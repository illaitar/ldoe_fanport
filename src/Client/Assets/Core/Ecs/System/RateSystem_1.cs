// PORTED_CLASS: Assets.Core.Ecs.System.RateSystem`1
namespace Assets.Core.Ecs.System
{
    public abstract class RateSystem<T> : System<T>
    {
        private readonly float _period;
        private double _elapsedTime;

        // PORTED_RVA: 0x78079ac
        protected RateSystem(string id, float rate, int chunkCount = 1)
            : this(id, rate, true, chunkCount)
        {
        }

        // PORTED_RVA: 0x7807a00
        private RateSystem(string id, float rate, bool useTimeShift, int chunkCount = 1)
            : base(id, chunkCount)
        {
            _period = 1f / rate;
            _elapsedTime = useTimeShift ? SystemTimeShift.Next(_period) : 0.0;
        }

        // PORTED_RVA: 0x7807a64
        public override void Update(double deltaTime)
        {
            if (_elapsedTime >= (double)_period)
            {
                base.Update(_period);
                _elapsedTime -= _period;
            }
            _elapsedTime += deltaTime;
        }
    }
}
