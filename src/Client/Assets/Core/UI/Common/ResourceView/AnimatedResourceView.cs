using Assets.Core.Any.Tween;
using Assets.Core.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.UI.Common.ResourceView
{
    public class AnimatedResourceView : ResourceViewBase
    {
        [SerializeField]
        private CustomText _text;
        [SerializeField]
        private Image _icon;
        [SerializeField]
        private TweenAnimation _animation;

        // PORTED_RVA: 0x53e56b4
        public override void InitialDraw(string text, Sprite icon)
        {
            _text.text = text;
            if (icon != null)
            {
                _icon.sprite = icon;
            }
        }

        // PORTED_RVA: 0x53e5760
        public override void InitTooltip(GameManager manager, string caption, string description, bool useLocalization)
        {
        }

        // PORTED_RVA: 0x53e5764
        public override void Draw(string text, bool isGrow)
        {
            _animation.Stop();
            _animation.Play();
            _text.text = text;
        }

        // PORTED_RVA: 0x53e57c0
        public AnimatedResourceView()
        {
        }
    }
}
