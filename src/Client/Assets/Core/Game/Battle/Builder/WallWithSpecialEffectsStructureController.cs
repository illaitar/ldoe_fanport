// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WallWithSpecialEffectsStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class WallWithSpecialEffectsStructureController : global::Assets.Core.Game.Battle.Builder.WallStructureController
    {
        private static readonly int EmitValue;
        private global::Assets.Core.Game.Battle.Builder.WallWithSpecialEffectsStructureContainer _sfxContainer;

        // PORTED_RVA: 0x4c50730
        static WallWithSpecialEffectsStructureController()
        {
            EmitValue = global::UnityEngine.Shader.PropertyToID("_EmitValue");
        }

        // PORTED_RVA: 0x4c50300
        protected override void OnInit()
        {
            base.OnInit();
            _sfxContainer = (global::Assets.Core.Game.Battle.Builder.WallWithSpecialEffectsStructureContainer)Container;
            StartEffects(Manager.DayNightTimeManager.CurrentState != global::Assets.Core.Manager.DayNightState.Night);
            if (_sfxContainer.StateOfParticlePlay == global::Assets.Core.Manager.DayNightState.AroundTheClock)
            {
                return;
            }

            Manager.DayNightTimeManager.OnChangeDay += StartEffects;
        }

        // PORTED_RVA: 0x4c5046c
        private void StartEffects(bool dayState)
        {
            bool play = CheckToPlay(dayState);
            foreach (var ps in _sfxContainer.ParticleSystems)
            {
                if (play)
                {
                    ps.Play();
                }
                else
                {
                    ps.Stop();
                }
            }

            _sfxContainer.DefaultMaterial.SetFloat(EmitValue, play ? 1f : 0f);
        }

        // PORTED_RVA: 0x4c50658
        private bool CheckToPlay(bool dayState)
        {
            if (_sfxContainer.StateOfParticlePlay == global::Assets.Core.Manager.DayNightState.AroundTheClock)
            {
                return true;
            }

            return (_sfxContainer.StateOfParticlePlay == global::Assets.Core.Manager.DayNightState.Night) ^ dayState;
        }

        // PORTED_RVA: 0x4c50690
        public override void Dispose()
        {
            Manager.DayNightTimeManager.OnChangeDay -= StartEffects;
            base.Dispose();
        }

        // PORTED_RVA: 0x4c50728
        public WallWithSpecialEffectsStructureController()
        {
        }
    }
}
