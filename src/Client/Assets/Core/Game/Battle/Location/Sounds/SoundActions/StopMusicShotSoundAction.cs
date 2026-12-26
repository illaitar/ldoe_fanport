// PORTED_CLASS: Assets.Core.Game.Battle.Location.Sounds.SoundActions.StopMusicShotSoundAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Location.Sounds.SoundActions
{
    public class StopMusicShotSoundAction : global::Assets.Core.Game.Battle.Location.Sounds.SoundActions.ISoundAction
    {
        // PORTED_RVA: 0x4ac59e0
        public StopMusicShotSoundAction(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
        }

        // PORTED_RVA: 0x4ac59e8
        public void Use(global::Assets.Core.Game.Battle.Location.Sounds.LocationSoundsController locationSoundsController)
        {
            locationSoundsController.StopMusicShot();
        }
    }
}
