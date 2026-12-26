// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SpecialEffectLauncherContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class SpecialEffectLauncherContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.ParticleSystem ParticleSystem;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.GameObject[] VisibleObjects;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.ParticleSystem[] PartSystems;
        public bool StopOnTriggerFalse;
        public bool UpdateStateOnInit;
        [global::UnityEngine.SpaceAttribute]
        public string SoundName;
        protected global::Assets.Core.Manager.Audio.ISoundUnit _sound;

        // PORTED_RVA: 0x4af11e8
        public void InitTrigger(bool state)
        {
            if (UpdateStateOnInit)
            {
                UpdateTrigger(state);
            }
        }

        // PORTED_RVA: 0x4af1208
        public virtual void UpdateTrigger(bool state)
        {
            if (ParticleSystem != null)
            {
                ParticleSystem.Play();
            }
            for (int i = 0; i < PartSystems.Length; i++)
            {
                global::UnityEngine.ParticleSystem particleSystem = PartSystems[i];
                if (state)
                {
                    particleSystem.Play();
                }
                else if (StopOnTriggerFalse)
                {
                    particleSystem.Stop();
                }
            }
            for (int i = 0; i < VisibleObjects.Length; i++)
            {
                VisibleObjects[i].SetActive(state);
            }
            if (!state)
            {
                StopSound();
                return;
            }
            PlaySound(SoundName);
        }

        // PORTED_RVA: 0x4aed6fc
        protected void PlaySound(string sound)
        {
            StopSound();
            if (!string.IsNullOrEmpty(sound))
            {
                _sound = ViewContext.SoundManager.PlaySound(sound, RootTransform);
            }
        }

        // PORTED_RVA: 0x4af1360
        private void StopSound()
        {
            _sound?.Stop();
            _sound = null;
        }

        // PORTED_RVA: 0x4af140c
        private void OnDestroy()
        {
            StopSound();
        }

        // PORTED_RVA: 0x4aed874
        public SpecialEffectLauncherContainer()
        {
            StopOnTriggerFalse = true;
            SoundName = "sounds_builder_door_open";
        }
    }
}
