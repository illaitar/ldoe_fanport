// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Prison.SwitchVisibilityContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Prison
{
    public class SwitchVisibilityContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        public global::System.Collections.Generic.List<global::UnityEngine.GameObject> VisibleObjects;
        public global::System.Collections.Generic.List<global::UnityEngine.GameObject> HidenObjects;
        [global::UnityEngine.SpaceAttribute]
        public string ActivateSound;
        public string DeactivateSound;
        private global::Assets.Core.Manager.Audio.ISoundUnit _sound;

        // PORTED_RVA: 0x4aff08c
        public void InitTrigger(bool state)
        {
            SwitchVisibility(state);
        }

        // PORTED_RVA: 0x4aff2a0
        public void UpdateTrigger(bool state)
        {
            SwitchVisibility(state);
            PlaySound(state ? ActivateSound : DeactivateSound);
        }

        // PORTED_RVA: 0x4aff090
        private void SwitchVisibility(bool state)
        {
            foreach (global::UnityEngine.GameObject hiddenObject in HidenObjects)
            {
                hiddenObject.SetActive(state);
            }
            foreach (global::UnityEngine.GameObject visibleObject in VisibleObjects)
            {
                visibleObject.SetActive(!state);
            }
        }

        // PORTED_RVA: 0x4aff2e0
        private void PlaySound(string sound)
        {
            StopSound();
            if (!string.IsNullOrEmpty(sound))
            {
                _sound = ViewContext.SoundManager.PlaySound(sound, RootTransform);
            }
        }

        // PORTED_RVA: 0x4aff454
        private void StopSound()
        {
            _sound?.Stop();
            _sound = null;
        }

        // PORTED_RVA: 0x4aff500
        private void OnDestroy()
        {
            StopSound();
        }

        // PORTED_RVA: 0x4afb9d4
        public SwitchVisibilityContainer()
        {
        }
    }
}
