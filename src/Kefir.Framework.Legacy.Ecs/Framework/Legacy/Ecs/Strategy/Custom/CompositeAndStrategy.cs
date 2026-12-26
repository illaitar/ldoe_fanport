// PORTED_CLASS: Framework.Legacy.Ecs.Strategy.Custom.CompositeAndStrategy
using System.Collections.Generic;
using Framework.Legacy.Core.ReplicationSettings;

namespace Framework.Legacy.Ecs.Strategy.Custom
{
    public class CompositeAndStrategy : Strategy
    {
        private readonly ICollection<IStrategy> _strategies;

        // PORTED_RVA: 0x88f6e98
        public CompositeAndStrategy(ICollection<IStrategy> strategies)
        {
            _strategies = strategies;
        }

        // PORTED_RVA: 0x88f6ec8
        public override bool Contains(string key, IReplicationSettings settings)
        {
            foreach (IStrategy strategy in _strategies)
            {
                if (!strategy.Contains(key, settings))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
