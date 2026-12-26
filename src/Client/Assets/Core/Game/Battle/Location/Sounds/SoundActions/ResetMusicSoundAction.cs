// PORTED_CLASS: Assets.Core.Game.Battle.Location.Sounds.SoundActions.ResetMusicSoundAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.Sounds.SoundActions
{
    public class ResetMusicSoundAction : global::Assets.Core.Game.Battle.Location.Sounds.SoundActions.ISoundAction
    {
        // PORTED_RVA: 0x4ac5838
        public ResetMusicSoundAction(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
        }

        // PORTED_RVA: 0x4ac5840
        public void Use(global::Assets.Core.Game.Battle.Location.Sounds.LocationSoundsController locationSoundsController)
        {
            locationSoundsController.ResetMusic();
        }
    }
}
