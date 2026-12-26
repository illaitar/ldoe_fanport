// PORTED_CLASS: Framework.Legacy.Ecs.Strategy.EmptyStrategy
using Framework.Legacy.Core.ReplicationSettings;

namespace Framework.Legacy.Ecs.Strategy
{
    public class EmptyStrategy : Strategy
    {
        // PORTED_RVA: 0x88f6d44
        public override bool Contains(string key, IReplicationSettings settings)
        {
            return false;
        }

        // PORTED_RVA: 0x88f5388
        public EmptyStrategy()
        {
        }
    }
}
