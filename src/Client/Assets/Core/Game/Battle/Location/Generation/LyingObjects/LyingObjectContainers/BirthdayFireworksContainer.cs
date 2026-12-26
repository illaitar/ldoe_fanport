// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.BirthdayFireworksContainer
using System.Collections;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class BirthdayFireworksContainer : LyingObjectContainer, ILyingObjectTriggerContainer
    {
        public ParticleSystem[] ParticleSystems;
        public Renderer ObjectRenderer;
        public string SoundsFireworksExpl;
        public int PlaySoundTimes;

        // PORTED_RVA: 0x4aeabfc
        public void InitTrigger(bool state)
        {
            for (int i = 0; i < ParticleSystems.Length; i++)
            {
                ParticleSystems[i].gameObject.SetSafeActive(state);
            }
            if (state)
            {
                ObjectRenderer.material.DisableKeyword("COLORTINTWITHMASK");
            }
        }

        // PORTED_RVA: 0x4aeacd0
        public void UpdateTrigger(bool state)
        {
            if (state)
            {
                StartCoroutine(PlaySouds(PlaySoundTimes));
            }
            for (int i = 0; i < ParticleSystems.Length; i++)
            {
                ParticleSystem ps = ParticleSystems[i];
                ps.gameObject.SetSafeActive(state);
                ParticleSystem.EmissionModule emission = ps.emission;
                emission.SetBursts(new ParticleSystem.Burst[]
                {
                    new ParticleSystem.Burst(0f, 4),
                    new ParticleSystem.Burst(0.65f, 4),
                    new ParticleSystem.Burst(1.25f, 4),
                    new ParticleSystem.Burst(1.85f, 4)
                });
                ps.Play();
            }
            StartCoroutine(MatCorrection());
        }

        // PORTED_RVA: 0x4aeaf4c
        private IEnumerator PlaySouds(int times)
        {
            for (int i = 0; i < times; i++)
            {
                ViewContext.SoundManager.PlaySound(SoundsFireworksExpl);
                yield return new WaitForSeconds(0.6f);
            }
        }

        // PORTED_RVA: 0x4aeafc8
        private IEnumerator MatCorrection()
        {
            yield return new WaitForSeconds(2f);
            ObjectRenderer.material.EnableKeyword("COLORTINTWITHMASK");
        }

        // PORTED_RVA: 0x4aeb084
        public BirthdayFireworksContainer()
        {
            SoundsFireworksExpl = "sounds_china_explosion_fireworks";
        }
    }
}
