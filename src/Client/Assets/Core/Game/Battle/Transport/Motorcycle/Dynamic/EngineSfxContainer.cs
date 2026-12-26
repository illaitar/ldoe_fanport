// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic.EngineSfxContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic
{
    public class EngineSfxContainer : global::UnityEngine.MonoBehaviour
    {
        // PORTED_RVA: 0x4a652fc
        // PORTED_RVA: 0x4a65304
        [field: global::UnityEngine.SerializeField]
        public global::UnityEngine.ParticleSystem BackfireSfx { get; private set; }

        // PORTED_RVA: 0x4a6530c
        // PORTED_RVA: 0x4a65314
        [field: global::UnityEngine.SerializeField]
        public global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> NitroSfx { get; private set; }

        // PORTED_RVA: 0x4a6531c
        public EngineSfxContainer()
        {
        }
    }
}
