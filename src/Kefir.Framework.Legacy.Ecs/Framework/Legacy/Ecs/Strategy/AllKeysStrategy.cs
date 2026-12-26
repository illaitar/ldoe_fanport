// PORTED_CLASS: Framework.Legacy.Ecs.Strategy.AllKeysStrategy
using Framework.Legacy.Core.ReplicationSettings;

namespace Framework.Legacy.Ecs.Strategy
{
    public class AllKeysStrategy : Strategy
    {
        // PORTED_RVA: 0x88f61ec
        // PORTED_RVA: 0x88f6254
        public static AllKeysStrategy Instance { get; } = new AllKeysStrategy();

        // PORTED_RVA: 0x88f6244
        public override bool Contains(string key, IReplicationSettings settings)
        {
            return true;
        }

        // PORTED_RVA: 0x88f5438
        public AllKeysStrategy()
        {
        }
    }
}
