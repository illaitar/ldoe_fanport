// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Halloween.EventPumpkinObjectContainer
using Assets.Core.Manager.Audio;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Halloween
{
    public class EventPumpkinObjectContainer : LyingObjectContainer, ILyingObjectTriggerContainer
    {
        [Space]
        public MeshRenderer PumpkinMeshRenderer;
        public GameObject[] Candles;
        public string SoundsHalloweenMatch;
        protected ISoundUnit _sound;

        // PORTED_RVA: 0x4b01960
        public void InitTrigger(bool state)
        {
            UpdateView(state);
        }

        // PORTED_RVA: 0x4b01c14
        public void UpdateTrigger(bool state)
        {
            UpdateView(state);
        }

        // PORTED_RVA: 0x4b01964
        private void UpdateView(bool state)
        {
            if (PumpkinMeshRenderer != null)
            {
                MaterialPropertyBlock block = new MaterialPropertyBlock();
                block.SetFloat("_EmitValue", state ? 1f : 0f);
                PumpkinMeshRenderer.SetPropertyBlock(block);
            }
            foreach (GameObject candle in Candles)
            {
                candle.SetSafeActive(state);
                candle.GetComponent<ParticleSystem>().Play();
            }
            StopSound();
            if (state)
            {
                _sound = ViewContext.SoundManager.PlaySound(SoundsHalloweenMatch, transform);
            }
        }

        // PORTED_RVA: 0x4b01c18
        protected void StopSound()
        {
            _sound?.Stop();
            _sound = null;
        }

        // PORTED_RVA: 0x4b01cc4
        private void OnDestroy()
        {
            StopSound();
        }

        // PORTED_RVA: 0x4b01cc8
        public EventPumpkinObjectContainer()
        {
            SoundsHalloweenMatch = "sounds_halloween_match";
        }
    }
}
