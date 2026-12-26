// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WallWithSpecialEffectsStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class WallWithSpecialEffectsStructureContainer : global::Assets.Core.Game.Battle.Builder.WallStructureContainer
    {
        public global::System.Collections.Generic.List<global::UnityEngine.ParticleSystem> ParticleSystems;
        public global::Assets.Core.Manager.DayNightState StateOfParticlePlay;

        // PORTED_RVA: 0x4c502f8
        public WallWithSpecialEffectsStructureContainer()
        {
        }
    }
}
