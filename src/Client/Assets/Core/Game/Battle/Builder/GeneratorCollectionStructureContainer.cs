// PORTED_CLASS: Assets.Core.Game.Battle.Builder.GeneratorCollectionStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class GeneratorCollectionStructureContainer : global::Assets.Core.Game.Battle.Builder.CollectionStructureContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> FxObjects = new global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem>();
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Animator GeneratorAnimator;
        public global::Assets.Core.Any.SfxInstanceController SfxInstanceController;

        // PORTED_RVA: 0x4c38544
        public GeneratorCollectionStructureContainer()
        {
        }
    }
}
