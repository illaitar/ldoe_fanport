// PORTED_CLASS: Framework.Legacy.Core.Config.CompositeConfig`1
using System.Collections.Generic;

namespace Framework.Legacy.Core.Config
{
    public abstract class CompositeConfig<T> : Config
    {
        protected readonly IEnumerable<T> _configs;

        // PORTED_RVA: 0x823a184
        protected CompositeConfig(IEnumerable<T> configs)
        {
            _configs = configs;
        }
    }
}
