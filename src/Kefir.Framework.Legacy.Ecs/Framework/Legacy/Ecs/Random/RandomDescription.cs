// PORTED_CLASS: Framework.Legacy.Ecs.Random.RandomDescription
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Typed;
using Framework.Legacy.Ecs.Seed;

namespace Framework.Legacy.Ecs.Random
{
    public abstract class RandomDescription : Typed, IRandomDescription, ITyped, IIdentified
    {
        private readonly ISeed _seed;

        // PORTED_RVA: 0x88f750c
        public ISeed Seed => _seed;

        // PORTED_RVA: 0x88f74dc
        protected RandomDescription(string id, string type, ISeed seed)
            : base(id, type)
        {
            _seed = seed;
        }

        public abstract double GetNext(uint shift);
    }
}
