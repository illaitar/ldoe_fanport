// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.Traps.EnterTriggerTrapController
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Bunker.Traps
{
    public class EnterTriggerTrapController : TriggerTrapController
    {
        public EnterTriggerTrapContainer Container;

        // PORTED_RVA: 0x4b86a54
        protected override void TriggerEnter()
        {
            foreach (ParticleSystem workEmitter in Container.WorkEmitters)
            {
                workEmitter.Play();
            }
            string soundEffect = Container.SoundEffect;
            Transform soundSource = Container.SoundSource;
            if (!string.IsNullOrEmpty(soundEffect) && soundSource != null)
            {
                Manager.SoundManager.PlaySound(soundEffect, soundSource, true, true);
            }
        }

        // PORTED_RVA: 0x4b86c18
        public EnterTriggerTrapController()
        {
        }
    }
}
