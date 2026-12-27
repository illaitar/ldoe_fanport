using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using UnityEngine;
using Extensions;

namespace Assets.Core.UI.Common.PriceView
{
    public sealed class SyncPriceButtonController : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly IPriceView _view;
        private readonly ISyncPriceButtonProvider _provider;
        private readonly ISyncPriceAction _syncPriceAction;

        // PORTED_RVA: 0x53ebd5c
        public SyncPriceButtonController(GameManager manager, IPriceView view, ISyncPriceButtonProvider provider)
        {
            _manager = manager;
            _view = view;
            _provider = provider;
            _syncPriceAction = manager.References.SyncActions[provider.SyncPriceActionId];
        }

        // PORTED_RVA: 0x53ebe98
        protected override void OnActivate()
        {
            InitView();
            _manager.ModelView.SecondsRate.OnTick += UpdateBuyButton;
            _view.BuyButton.onClick.AddListener(OnBuyButtonClicked);
        }

        // PORTED_RVA: 0x53ec00c
        private void InitView()
        {
            double amount = _syncPriceAction.SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments);
            Sprite icon = _provider.ShowIcon
                ? _manager.LoadManager.GetSprite(_syncPriceAction.GetResourceIcon(_manager.References))
                : null;
            string caption = _provider.CaptionTerm.GetLabel(_manager.Player, _manager.EntityContext.Arguments);
            _view.Draw((int)amount, icon, _provider.TitleTerm, caption);
            UpdateBuyButton();
        }

        // PORTED_RVA: 0x53ec4d0
        private void UpdateBuyButton()
        {
            bool visible = _provider.VisibilityRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            _view.GameObject.SetSafeActive(visible);
            if (!visible)
            {
                return;
            }
            bool canBuy = _syncPriceAction.CheckRequirement(_manager.Player);
            _view.BuyButton.interactable = canBuy;
            _view.SetCaptionActive(!canBuy);
        }

        // PORTED_RVA: 0x53ec854
        // PORTED_RVA: 0x53eca68
        // PORTED_RVA: 0x53ed1f4
        private async void OnBuyButtonClicked()
        {
            if (!_syncPriceAction.CheckPrice(_manager.Player))
            {
                _manager.SoundManager.PlaySound("sounds_interface_main_click");
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog(
                    "shop",
                    new Dictionary<string, object> { { "category", "money" } });
                return;
            }
            if (!_syncPriceAction.CheckRequirement(_manager.Player))
            {
                return;
            }
            _view.BuyButton.interactable = false;
            await _syncPriceAction.MakeAsync(_syncPriceAction.Id, _manager.Player);
            if (_inited)
            {
                UpdateBuyButton();
            }
        }

        // PORTED_RVA: 0x53ec8fc
        protected override void OnDeactivate()
        {
            _manager.ModelView.SecondsRate.OnTick -= UpdateBuyButton;
            _view.BuyButton.onClick.RemoveListener(OnBuyButtonClicked);
        }
    }
}
