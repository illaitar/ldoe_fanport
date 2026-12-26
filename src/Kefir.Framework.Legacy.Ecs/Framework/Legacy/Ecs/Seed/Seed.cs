// PORTED_CLASS: Framework.Legacy.Ecs.Seed.Seed
using Framework.Legacy.Ecs.Entity;

namespace Framework.Legacy.Ecs.Seed
{
    public abstract class Seed : ISeed
    {
        public abstract uint Generate(IEntity entity);

        // PORTED_RVA: 0x88f7388
        protected Seed()
        {
        }
    }
}
