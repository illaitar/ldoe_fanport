// DISABLED_SCOPE: Sync Unity utility config (offline safe no-op, ABI preserved)
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Sync.Configs
{
    public class UnityUtilityConfig : global::Framework.Legacy.Utility.SubConfig.SubConfig
    {
        public override void Sink(global::Framework.Legacy.Core.Factory.ITypedDescriptionFactory<global::Framework.Legacy.Utility.Sink.ISink> factory)
        {
        }

        public UnityUtilityConfig()
        {
        }
    }
}
