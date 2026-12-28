// PORTED_CLASS: Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics.InboxItemLogic`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Dialogs.Store.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.Content;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Shop.ShopInboxItem;
using Extensions;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Shop.Controllers.InboxItems.InboxItemsLogics
{
    public abstract class InboxItemLogic<TInboxItem> : IInboxItemLogic where TInboxItem : IShopInboxItem
    {
        protected readonly GameManager _gameManager;
        protected readonly TInboxItem _inboxItem;
        protected readonly InboxItemContainer _itemContainer;

        // PORTED_RVA: 0x6ca4c38
        protected InboxItemLogic(GameManager gameManager, TInboxItem inboxItem, InboxItemContainer itemContainer)
        {
            _gameManager = gameManager;
            _inboxItem = inboxItem;
            _itemContainer = itemContainer;
        }

        // PORTED_RVA: 0x6ca4c98
        public void Draw()
        {
            ResetCatsRankView();
            string amountText = _inboxItem.Count > _inboxItem.GroupDescription.MaxAmount
                ? string.Format("x{0}+", _inboxItem.GroupDescription.MaxAmount)
                : "x" + _inboxItem.Count;
            _itemContainer.AmountLabel.text = amountText;

            if (!_inboxItem.IsExpirable(_gameManager.Player))
            {
                _itemContainer.TimeLabel.gameObject.SetActive(false);
            }
            else
            {
                double timeLeft = Math.Max(_inboxItem.GetExpiringTs(_gameManager.Player) - _gameManager.TsNow.Now, 0d);
                _itemContainer.TimeLabel.text = TextHelper.ParsTime(timeLeft);
                _itemContainer.TimeLabel.gameObject.SetActive(timeLeft > 0d);
            }

            SetElementalModifier();
            OnDraw();
        }

        // PORTED_RVA: 0x6ca51d0
        public void OpenDialog()
        {
            if (Check())
            {
                _gameManager.SoundManager.PlaySound("sounds_other_take_loot");
                OnOpenDialog();
                return;
            }

            ContentView contentView = _gameManager.References.ContentViews["inbox_item"];
            ShowMessageNotifyDialog notifyDialog = _gameManager.ModelView.DialogsModel.OverlayDialogs.Get<ShowMessageNotifyDialog>("show_message_notify");
            string header = LocalizationManager.GetTermTranslation(contentView.ParamsNode.GetString("not_accessible_dialog_header", string.Empty));
            string body = LocalizationManager.GetTermTranslation(contentView.ParamsNode.GetString("not_accessible_dialog_body", string.Empty));
            notifyDialog.SetText(header, body);
            notifyDialog.Show();
        }

        // PORTED_RVA: 0x6ca5428
        public virtual void UpdateStatus()
        {
        }

        // PORTED_RVA: 0x6ca542c
        protected virtual bool Check()
        {
            return !_gameManager.Player.BoolFlags["is_sync"].IsActive;
        }

        // PORTED_RVA: 0x6ca558c
        private void SetElementalModifier()
        {
            GetElementalTypeViewDescription().Draw(_itemContainer, _gameManager.LoadManager.GetSprite);
        }

        // PORTED_RVA: 0x6ca56a4
        private void ResetCatsRankView()
        {
            if (_itemContainer.CatsRank != null)
            {
                _itemContainer.CatsRank.gameObject.SetActive(false);
            }
        }

        protected abstract void OnDraw();

        protected abstract IElementalAttackViewDescription GetElementalTypeViewDescription();

        protected abstract void OnOpenDialog();

        // PORTED_RVA: 0x6ca5748
        public virtual void Dispose()
        {
        }
    }
}
