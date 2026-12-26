// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WorkbenchAnimatedStructureContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class WorkbenchAnimatedStructureContainer : global::Assets.Core.Game.Battle.Builder.WorkbenchStructureContainer, global::Assets.Core.Game.Battle.Builder.IAnimatedContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Animator WorkAnimator;
        [global::UnityEngine.SpaceAttribute]
        public string StartAnimationTrigger = "Start";
        public string StopAnimationTrigger = "Stop";
        [global::UnityEngine.SpaceAttribute]
        public string WorkSound;

        // PORTED_RVA: 0x4c568d8
        public void Play()
        {
            WorkAnimator.SetTrigger(StartAnimationTrigger);
            foreach (global::UnityEngine.ParticleSystem workEffect in WorkEffects)
            {
                global::UnityEngine.ParticleSystem.EmissionModule emission = workEffect.emission;
                emission.enabled = true;
            }
        }

        // PORTED_RVA: 0x4c56a38
        public void Stop()
        {
            WorkAnimator.SetTrigger(StopAnimationTrigger);
            foreach (global::UnityEngine.ParticleSystem workEffect in WorkEffects)
            {
                global::UnityEngine.ParticleSystem.EmissionModule emission = workEffect.emission;
                emission.enabled = false;
            }
        }

        // PORTED_RVA: 0x4c56b98
        public WorkbenchAnimatedStructureContainer()
        {
        }
    }
}
