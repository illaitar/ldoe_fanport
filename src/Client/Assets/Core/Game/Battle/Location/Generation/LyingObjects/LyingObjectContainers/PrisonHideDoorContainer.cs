// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.PrisonHideDoorContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class PrisonHideDoorContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.Battle.Builder.ToiletDoorController toiletDoorController;
        [global::UnityEngine.SpaceAttribute]
        public string OpenSound;
        public string CloseSound;
        protected global::Assets.Core.Manager.Audio.ISoundUnit _sound;

        // PORTED_RVA: 0x4aefb24
        public void InitTrigger(bool state)
        {
            toiletDoorController.OnUse();
        }

        // PORTED_RVA: 0x4aefb3c
        public void UpdateTrigger(bool state)
        {
            toiletDoorController.OnUse();
            StopSound();
            string sound = state ? OpenSound : CloseSound;
            if (!string.IsNullOrEmpty(sound))
            {
                _sound = ViewContext.SoundManager.PlaySound(sound, RootTransform);
            }
        }

        // PORTED_RVA: 0x4aefcd4
        protected void StopSound()
        {
            _sound?.Stop();
            _sound = null;
        }

        // PORTED_RVA: 0x4aefd80
        private void OnDestroy()
        {
            StopSound();
        }

        // PORTED_RVA: 0x4aefd84
        public PrisonHideDoorContainer()
        {
            OpenSound = "sounds_builder_door_open";
            CloseSound = "sounds_builder_door_close";
        }
    }
}
