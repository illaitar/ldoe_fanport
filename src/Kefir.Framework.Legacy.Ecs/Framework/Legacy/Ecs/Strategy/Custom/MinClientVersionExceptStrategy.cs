// PORTED_CLASS: Framework.Legacy.Ecs.Strategy.Custom.MinClientVersionExceptStrategy
using System.Collections.Generic;
using Framework.Legacy.Core.ReplicationSettings;

namespace Framework.Legacy.Ecs.Strategy.Custom
{
    public class MinClientVersionExceptStrategy : Strategy
    {
        private readonly int _minClientVersion;
        private readonly ISet<string> _exceptKeys;

        // PORTED_RVA: 0x88f7208
        public MinClientVersionExceptStrategy(int minClientVersion, ISet<string> exceptKeys)
        {
            _minClientVersion = minClientVersion;
            _exceptKeys = exceptKeys;
        }

        // PORTED_RVA: 0x88f7240
        public override bool Contains(string key, IReplicationSettings settings)
        {
            if (!_exceptKeys.Contains(key))
            {
                return true;
            }
            return settings.ClientVersion >= _minClientVersion;
        }
    }
}
