// PORTED_CLASS: Assets.Core.Models.Producers.WorldProducerClock
using LocalPackages.Producer.Runtime;

namespace Assets.Core.Models.Producers
{
    public class WorldProducerClock : IProducerClock
    {
        private double _now;

        // PORTED_RVA: 0x5c9116c
        public float Now => (float)_now;

        // PORTED_RVA: 0x5c90e7c
        public void Advance(float deltaTime)
        {
            if (deltaTime > 0f)
            {
                _now += deltaTime;
            }
        }

        // PORTED_RVA: 0x5c90fbc
        public WorldProducerClock()
        {
        }
    }
}
