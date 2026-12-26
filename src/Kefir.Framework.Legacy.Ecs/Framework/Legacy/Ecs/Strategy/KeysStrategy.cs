// PORTED_CLASS: Framework.Legacy.Ecs.Strategy.KeysStrategy
using System.Collections.Generic;
using Framework.Legacy.Core.ReplicationSettings;

namespace Framework.Legacy.Ecs.Strategy
{
    public class KeysStrategy : Strategy
    {
        private readonly HashSet<string> _keys;

        // PORTED_RVA: 0x88f5598
        public KeysStrategy(IEnumerable<string> keys)
        {
            _keys = new HashSet<string>(keys);
        }

        // PORTED_RVA: 0x88f6e40
        public override bool Contains(string key, IReplicationSettings settings)
        {
            return _keys.Contains(key);
        }
    }
}
