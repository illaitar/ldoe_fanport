// PORTED_CLASS: Framework.Legacy.Core.Config.Config
using Framework.Legacy.Core.Factories;

namespace Framework.Legacy.Core.Config
{
    public abstract class Config : IConfig
    {
        public abstract void Factory(IRegisterFactories factories);

        // PORTED_RVA: 0x88f1cf8
        protected Config()
        {
        }
    }
}
