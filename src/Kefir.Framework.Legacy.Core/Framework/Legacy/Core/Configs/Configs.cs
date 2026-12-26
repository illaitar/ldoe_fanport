// PORTED_CLASS: Framework.Legacy.Core.Configs.Configs
using System.Collections.Generic;
using Framework.Legacy.Core.Config;
using Framework.Legacy.Core.Factories;

namespace Framework.Legacy.Core.Configs
{
    public class Configs : IConfigs
    {
        private readonly IRegisterFactories _factories;
        private readonly IEnumerable<IConfig> _configs;

        // PORTED_RVA: 0x88f1994
        public Configs(IRegisterFactories factories, IEnumerable<IConfig> configs)
        {
            _factories = factories;
            _configs = configs;
        }

        // PORTED_RVA: 0x88f19d8
        public void Init()
        {
            foreach (IConfig config in _configs)
            {
                config.Factory(_factories);
            }
        }
    }
}
