// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.StatusBar.FollowFishingChestNotifyController
using Assets.Core.Any.Tween;
using Assets.Core.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.StatusBar
{
    public class FollowFishingChestNotifyController : ControllerBase
    {
        [Space]
        public TextMeshProUGUI RewardLabel;
        public Image RewardIcon;

        [Space]
        public AlphaAnimation AlphaAnimation;
        public LineAnimation LineAnimation;
        public float AnimationDelay;
        private GameManager _manager;

        public bool IsAnimated
        {
            // PORTED_RVA: 0x4ccc370
            get;
            // PORTED_RVA: 0x4ccc378
            private set;
        }

        // PORTED_RVA: 0x4ccc380
        public void Init(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x4ccc388
        public void Show(string text, string icon, float delay)
        {
            IsAnimated = true;
            RewardLabel.text = text;
            RewardIcon.sprite = _manager.LoadManager.GetSprite(icon);
            RewardIcon.enabled = true;
            RewardIcon.SetNativeSize();
            AlphaAnimation.Delay = delay;
            AlphaAnimation.Duration = 0.2f;
            AlphaAnimation.From = 0f;
            AlphaAnimation.To = 1f;
            AlphaAnimation.Play();
            LineAnimation.Duration = delay + 0.6f;
            LineAnimation.AddOnFinish(_ =>
            {
                AlphaAnimation.Delay = AnimationDelay;
                AlphaAnimation.Duration = 0.3f;
                AlphaAnimation.From = 1f;
                AlphaAnimation.To = 0f;
                AlphaAnimation.AddOnFinish(__ => IsAnimated = false);
                AlphaAnimation.Play();
            });
            LineAnimation.Play();
        }

        // PORTED_RVA: 0x4ccc514
        public override void Dispose()
        {
            LineAnimation.Stop();
            AlphaAnimation.Stop();
        }

        // PORTED_RVA: 0x4ccc544
        public FollowFishingChestNotifyController()
        {
            AnimationDelay = 3f;
        }
    }
}
