// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Trader.JanitorInfoController
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Shop.RewardInfo.ShopInboxRewardInfoBuilders;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Assets.Core.Models.Trader.DynamicPriceItem;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.Trader
{
    public sealed class JanitorInfoController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        public JanitorInfoContainer Container;
        private GameManager _manager;
        private Selection<IInventoryItemOrder> _currentTraderItemOrder;
        private bool _hasView;
        private IInventoryItemOrder _item;
        private InventoryStackView _rewardView;

        public IInventoryItemOrder Item
        {
            // PORTED_RVA: 0x5094150
            get => _item;
        }

        // PORTED_RVA: 0x5094158
        public void Init(GameManager manager, Selection<IInventoryItemOrder> currentTraderItemOrder, IInventoryItemOrder item)
        {
            if (InitedController)
            {
                return;
            }
            _manager = manager;
            _currentTraderItemOrder = currentTraderItemOrder;
            _item = item;
            Container.SlotIcon.enabled = true;
            UpdateView(item);
            _currentTraderItemOrder.Selected += OnSomeItemSelected;
            CallInited();
        }

        // PORTED_RVA: 0x5094288
        public void UpdateView(IInventoryItemOrder reward)
        {
            _item = reward;
            _rewardView = _manager.References.InventoryStackViews[reward.ItemId];
            _hasView = _rewardView != null;
            if (!_hasView)
            {
                if (Container.SlotIcon != null)
                {
                    Container.SlotIcon.enabled = false;
                }
                Container.CanvasGroup.blocksRaycasts = false;
                if (Container.Amountlabel != null)
                {
                    Container.Amountlabel.text = string.Empty;
                }
                return;
            }
            SetAmount(reward.Amount);
            IElementalAttackViewDescription elementalAttackViewDescription = WeaponStackSlotsHelper.GetElementalAttackViewDescription(_manager.References, _rewardView.Id);
            elementalAttackViewDescription.Draw(Container, _manager.LoadManager.GetSprite);
            if (Container.SlotIcon != null)
            {
                Container.SlotIcon.sprite = _manager.LoadManager.GetSprite(_rewardView.Sprite);
            }
        }

        // PORTED_RVA: 0x5094634
        private void SetAmount(int amount)
        {
            if (Container.Amountlabel != null)
            {
                Container.Amountlabel.text = amount < 2 ? string.Empty : amount.ToString();
            }
        }

        // PORTED_RVA: 0x5094704
        public void SetActive(bool state)
        {
            Container.CanvasGroup.blocksRaycasts = state && _hasView;
            if (!state)
            {
                ResetBackground();
            }
        }

        // PORTED_RVA: 0x5094794
        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_hasView)
            {
                return;
            }
            _manager.ModelView.TooltipModelView.ShowTooltip(_rewardView.Name, _rewardView.Description, Container.RootTransform.position, new Vector3(0f, 60f, 0f));
            _currentTraderItemOrder.Item = _item;
        }

        // PORTED_RVA: 0x5094854
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x5094880
        private void OnSomeItemSelected(Selection<IInventoryItemOrder> self, IInventoryItemOrder olditem, IInventoryItemOrder newitem)
        {
            SetSelect(_item == newitem);
        }

        // PORTED_RVA: 0x5094760
        private void SetSelect(bool state)
        {
            Container.Background.sprite = state ? Container.SelectSprite : Container.ActiveSprite;
        }

        // PORTED_RVA: 0x50948b8
        public void SetMark(bool value)
        {
            Container.MarkState.State = value ? 1 : 0;
        }

        // PORTED_RVA: 0x5094890
        private void ResetBackground()
        {
            Container.Background.sprite = Container.ActiveSprite;
        }

        // PORTED_RVA: 0x50948e4
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            if (_currentTraderItemOrder != null)
            {
                _currentTraderItemOrder.Selected -= OnSomeItemSelected;
            }
            CallDisposed();
        }

        // PORTED_RVA: 0x509499c
        public JanitorInfoController()
        {
        }
    }
}
