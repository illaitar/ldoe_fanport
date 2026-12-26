// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season13.LoopEffectContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season13
{
    public class LoopEffectContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.ParticleSystem[] ParticleSystems;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject[] ObjectsToHide;

        // PORTED_RVA: 0x4afdc48
        public void InitTrigger(bool state)
        {
            StartStopParticleSystem(state);
            SwitchVisibility(state);
        }

        // PORTED_RVA: 0x4afdd90
        public void UpdateTrigger(bool state)
        {
            StartStopParticleSystem(state);
            SwitchVisibility(state);
        }

        // PORTED_RVA: 0x4afdc70
        private void StartStopParticleSystem(bool state)
        {
            for (int i = 0; i < ParticleSystems.Length; i++)
            {
                global::UnityEngine.ParticleSystem particleSystem = ParticleSystems[i];
                if (!state)
                {
                    particleSystem.Play();
                }
                global::UnityEngine.ParticleSystem.MainModule main = particleSystem.main;
                main.loop = !state;
            }
        }

        // PORTED_RVA: 0x4afdd20
        private void SwitchVisibility(bool state)
        {
            for (int i = 0; i < ObjectsToHide.Length; i++)
            {
                ObjectsToHide[i].SetActive(!state);
            }
        }

        // PORTED_RVA: 0x4afddb8
        public LoopEffectContainer()
        {
        }
    }
}
