// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionPartyButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Game.Shop.Controllers;
using Assets.Core.Manager;
using Assets.Core.Models.Companions;
using Assets.Core.Models.Actions;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Shop.ShopRedirect;
using Common.ReactCore;
using UnityEngine;
using UnityEngine.UIElements;
using Utils;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionPartyButtonController : IController
    {
        private const string ClickSound = "sounds_interface_main_click";
        private const string TakeTerm = "ui_mercenary_dialog_take_btn";
        private const string ReleaseTerm = "ui_mercenary_dialog_release_btn";
        private const string BuyTerm = "ui_buy_button";
        private readonly GameManager _manager;
        private readonly CompanionDialogModel _model;
        private readonly CompanionDialogContainer _view;
        private readonly List<CompanionPriceItem> _priceItems = new List<CompanionPriceItem>();

        // PORTED_RVA: 0x5305204
        public CompanionPartyButtonController(GameManager manager, CompanionDialogModel model, CompanionDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x53088c0
        public void Activate()
        {
            UiToolkitViewUtils.SetDisplayed(_view.PartyHolder, !_model.IsSingle);
            _view.PartyButton.clicked += OnClicked;
            _model.Changed.OnCall += Draw;
            Draw();
        }

        // PORTED_RVA: 0x5308c34
        public void Deactivate()
        {
            _view.PartyButton.clicked -= OnClicked;
            _model.Changed.OnCall -= Draw;
        }

        // PORTED_RVA: 0x5308d24
        private void OnClicked()
        {
            _manager.SoundManager.PlaySound(ClickSound);
            CompanionService companions = _model.Companions;
            string companionId = _model.CompanionId;
            if (companions.GetPendingCampPurchase(companionId) != null)
            {
                if (!companions.CanPurchaseCamp(companionId))
                {
                    OpenShop();
                    return;
                }

                if (companions.PurchaseCamp(companionId))
                {
                    ShowPurchaseResult();
                }

                return;
            }

            if (companions.IsInParty(companionId))
            {
                companions.Release(companionId);
            }
            else
            {
                companions.TakeToParty(companionId);
            }
        }

        // PORTED_RVA: 0x5308e68
        private void OpenShop()
        {
            ShopRedirectDescription redirect = _model.TryGetCompanion(out _, out CompanionViewDescription view)
                ? view.UpgradeShopRedirect
                : ShopRedirectDescription.Empty;
            _model.Hide();
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", redirect.GetShopDialogParams());
        }

        // PORTED_RVA: 0x5308f6c
        private void ShowPurchaseResult()
        {
            ShopResultDialogController dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ShopResultDialogController>("shop_result");
            dialog.SetText("ui_store_result_header", "ui_store_result_description");
            dialog.Show();
        }

        // PORTED_RVA: 0x53089e0
        private void Draw()
        {
            CompanionService companions = _model.Companions;
            string companionId = _model.CompanionId;
            IActionDescription pendingCamp = companions.GetPendingCampPurchase(companionId);
            if (pendingCamp != null)
            {
                DrawPrice(pendingCamp.Price);
                DrawRest(false, 0.0);
                DrawRelease(false);
                _view.PartyButton.SetEnabled(true);
                _view.PartyButtonText.Term = BuyTerm;
                return;
            }

            DrawPrice(null);
            bool inParty = companions.IsInParty(companionId);
            bool isResting = !inParty && companions.GetAvailability(companionId) == CompanionAvailability.Resting;
            DrawRest(isResting, companions.GetSecondsToFullStamina(companionId));
            _view.PartyButton.SetEnabled(inParty ? companions.CanRelease(companionId) : companions.CanTake(companionId));
            _view.PartyButtonText.Term = inParty ? ReleaseTerm : TakeTerm;
            DrawRelease(inParty);
        }

        // PORTED_RVA: 0x53093c0
        private void DrawRelease(bool inParty)
        {
            _view.PartyButton.EnableInClassList("merc-button--release", inParty);
        }

        // PORTED_RVA: 0x53092c8
        private void DrawRest(bool isResting, double secondsToFullStamina)
        {
            _view.PartyHolder.EnableInClassList("merc-party--rest", isResting);
            UiToolkitViewUtils.SetDisplayed(_view.RestTimer, secondsToFullStamina > 0.0);
            if (secondsToFullStamina > 0.0)
            {
                UiToolkitViewUtils.SetText(_view.RestTimerValue, TextHelper.ParsTimeWithoutSeconds(secondsToFullStamina));
            }
        }

        // PORTED_RVA: 0x5309038
        private void DrawPrice(IPrice price)
        {
            _priceItems.Clear();
            if (price != null)
            {
                CompanionPriceItem.Collect(_manager, price, _priceItems);
            }

            bool hasPrice = _priceItems.Count > 0;
            UiToolkitViewUtils.SetDisplayed(_view.PartyButtonCost, hasPrice);
            UiToolkitViewUtils.SetDisplayed(_view.PartyButtonCostIcon, hasPrice);
            if (!hasPrice)
            {
                return;
            }

            CompanionPriceItem item = _priceItems[0];
            UiToolkitViewUtils.SetText(_view.PartyButtonCost, item.Required.ToString(CultureInfo.InvariantCulture));
            _view.PartyButtonCostIcon.style.backgroundImage = new StyleBackground(Background.FromSprite(_manager.LoadManager.GetSprite(item.Icon)));
        }
    }
}
