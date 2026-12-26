// PORTED_CLASS: Assets.Core.Game.Battle.Builder.FishingPondContainerWithSound
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class FishingPondContainerWithSound : global::Assets.Core.Game.Battle.Builder.FishingPondContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IInsertLocationObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.IFishingPlaceContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Transform SoundPosition;
        public string Sound = "sounds_other_fire";
        protected global::Assets.Core.Manager.Audio.ISoundUnit _sound;

        // PORTED_RVA: 0x4c36d00
        public override void Init(global::Assets.Core.Manager.IViewContext viewContext)
        {
            base.Init(viewContext);
            _sound = ViewContext.SoundManager.PlaySound(Sound, SoundPosition);
        }

        // PORTED_RVA: 0x4c36e60
        protected void StopSound()
        {
            _sound?.Stop();
            _sound = null;
        }

        // PORTED_RVA: 0x4c36f0c
        private void OnDestroy()
        {
            StopSound();
        }

        // PORTED_RVA: 0x4c36f10
        public FishingPondContainerWithSound()
        {
        }
    }
}
