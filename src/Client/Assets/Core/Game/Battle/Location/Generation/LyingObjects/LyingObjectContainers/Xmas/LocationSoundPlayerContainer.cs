// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Xmas.LocationSoundPlayerContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Xmas
{
    public class LocationSoundPlayerContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        [global::UnityEngine.HeaderAttribute("Sound settings")]
        public global::UnityEngine.Transform SoundPosition;
        public string Sound;
        public global::Assets.Core.Manager.AudioCollectionType Collection;
        private global::Assets.Core.Manager.Audio.ISoundUnit _sound;

        // PORTED_RVA: 0x4af3324
        private void OnDestroy()
        {
            StopSound();
        }

        // PORTED_RVA: 0x4af33d4
        public void InitTrigger(bool state)
        {
            if (state)
            {
                _sound = InitSound();
            }
        }

        // PORTED_RVA: 0x4af3424
        public void UpdateTrigger(bool state)
        {
            if (!state)
            {
                StopSound();
            }
            else
            {
                _sound = CreateSoundUnit();
            }
        }

        // PORTED_RVA: 0x4af3410
        private global::Assets.Core.Manager.Audio.ISoundUnit InitSound()
        {
            if (Collection == global::Assets.Core.Manager.AudioCollectionType.Sound)
            {
                return CreateSoundUnit();
            }
            return null;
        }

        // PORTED_RVA: 0x4af3458
        private global::Assets.Core.Manager.Audio.ISoundUnit CreateSoundUnit()
        {
            return ViewContext.SoundManager.Play(Collection, Sound, SoundPosition);
        }

        // PORTED_RVA: 0x4af3328
        private void StopSound()
        {
            _sound?.Stop();
            _sound = null;
        }

        // PORTED_RVA: 0x4af3598
        public LocationSoundPlayerContainer()
        {
            Sound = "audio_music_fair_boombox";
        }
    }
}
