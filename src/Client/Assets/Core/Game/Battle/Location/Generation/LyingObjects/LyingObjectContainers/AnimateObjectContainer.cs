// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.AnimateObjectContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class AnimateObjectContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILyingObjectTriggerContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.Tween.TweenVector3Animation TweenAnimation;
        [global::UnityEngine.SpaceAttribute]
        public string AnimationSound;
        protected bool _currentState;
        protected global::Assets.Core.Manager.Audio.ISoundUnit _sound;

        // PORTED_RVA: 0x4ae9e08
        public void InitTrigger(bool state)
        {
            if (state)
            {
                OpenAnimation(true);
            }
            else
            {
                CloseAnimation(true);
            }
        }

        // PORTED_RVA: 0x4ae9e38
        public void UpdateTrigger(bool state)
        {
            if (_currentState == state)
            {
                return;
            }
            if (state)
            {
                OpenAnimation(false);
            }
            else
            {
                CloseAnimation(false);
            }
            StopSound();
            if (!string.IsNullOrEmpty(AnimationSound))
            {
                _sound = ViewContext.SoundManager.PlaySound(AnimationSound, RootTransform);
            }
        }

        // PORTED_RVA: 0x4aea0a0
        protected virtual void CloseAnimation(bool immediately)
        {
            if (TweenAnimation != null)
            {
                TweenAnimation.PlayInvert(immediately);
            }
        }

        // PORTED_RVA: 0x4aea13c
        protected virtual void OpenAnimation(bool immediately)
        {
            if (TweenAnimation != null)
            {
                TweenAnimation.Play(immediately);
            }
        }

        // PORTED_RVA: 0x4ae9ff4
        protected void StopSound()
        {
            _sound?.Stop();
            _sound = null;
        }

        // PORTED_RVA: 0x4aea1dc
        private void OnDestroy()
        {
            StopSound();
        }

        // PORTED_RVA: 0x4aea1e0
        public AnimateObjectContainer()
        {
            AnimationSound = "sounds_builder_door_open";
        }
    }
}
