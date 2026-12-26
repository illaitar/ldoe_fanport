// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SoundedCheckTriggerDecorContainer
using System.Collections.Generic;
using Assets.Core.Manager.Audio;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class SoundedCheckTriggerDecorContainer : CheckTriggerDecorContainer
    {
        private List<ISoundUnit> _sounds;
        [Space]
        public List<SoundDictinary> VisibleSounds;
        public List<SoundDictinary> InvisibleSounds;

        // PORTED_RVA: 0x4af0c18
        public override void InitTrigger(bool state)
        {
            base.InitTrigger(state);
            PlaySound(state);
        }

        // PORTED_RVA: 0x4af0c80
        public override void UpdateTrigger(bool state)
        {
            base.UpdateTrigger(state);
            PlaySound(state);
        }

        // PORTED_RVA: 0x4af0c40
        private void PlaySound(bool state)
        {
            StopSounds();
            FillSoundsList(state ? InvisibleSounds : VisibleSounds);
        }

        // PORTED_RVA: 0x4af0e74
        private void FillSoundsList(List<SoundDictinary> soundsDictionary)
        {
            foreach (SoundDictinary entry in soundsDictionary)
            {
                if (!string.IsNullOrEmpty(entry.SoundName))
                {
                    _sounds.Add(ViewContext.SoundManager.PlaySound(entry.SoundName, entry.SoundPlace));
                }
            }
        }

        // PORTED_RVA: 0x4af0ca8
        protected void StopSounds()
        {
            foreach (ISoundUnit sound in _sounds)
            {
                sound?.Stop();
            }
            _sounds.Clear();
        }

        // PORTED_RVA: 0x4af115c
        private void OnDestroy()
        {
            StopSounds();
        }

        // PORTED_RVA: 0x4af1160
        public SoundedCheckTriggerDecorContainer()
        {
            _sounds = new List<ISoundUnit>();
        }
    }
}
