// PORTED_CLASS: Framework.Legacy.Ecs.Strategy.ExceptStrategy
using System.Collections.Generic;
using Framework.Legacy.Core.ReplicationSettings;

namespace Framework.Legacy.Ecs.Strategy
{
    public class ExceptStrategy : Strategy
    {
        private readonly HashSet<string> _excludedKeys;

        // PORTED_RVA: 0x88f6d4c
        public ExceptStrategy(IEnumerable<string> excludedKeys)
        {
            _excludedKeys = new HashSet<string>(excludedKeys);
        }

        // PORTED_RVA: 0x88f6ddc
        public override bool Contains(string key, IReplicationSettings settings)
        {
            return !_excludedKeys.Contains(key);
        }
    }
}
