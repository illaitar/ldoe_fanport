// PORTED_CLASS: Assets.Core.Game.Dialogs.Companions.CompanionStaminaController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Manager;
using Assets.Core.Models.Companions;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Common.ReactCore;
using I2.Loc;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Companions
{
    internal sealed class CompanionStaminaController : IController
    {
        private const string ClickSound = "sounds_interface_main_click";
        private const string RestoreAnalyticsPlace = "companion_energy";
        private const string MaxTerm = "ui_mercenary_dialog_max_badge";
        private const string CoinsShopCategory = "money";
        private readonly GameManager _manager;
        private readonly CompanionDialogModel _model;
        private readonly CompanionStaminaPanelContainer _view;
        private readonly CompanionCurrencyContainer _currency;
        private readonly CompanionCurrencyContainer _coins;
        private readonly VisualElement _restoreAmount;
        private readonly Label _restoreAmountValue;
        private readonly List<CompanionPriceItem> _priceItems = new List<CompanionPriceItem>();
        private readonly CompanionTooltipController _currencyTooltip;
        private string _priceIcon;
        private StyleBackground _priceBackground;

        // PORTED_RVA: 0x5304be8
        public CompanionStaminaController(GameManager manager, CompanionDialogModel model, CompanionDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view.Stamina;
            _currency = view.RestoreCurrency;
            _coins = view.CoinCurrency;
            _restoreAmount = view.RestoreAmount;
            _restoreAmountValue = view.RestoreAmountValue;
            _currencyTooltip = new CompanionTooltipController(manager, _currency, GetCurrencyText);
        }

        // PORTED_RVA: 0x53118e4
        public void Activate()
        {
            _priceIcon = null;
            _view.RestoreButton.clicked += OnRestoreClicked;
            _model.Changed.OnCall += Draw;
            _currencyTooltip.Activate();
            Draw();
        }

        // PORTED_RVA: 0x5312250
        public void Deactivate()
        {
            _view.RestoreButton.clicked -= OnRestoreClicked;
            _model.Changed.OnCall -= Draw;
            _currencyTooltip.Deactivate();
        }

        // PORTED_RVA: 0x5312344
        private void OnRestoreClicked()
        {
            _manager.SoundManager.PlaySound(ClickSound);
            CompanionService companions = _model.Companions;
            string companionId = _model.CompanionId;
            if (!companions.TryGetStaminaRestoreAction(companionId, out ISyncPriceAction action))
            {
                companions.RestoreWithItem(companionId);
                return;
            }

            if (!companions.IsRestoreWithActionAvailable(companionId))
            {
                return;
            }

            if (!action.Check(_manager.Player))
            {
                OpenCoinsShop();
                return;
            }

            if (companions.RestoreWithAction(companionId, RestoreAnalyticsPlace, CryptoManager.SetForcedSave, _model.Changed.Call))
            {
                Draw();
            }
        }

        // PORTED_RVA: 0x5312560
        private void OpenCoinsShop()
        {
            _model.Hide();
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", new Dictionary<string, object>
            {
                { "category", CoinsShopCategory }
            });
        }

        // PORTED_RVA: 0x53119f4
        private void Draw()
        {
            CompanionService companions = _model.Companions;
            if (!companions.TryGetDescription(_model.CompanionId, out CompanionDescription description))
            {
                return;
            }

            string companionId = description.Id;
            double stamina = companions.GetStamina(companionId);
            double maxStamina = companions.GetMaxStamina(companionId);
            int current = Mathf.FloorToInt((float)stamina);
            int max = Mathf.FloorToInt((float)maxStamina);
            UiToolkitViewUtils.SetText(_view.Value, string.Format("{0}/{1}", current, max));

            bool isUnlocked = companions.IsUnlocked(companionId);
            _view.EnableInClassList("merc-stamina--empty", isUnlocked && current < 1);
            float percent = maxStamina > 0.0 ? (float)(stamina / maxStamina) * 100f : 0f;
            _view.Fill.style.width = Length.Percent(percent);
            UiToolkitViewUtils.SetDisplayed(_view.RestoreHolder, companions.IsUnlocked(companionId));

            bool hasAction = companions.TryGetStaminaRestoreAction(companionId, out ISyncPriceAction action);
            bool isEnabled = hasAction ? companions.IsRestoreWithActionAvailable(companionId) : companions.CanRestoreWithItem(companionId);
            _view.RestoreButton.SetEnabled(isEnabled);
            bool isNotFull = stamina < maxStamina;
            _view.RestoreButton.EnableInClassList("merc-button--monetization", isNotFull);
            _view.RestoreButton.EnableInClassList("merc-button--inactive", !isNotFull);

            double missing = companions.GetMissingStamina(companionId);
            int restoreAmount;
            if (hasAction)
            {
                if (missing <= 0.0)
                {
                    missing = maxStamina;
                }

                restoreAmount = Mathf.CeilToInt((float)missing);
            }
            else
            {
                double statAmount = companions.GetLevelStat(companionId, "stamina_restore_amount");
                restoreAmount = Mathf.FloorToInt((float)statAmount);
            }

            UiToolkitViewUtils.SetDisplayed(_restoreAmount, restoreAmount > 0 && isNotFull);
            UiToolkitViewUtils.SetText(_restoreAmountValue, "+" + restoreAmount.ToString(CultureInfo.InvariantCulture));

            long coins = _manager.Player.Context.SyncModels.UserModel.Resources["coins"].Amount;
            UiToolkitViewUtils.SetText(_coins.Count, coins.ToString(CultureInfo.InvariantCulture));

            _priceItems.Clear();
            CompanionPriceItem.Collect(_manager, description.StaminaRestorePrice, _priceItems);
            DrawPrice(hasAction ? action : null, !isNotFull);
        }

        // PORTED_RVA: 0x5312674
        private void DrawPrice(ISyncPriceAction action, bool isFull)
        {
            bool hasItem = _priceItems.Count > 0;
            bool hasPrice = hasItem || action != null;
            UiToolkitViewUtils.SetDisplayed(_currency, hasItem);
            UiToolkitViewUtils.SetDisplayed(_view.Cost, hasPrice || isFull);
            UiToolkitViewUtils.SetDisplayed(_view.CostIcon, hasPrice && !isFull);

            if (hasItem)
            {
                CompanionPriceItem item = _priceItems[0];
                int amount = Mathf.FloorToInt((float)item.Amount);
                string amountText = amount.ToString(CultureInfo.InvariantCulture);
                if (amount < 1)
                {
                    amountText = "<color=#FF6666>" + amountText + "</color>";
                }

                UiToolkitViewUtils.SetText(_currency.Count, amountText);
                DrawPriceIcon(item.Icon);
            }

            if (isFull)
            {
                UiToolkitViewUtils.SetText(_view.Cost, LocalizationManager.GetTermTranslation(MaxTerm, true).ToUpperInvariant());
                return;
            }

            if (!hasPrice)
            {
                return;
            }

            int cost = action != null
                ? (int)action.SyncPrice.GetAmount(_manager.Player)
                : _priceItems[0].Required;
            UiToolkitViewUtils.SetText(_view.Cost, cost.ToString(CultureInfo.InvariantCulture));
            _view.CostIcon.EnableInClassList("merc-button__cost-icon--coins", action != null);
            _view.CostIcon.style.backgroundImage = action != null ? StyleKeyword.Null : _priceBackground;
        }

        // PORTED_RVA: 0x5312d48
        private (string, string) GetCurrencyText()
        {
            if (_priceItems.Count == 0)
            {
                return (string.Empty, string.Empty);
            }

            CompanionPriceItem item = _priceItems[0];
            return (
                LocalizationManager.GetTermTranslation(item.Name, true),
                LocalizationManager.GetTermTranslation(item.Description, true)
            );
        }

        // PORTED_RVA: 0x5312bcc
        private void DrawPriceIcon(string icon)
        {
            if (_priceIcon == icon)
            {
                return;
            }

            _priceIcon = icon;
            _priceBackground = new StyleBackground(Background.FromSprite(_manager.LoadManager.GetSprite(icon)));
            _currency.Icon.style.backgroundImage = _priceBackground;
        }
    }
}
