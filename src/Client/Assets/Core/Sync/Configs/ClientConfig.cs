// DISABLED_SCOPE: Sync client config (offline safe no-op, ABI preserved)
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Sync.Configs
{
    public class ClientConfig : global::Framework.Legacy.Core.Config.Config
    {
        public override void Factory(global::Framework.Legacy.Core.Factories.IRegisterFactories factories)
        {
        }

        private void SpellInputAdapter(global::Assets.Core.Sync.Controllers.Battle.Spells.SpellPlayer.InputAdapter.SpellInputAdapterFactory factory)
        {
        }

        public ClientConfig()
        {
        }
    }
}
