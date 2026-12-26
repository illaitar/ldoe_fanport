// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall.ReputationLastCallDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Globalization;
using Assets.ContentAddressable.Atlases.UI;
using Assets.Core.Game.Shop.Containers.Packs.Logic;
using Assets.Core.Game.UI.State;
using Extensions;
using Framework.Legacy.Core.Either;
using I2.Loc;
using Models.Unit;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.Reputation.LastCall
{
    public sealed class ReputationLastCallDialogContainer : MonoBehaviour, IShopLogicContainer
    {
        [SerializeField]
        private StateElementBase _stepLayoutState;
        [SerializeField]
        private CustomText _title;
        [SerializeField]
        private CustomText _description;
        [SerializeField]
        private UIGradientImage _backgroundIcon;
        [SerializeField]
        private Button _closeButton;
        [SerializeField]
        private GameObject _reputationLevelRoot;
        [SerializeField]
        private CustomText _reputationLevelLabel;
        [SerializeField]
        private CustomText _reputationLevelAmount;
        [SerializeField]
        private CustomText _rewardsCountLabel;
        [SerializeField]
        private CustomText _rewardsCountAmount;
        [SerializeField]
        private Transform _rewardsRoot;
        [Space]
        [SerializeField]
        private GameObject _vipPointRoot;
        [SerializeField]
        private CustomText _vipPointsAmount;
        [SerializeField]
        private StateElementBase _getRewardsButtonSelectorState;
        [Space]
        [SerializeField]
        private CustomText _getRewardsButtonLabel;
        [SerializeField]
        private Button _getRewardsButton;
        [Space]
        [SerializeField]
        private CustomText _getRewardsBuyButtonLabel;
        [SerializeField]
        private Button _getRewardsBuyButton;
        [SerializeField]
        private CustomText _getRewardsBuyButtonPriceAmount;
        [SerializeField]
        private GameObject _getRewardsButtonCaptionRoot;
        [SerializeField]
        private CustomText _getRewardsButtonCaption;

        // PORTED_RVA: 0x4f65c98
        public Button CloseButton => _closeButton;

        // PORTED_RVA: 0x4f65ca0
        public Transform RewardsRoot => _rewardsRoot;

        // PORTED_RVA: 0x4f65ca8
        public Button GetRewardsButton => _getRewardsButton;

        // PORTED_RVA: 0x4f65cb0
        public Button GetRewardsBuyButton => _getRewardsBuyButton;

        // PORTED_RVA: 0x4f65870
        public void SetStepLayoutState(ReputationLastCallStepLayoutState state)
        {
            _stepLayoutState.State = (int)state;
        }

        // PORTED_RVA: 0x4f648f0
        public void SetTitle(string titleTerm, string descriptionTerm, Sprite backgroundIcon)
        {
            _title.text = LocalizationManager.GetTermTranslation(titleTerm);
            _description.text = LocalizationManager.GetTermTranslation(descriptionTerm);
            _backgroundIcon.Sprite = backgroundIcon;
        }

        // PORTED_RVA: 0x4f64c48
        public void SetReputationLevel(Nullable<ValueTuple<string, int>> reputationLevel)
        {
            _reputationLevelRoot.SetSafeActive(reputationLevel.HasValue);
            if (reputationLevel.HasValue)
            {
                _reputationLevelLabel.text = LocalizationManager.GetTermTranslation(reputationLevel.Value.Item1);
                _reputationLevelAmount.text = reputationLevel.Value.Item2.ToString(CultureInfo.InvariantCulture);
            }
        }

        // PORTED_RVA: 0x4f64dac
        public void SetRewardsCount(string labelTerm, int amount)
        {
            _rewardsCountLabel.text = LocalizationManager.GetTermTranslation(labelTerm);
            _rewardsCountAmount.text = amount.ToString(CultureInfo.InvariantCulture);
        }

        // PORTED_RVA: 0x4f64b98
        public void SetVipPoints(int amount)
        {
            _vipPointRoot.SetSafeActive(amount > 0);
            if (amount > 0)
            {
                _vipPointsAmount.text = amount.ToString(CultureInfo.InvariantCulture);
            }
        }

        // PORTED_RVA: 0x4f649f8
        public void SetGetRewardsButton(GetRewardsButtonState state, string labelTerm, string captionTerm)
        {
            _getRewardsButtonSelectorState.State = (int)state;
            _getRewardsButtonLabel.text = LocalizationManager.GetTermTranslation(labelTerm);
            _getRewardsBuyButtonLabel.text = LocalizationManager.GetTermTranslation(labelTerm);
            bool hasCaption = !string.IsNullOrEmpty(captionTerm);
            _getRewardsButtonCaptionRoot.SetSafeActive(hasCaption);
            if (hasCaption)
            {
                _getRewardsButtonCaption.text = LocalizationManager.GetTermTranslation(captionTerm);
            }
        }

        // PORTED_RVA: 0x4f65cb8
        public void SetGetRewardsBuyButtonPrice(IEither<Unit, string> price)
        {
            _getRewardsBuyButton.interactable = price.IsRight;
            if (price.IsRight)
            {
                _getRewardsBuyButtonPriceAmount.text = price.AsRight;
            }
        }

        // PORTED_RVA: 0x4f65e60
        void IShopLogicContainer.HideAllLogicsObjects()
        {
        }

        // PORTED_RVA: 0x4f65e64
        public ReputationLastCallDialogContainer()
        {
        }
    }
}
