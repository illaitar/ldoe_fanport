// PORTED_CLASS: Assets.Core.Game.Dialogs.Robodog.RobodogChargeStationDialogContainer
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using Client.UI.Common.ClickHoldController;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Robodog
{
    public class RobodogChargeStationDialogContainer : MonoBehaviour
    {
        public GameObject Root;
        public Button ChargeButton;
        public Button InfoButton;
        public GuiClickController DogIconClick;
        [Space]
        public GameObject SkipByCoinsButtonGo;
        public Button SkipByCoinsButton;
        public CustomText SkipByCoinsAmountLabel;
        public AdsButtonContainer SkipByAdsButtonContainer;
        [Space]
        [SerializeField]
        private CustomText _titleText;
        [SerializeField]
        private CustomText _chargeButtonText;
        [SerializeField]
        private CustomText _energyText;
        [SerializeField]
        private Image _energyBar;
        [SerializeField]
        private CustomText _chargeTimeText;
        [SerializeField]
        private GameObject _chargeProgressGO;
        [SerializeField]
        private StateElementBase _dogCellState;
        [SerializeField]
        private CustomText _statusText;
        [SerializeField]
        private List<Animation> _chargeAnimations;
        [SerializeField]
        private List<Image> _chargeAnimationItems;
        [SerializeField]
        private Color _chargeAnimationItemDefaultColor;

        // PORTED_RVA: 0x4e98ed4
        public void SetTitle(string text)
        {
            _titleText.text = text;
        }

        // PORTED_RVA: 0x4e99ec0
        public void SetChargeButtonText(string text)
        {
            _chargeButtonText.text = text;
        }

        // PORTED_RVA: 0x4e99efc
        public void SetEnergy(float amount, float maxAmount)
        {
            _energyText.text = string.Format("{0} / {1}", Mathf.Max(0, (int)amount), (int)maxAmount);
            _energyBar.fillAmount = maxAmount > 0f ? Mathf.Clamp01(amount / maxAmount) : 0f;
        }

        // PORTED_RVA: 0x4e9a4e0
        public void SetChargeTime(string text)
        {
            _chargeTimeText.text = text;
        }

        // PORTED_RVA: 0x4e9a008
        public void SetChargingActive(bool isCharging)
        {
            _chargeProgressGO.SetActive(isCharging);
        }

        // PORTED_RVA: 0x4e99ed8
        public void SetDogPresent(bool present)
        {
            _dogCellState.State = present ? 1 : 0;
        }

        // PORTED_RVA: 0x4e9a4f8
        public void SetStatusText(string text)
        {
            _statusText.text = text;
        }

        // PORTED_RVA: 0x4e9a024
        public void SetChargeAnimation(bool isCharging)
        {
            foreach (Animation anim in _chargeAnimations)
            {
                if (anim.isPlaying != isCharging)
                {
                    if (isCharging)
                    {
                        anim.Play();
                    }
                    else
                    {
                        anim.Stop();
                    }
                }
            }

            if (!isCharging)
            {
                foreach (Image item in _chargeAnimationItems)
                {
                    item.color = _chargeAnimationItemDefaultColor;
                }
            }
        }

        // PORTED_RVA: 0x4e9ac4c
        public RobodogChargeStationDialogContainer()
        {
        }
    }
}
