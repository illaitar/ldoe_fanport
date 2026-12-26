// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.StatusBar.FollowNotifyItemController
using System.Collections.Generic;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Any.Tween;
using Assets.Core.Manager;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.StatusBar
{
    public class FollowNotifyItemController : ControllerBase
    {
        [Space]
        public TextMeshProUGUI Label;
        public Image Icon;

        [Space]
        public AlphaAnimation AlphaAnimation;
        public LineAnimation LineAnimation;

        [Space]
        public Color BadColor;
        public Color GoodColor;
        public Color NeutralColor;

        private readonly Dictionary<NotifyHudType, Color> _colors;
        private LoadManager _loadManager;

        public bool IsAnimated
        {
            // PORTED_RVA: 0x4ccd4a4
            get;
            // PORTED_RVA: 0x4ccd4ac
            private set;
        }

        // PORTED_RVA: 0x4ccccb8
        public void Init(LoadManager manager)
        {
            _loadManager = manager;
            _colors.Add(NotifyHudType.Bad, BadColor);
            _colors.Add(NotifyHudType.Good, GoodColor);
            _colors.Add(NotifyHudType.Neutral, NeutralColor);
        }

        // PORTED_RVA: 0x4ccd4b4
        public void Show(string text, NotifyHudType type)
        {
            ShowNotify(text, _colors[type]);
        }

        // PORTED_RVA: 0x4ccce8c
        public void Show(Notify notify)
        {
            if (!string.IsNullOrEmpty(notify.Icon))
            {
                SetIcon(notify);
            }
            else if (Icon != null)
            {
                Icon.gameObject.SetSafeActive(false);
            }

            Color color = notify.TextColor == Color.clear ? _colors[notify.HudType] : notify.TextColor;
            ShowNotify(notify.Text, color);
        }

        // PORTED_RVA: 0x4ccd524
        private void ShowNotify(string text, Color color)
        {
            Label.text = text;
            Label.color = color;
            ShowAnimation();
        }

        // PORTED_RVA: 0x4ccd59c
        private void SetIcon(Notify notify)
        {
            if (Icon != null)
            {
                Icon.gameObject.SetSafeActive(true);
                Icon.enabled = true;
                Icon.sprite = _loadManager.GetSprite(notify.Icon);
                Icon.color = notify.IconColor;
            }
        }

        // PORTED_RVA: 0x4ccd69c
        private void ShowAnimation()
        {
            IsAnimated = true;
            AlphaAnimation.Delay = 0f;
            AlphaAnimation.Duration = 0.2f;
            AlphaAnimation.From = 0f;
            AlphaAnimation.To = 1f;
            AlphaAnimation.Play();
            if (LineAnimation == null)
            {
                AlphaAnimation.AddOnFinish(_ =>
                {
                    AlphaAnimation.From = 1f;
                    AlphaAnimation.To = 0f;
                    AlphaAnimation.Delay = 0.6f;
                    AlphaAnimation.Duration = 0.3f;
                    AlphaAnimation.AddOnFinish(__ => IsAnimated = false);
                    AlphaAnimation.Play();
                });
            }
            else
            {
                LineAnimation.Duration = 0.6f;
                LineAnimation.AddOnFinish(_ =>
                {
                    AlphaAnimation.From = 1f;
                    AlphaAnimation.To = 0f;
                    AlphaAnimation.Delay = 0.6f;
                    AlphaAnimation.Duration = 0.3f;
                    AlphaAnimation.AddOnFinish(__ => IsAnimated = false);
                    AlphaAnimation.Play();
                });
                LineAnimation.Play();
            }
        }

        // PORTED_RVA: 0x4ccd820
        public override void Dispose()
        {
            if (LineAnimation != null)
            {
                LineAnimation.Stop();
            }

            AlphaAnimation.Stop();
        }

        // PORTED_RVA: 0x4ccd8a8
        public FollowNotifyItemController()
        {
            _colors = new Dictionary<NotifyHudType, Color>();
        }
    }
}
