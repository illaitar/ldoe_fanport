using Assets.Core.Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Extensions;

namespace Assets.Core.UI.Common.PriceView
{
    public sealed class PriceView : ViewBase, IPriceView
    {
        [SerializeField]
        private CustomText PriceAmount;
        [SerializeField]
        private Image PriceIcon;
        [SerializeField]
        private CustomText PriceTitle;
        [SerializeField]
        private CustomText Caption;

        // PORTED_RVA: 0x53ed200
        // PORTED_RVA: 0x53ed208
        [field: SerializeField]
        public Button BuyButton { get; private set; }

        // PORTED_RVA: 0x53ed210
        public void Draw(int amount = 0, Sprite icon = null, string titleTerm = null, string captionTerm = null)
        {
            PriceAmount.gameObject.SetSafeActive(amount > 0);
            if (amount > 0)
            {
                PriceAmount.text = amount.ToString();
            }

            bool hasIcon = icon != null;
            PriceIcon.gameObject.SetSafeActive(hasIcon);
            if (hasIcon)
            {
                PriceIcon.sprite = icon;
            }

            if (PriceTitle != null)
            {
                bool hasTitle = !string.IsNullOrEmpty(titleTerm);
                PriceTitle.gameObject.SetSafeActive(hasTitle);
                if (hasTitle)
                {
                    PriceTitle.text = LocalizationManager.GetTermTranslation(titleTerm);
                }
            }

            if (Caption != null)
            {
                bool hasCaption = !string.IsNullOrEmpty(captionTerm);
                Caption.gameObject.SetSafeActive(hasCaption);
                if (hasCaption)
                {
                    Caption.text = LocalizationManager.GetTermTranslation(captionTerm);
                }
            }
        }

        // PORTED_RVA: 0x53ed4a8
        public void SetCaptionActive(bool active)
        {
            if (Caption == null)
            {
                return;
            }
            Caption.enabled = active;
        }

        // PORTED_RVA: 0x53ed540
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x53ed544
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x53ed548
        public PriceView()
        {
        }
    }
}
