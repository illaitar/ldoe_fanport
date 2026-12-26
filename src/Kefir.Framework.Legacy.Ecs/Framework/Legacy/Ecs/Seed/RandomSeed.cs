// PORTED_CLASS: Framework.Legacy.Ecs.Seed.RandomSeed
using Framework.Legacy.Ecs.Entity;

namespace Framework.Legacy.Ecs.Seed
{
    public class RandomSeed : Seed
    {
        private readonly global::System.Random _random = new global::System.Random();
        private readonly int _min;
        private readonly int _max;

        // PORTED_RVA: 0x88f5a2c
        public RandomSeed(int min, int max)
        {
            _min = min;
            _max = max;
        }

        // PORTED_RVA: 0x88f7390
        public override uint Generate(IEntity entity)
        {
            return (uint)_random.Next(_min, _max);
        }
    }
}
