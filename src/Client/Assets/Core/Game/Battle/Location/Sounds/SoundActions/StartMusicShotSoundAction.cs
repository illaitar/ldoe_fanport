// PORTED_CLASS: Assets.Core.Game.Battle.Location.Sounds.SoundActions.StartMusicShotSoundAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.Sounds.SoundActions
{
    public class StartMusicShotSoundAction : global::Assets.Core.Game.Battle.Location.Sounds.SoundActions.ISoundAction
    {
        private readonly string _sound;
        private readonly float _duration;

        // PORTED_RVA: 0x4ac5854
        public StartMusicShotSoundAction(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            _sound = global::Extensions.RawNodeExtension.GetString(descrNode, "sound", string.Empty);
            _duration = global::Extensions.RawNodeExtension.GetFloat(descrNode, "duration", 0f);
        }

        // PORTED_RVA: 0x4ac5918
        public void Use(global::Assets.Core.Game.Battle.Location.Sounds.LocationSoundsController locationSoundsController)
        {
            locationSoundsController.StartMusicShot(_sound, _duration);
        }
    }
}
