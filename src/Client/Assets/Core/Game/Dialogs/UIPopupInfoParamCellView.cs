// PORTED_CLASS: Assets.Core.Game.Dialogs.UIPopupInfoParamCellView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs
{
    public class UIPopupInfoParamCellView : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        public GameObject IconRoot;
        public Image IconImage;
        public CustomText ValueLabel;
        public CustomText FirstAmountLabel;
        public CustomText SecondAmountLabel;
        public StateGroup AmountGroup;

        // PORTED_RVA: 0x4d3e134
        public void Setup(Sprite icon, string value, string firstAmount, string secondAmount)
        {
            if (Root != null)
            {
                Root.SetActive(true);
            }

            bool hasIcon = icon != null;
            if (IconRoot != null)
            {
                IconRoot.SetActive(hasIcon);
            }

            if (IconImage != null)
            {
                IconImage.gameObject.SetActive(hasIcon);
                IconImage.sprite = icon;
            }

            if (ValueLabel != null)
            {
                ValueLabel.text = value ?? string.Empty;
            }

            if (FirstAmountLabel != null)
            {
                FirstAmountLabel.text = firstAmount ?? string.Empty;
            }

            if (SecondAmountLabel != null)
            {
                SecondAmountLabel.text = secondAmount ?? string.Empty;
            }

            if (AmountGroup != null)
            {
                AmountGroup.State = string.IsNullOrEmpty(secondAmount) ? 0 : 1;
            }
        }

        // PORTED_RVA: 0x4d3e3f4
        public void Hide()
        {
            if (Root != null)
            {
                Root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x4d3e484
        public UIPopupInfoParamCellView()
        {
        }
    }
}
