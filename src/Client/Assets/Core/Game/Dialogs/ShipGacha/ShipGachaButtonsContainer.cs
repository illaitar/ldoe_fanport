// PORTED_CLASS: Assets.Core.Game.Dialogs.ShipGacha.ShipGachaButtonsContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.ShipGacha
{
    public class ShipGachaButtonsContainer : MonoBehaviour
    {
        public Button OpenButton;
        public Button NextButton;
        public Button BuyButton;

        [Space]
        [SerializeField]
        private StateGroup _buttonsStateGroup;
        [SerializeField]
        private CustomText _openButtonContainersCount;
        [SerializeField]
        private CustomText _openButtonCoinsCount;

        [Space]
        [SerializeField]
        private CustomText _itemsSendText;
        [SerializeField]
        private AlphaAnimation _itemsSendTextAnimation;

        // PORTED_RVA: 0x4e28364
        public void SetButtonsPanelState(ButtonsPanelState state)
        {
            _buttonsStateGroup.State = (int)state;
        }

        // PORTED_RVA: 0x4e28384
        public void FillBuyGachasButtonLabels(double coinsAmount, double gachasAmount)
        {
            _openButtonCoinsCount.text = ((int)coinsAmount).ToString();
            _openButtonContainersCount.text = ((int)gachasAmount).ToString();
        }

        // PORTED_RVA: 0x4e28428
        public void ShowItemsSendMessage()
        {
            _itemsSendText.enabled = true;
            _itemsSendTextAnimation.Play();
        }

        // PORTED_RVA: 0x4e28464
        public void HideItemsSendMessage()
        {
            _itemsSendTextAnimation.StopAndReset();
            _itemsSendTextAnimation.PlayInvert();
        }

        // PORTED_RVA: 0x4e284a0
        public void ResetItemsSendMessage()
        {
            _itemsSendText.enabled = false;
            _itemsSendTextAnimation.StopAndReset();
        }

        // PORTED_RVA: 0x4e284d4
        public ShipGachaButtonsContainer()
        {
        }
    }
}
