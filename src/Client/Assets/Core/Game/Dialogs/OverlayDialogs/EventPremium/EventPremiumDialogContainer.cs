// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.EventPremiumDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium.Animations;
using Assets.Core.Game.Shop.Containers.Packs.Dialogs;
using Assets.Core.Game.Shop.Containers.Packs.Logic;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.EventPremium
{
    public sealed class EventPremiumDialogContainer : ShopPackDialogContainer, IShopLogicContainer, IShopPackPriceTsContainer, IShopPackProfitTsContainer, IShopPackVipPointsLogicContainer, IShopPackExpiringContainer
    {
        [SerializeField]
        private CustomText _title;

        [SerializeField]
        private CustomText _description;

        [Space]
        [SerializeField]
        private EventPremiumCardContainer _silverCard;

        [SerializeField]
        private EventPremiumCardContainer _goldCard;

        [SerializeField]
        private StateElementBase _cardsVisibilityState;

        [SerializeField]
        private Button _backgroundButton;

        [SerializeField]
        private AnimationGroupInfo _showingAnimationGroupInfo;

        [SerializeField]
        private AnimationGroupInfo _hidingAnimationGroupInfo;

        public EventPremiumCardContainer SilverCard
        {
            // PORTED_RVA: 0x4f910a8
            get => _silverCard;
        }

        public EventPremiumCardContainer GoldCard
        {
            // PORTED_RVA: 0x4f910b0
            get => _goldCard;
        }

        // PORTED_RVA: 0x4f90c04
        public void SetTitle(string titleTerm, string descriptionTerm)
        {
            _title.SetText(LocalizationManager.GetTermTranslation(titleTerm));
            _description.SetText(LocalizationManager.GetTermTranslation(descriptionTerm));
        }

        // PORTED_RVA: 0x4f90d48
        public void SetCardsVisibilityState(CardsVisibilityState state)
        {
            _cardsVisibilityState.State = (int)state;
            if (state == CardsVisibilityState.Both)
            {
                _silverCard.LayoutElement.ignoreLayout = true;
                _goldCard.LayoutElement.ignoreLayout = true;
            }
        }

        // PORTED_RVA: 0x4f90ecc
        public Coroutine StartDialogShowingAnimation()
        {
            return StartCoroutine(ShowingAnimationCoroutine(false));
        }

        // PORTED_RVA: 0x4f90f2c
        public Coroutine StartDialogHidingAnimation()
        {
            return StartCoroutine(ShowingAnimationCoroutine(true));
        }

        // PORTED_RVA: 0x4f910b8
        private IEnumerator ShowingAnimationCoroutine(bool inverse)
        {
            _backgroundButton.interactable = false;
            AnimationGroupInfo animationGroup = inverse ? _hidingAnimationGroupInfo : _showingAnimationGroupInfo;
            float length = animationGroup.Length;
            animationGroup.Play();
            yield return new WaitForSeconds(length);
            _silverCard.LayoutElement.ignoreLayout = false;
            _goldCard.LayoutElement.ignoreLayout = false;
            _backgroundButton.interactable = true;
        }

        // PORTED_RVA: 0x4f91160
        public void SetPrice(string price, string oldPrice = default, string icon = default)
        {
        }

        // PORTED_RVA: 0x4f91164
        public void SetProfit(string profit)
        {
        }

        // PORTED_RVA: 0x4f91168
        public void HideProfit()
        {
        }

        // PORTED_RVA: 0x4f9116c
        public void SetTimerState(bool state)
        {
        }

        // PORTED_RVA: 0x4f91170
        public void SetTime(double time)
        {
        }

        // PORTED_RVA: 0x4f91174
        public void SetExpiredState()
        {
        }

        // PORTED_RVA: 0x4f91178
        public EventPremiumDialogContainer()
        {
        }
    }
}
