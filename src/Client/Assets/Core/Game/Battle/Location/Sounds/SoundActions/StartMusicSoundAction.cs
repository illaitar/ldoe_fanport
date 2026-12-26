// PORTED_CLASS: Assets.Core.Game.Battle.Location.Sounds.SoundActions.StartMusicSoundAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.Sounds.SoundActions
{
    public class StartMusicSoundAction : global::Assets.Core.Game.Battle.Location.Sounds.SoundActions.ISoundAction
    {
        private readonly string _sound;

        // PORTED_RVA: 0x4ac5938
        public StartMusicSoundAction(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            _sound = global::Extensions.RawNodeExtension.GetString(descrNode, "sound", string.Empty);
        }

        // PORTED_RVA: 0x4ac59c4
        public void Use(global::Assets.Core.Game.Battle.Location.Sounds.LocationSoundsController locationSoundsController)
        {
            locationSoundsController.StartMusic(_sound);
        }
    }
}
