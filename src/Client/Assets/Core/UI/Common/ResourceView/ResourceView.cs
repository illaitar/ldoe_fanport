using Assets.Core.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.UI.Common.ResourceView
{
    public class ResourceView : ResourceViewBase
    {
        [SerializeField]
        private CustomText _text;
        [SerializeField]
        private Image _icon;

        // PORTED_RVA: 0x53e57e0
        public override void InitialDraw(string text, Sprite icon)
        {
            _text.text = text;
            if (icon != null)
            {
                _icon.sprite = icon;
            }
        }

        // PORTED_RVA: 0x53e588c
        public override void InitTooltip(GameManager manager, string caption, string description, bool useLocalization)
        {
        }

        // PORTED_RVA: 0x53e5890
        public override void Draw(string text, bool isGrow)
        {
            _text.text = text;
        }

        // PORTED_RVA: 0x53e58a4
        public ResourceView()
        {
        }
    }
}
