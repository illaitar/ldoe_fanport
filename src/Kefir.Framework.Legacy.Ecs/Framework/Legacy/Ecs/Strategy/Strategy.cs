// PORTED_CLASS: Framework.Legacy.Ecs.Strategy.Strategy
using Framework.Legacy.Core.ReplicationSettings;

namespace Framework.Legacy.Ecs.Strategy
{
    public abstract class Strategy : IStrategy
    {
        public abstract bool Contains(string key, IReplicationSettings settings);

        // PORTED_RVA: 0x88f624c
        protected Strategy()
        {
        }
    }
}
