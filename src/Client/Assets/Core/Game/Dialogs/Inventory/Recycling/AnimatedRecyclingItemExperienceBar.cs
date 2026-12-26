// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Recycling.AnimatedRecyclingItemExperienceBar
namespace Assets.Core.Game.Dialogs.Inventory.Recycling
{
    public class AnimatedRecyclingItemExperienceBar : global::Assets.Core.Game.Dialogs.Inventory.Recycling.RecyclingItemExperienceBar
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Animation LevelUpAnimation;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Any.Tween.SpriteFeelAnimation BarAnimation;
        private float _oldAmount;
        private float _newBarAmount;
        private const float AnimationDuration = 1.2f;
        private const float EndAnimationDelay = 0.3f;
        private int _levels;
        private int _startLevel;

        private event global::System.Action OnAnimationFinish
        {
            // PORTED_RVA: 0x50a5b6c
            add
            {
                _onAnimationFinish += value;
            }
            // PORTED_RVA: 0x50a5c08
            remove
            {
                _onAnimationFinish -= value;
            }
        }
        private global::System.Action _onAnimationFinish;

        public bool IsPlaing
        {
            // PORTED_RVA: 0x50a5b5c
            get;
            // PORTED_RVA: 0x50a5b64
            private set;
        }

        // PORTED_RVA: 0x50a5ca4
        protected override void UpdateBar(float newBarAmount, bool immediate)
        {
            _newBarAmount = newBarAmount;
            if (!immediate)
            {
                IsPlaing = true;
                BarAnimation.Stop();
                float currentFill = BarAnimation.Progress.fillAmount;
                BarAnimation.From = currentFill >= 1f ? 0f : currentFill;
                int currentLevelIndex = _resource.CurrentLevelIndex;
                int diff = currentLevelIndex - _startLevel;
                if (diff != 0 && _startLevel <= currentLevelIndex)
                {
                    _levels += diff;
                    _startLevel = currentLevelIndex;
                }
                float to = _levels <= 0 ? _newBarAmount : 1f;
                float endDelay = _levels <= 0 ? 0.3f : 0f;
                BarAnimation.To = to;
                BarAnimation.EndDelay = endDelay;
                BarAnimation.Duration = GetDuration(to - BarAnimation.From);
                BarAnimation.AddOnFinish(OnAnimated);
                BarAnimation.Play(false, null);
                return;
            }
            base.UpdateBar(newBarAmount, false);
            _levels = 0;
            _startLevel = _resource.CurrentLevelIndex;
            _oldAmount = newBarAmount;
            BarAnimation.From = newBarAmount;
            BarAnimation.StopAndReset();
            ResetLvlUpAnimation();
        }

        // PORTED_RVA: 0x50a6030
        public void AddOnAnimationFinish(global::System.Action action)
        {
            OnAnimationFinish += action;
        }

        // PORTED_RVA: 0x50a6014
        private float GetDuration(float barPart)
        {
            float duration = barPart * 1.2f;
            return duration <= 0.01f ? 0.01f : duration;
        }

        // PORTED_RVA: 0x50a6034
        private void OnAnimated(global::Assets.Core.Any.Tween.TweenAnimation obj)
        {
            if (_levels <= 0)
            {
                IsPlaing = false;
                _onAnimationFinish?.Invoke();
                _onAnimationFinish = null;
                return;
            }
            _levels--;
            PlayLvlUpAnimation();
            BarAnimation.Delay = 0f;
            BarAnimation.EndDelay = _levels > 0 ? 0f : 0.3f;
            BarAnimation.From = 0f;
            float to = _levels <= 0 ? _newBarAmount : 1f;
            BarAnimation.Duration = GetDuration(to);
            BarAnimation.To = to;
            BarAnimation.AddOnFinish(OnAnimated);
            BarAnimation.Play(false, null);
            IncBarImage.fillAmount = _levels <= 0 ? _newBarAmount : 1f;
        }

        // PORTED_RVA: 0x50a61ac
        private void PlayLvlUpAnimation()
        {
            string clipName = LevelUpAnimation.clip.name;
            LevelUpAnimation[clipName].speed = 1f;
            LevelUpAnimation[clipName].time = 0f;
            LevelUpAnimation.Play();
        }

        // PORTED_RVA: 0x50a5f6c
        private void ResetLvlUpAnimation()
        {
            string clipName = LevelUpAnimation.clip.name;
            LevelUpAnimation[clipName].speed = -1f;
            LevelUpAnimation[clipName].time = 0f;
            LevelUpAnimation.Play();
        }

        // PORTED_RVA: 0x50a6254
        public override void Dispose()
        {
            _onAnimationFinish = null;
            IsPlaing = false;
            BarAnimation.Stop();
            base.Dispose();
        }

        // PORTED_RVA: 0x50a647c
        public AnimatedRecyclingItemExperienceBar()
        {
        }
    }
}
