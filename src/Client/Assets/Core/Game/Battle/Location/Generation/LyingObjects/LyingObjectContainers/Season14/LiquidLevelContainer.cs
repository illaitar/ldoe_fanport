// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season14.LiquidLevelContainer
using Assets.Core.Manager.Audio;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season14
{
    public class LiquidLevelContainer : LyingObjectContainer, ILocationLimitedResourceComponentContainer
    {
        [Space]
        public Transform LevelObjectTransform;
        public int SourceObjectFillingPart;
        private bool _isSoundPlaying;
        private ISoundUnit _sound;

        // PORTED_RVA: 0x4afb46c
        public void InitLocationLimitedResource(double value, double max)
        {
            int intVal = (int)value;
            UpdateFilling(intVal);
            SetSound(intVal);
        }

        // PORTED_RVA: 0x4afb518
        public void UpdateLocationLimitedResource(double oldValue, double newValue, double max)
        {
            int intVal = (int)newValue;
            UpdateFilling(intVal);
            SetSound(intVal);
        }

        // PORTED_RVA: 0x4afb4bc
        private void UpdateFilling(int fillingValue)
        {
            Vector3 localScale = LevelObjectTransform.localScale;
            LevelObjectTransform.localScale = new Vector3(localScale.x, (float)fillingValue / SourceObjectFillingPart, localScale.z);
        }

        // PORTED_RVA: 0x4afb508
        private void SetSound(int value)
        {
            if (value > 0)
            {
                PlaySound();
            }
            else
            {
                StopSound();
            }
        }

        // PORTED_RVA: 0x4afb568
        private void PlaySound()
        {
            if (!_isSoundPlaying)
            {
                _sound = ViewContext.SoundManager.PlaySound("audio_sounds_bioreactor_loop", transform, true, 0.1f);
                _isSoundPlaying = true;
            }
        }

        // PORTED_RVA: 0x4afb6f0
        private void StopSound()
        {
            _sound?.Stop();
            _isSoundPlaying = false;
        }

        // PORTED_RVA: 0x4afb794
        public override void Dispose()
        {
            base.Dispose();
            StopSound();
        }

        // PORTED_RVA: 0x4afb7b0
        public LiquidLevelContainer()
        {
        }
    }
}
