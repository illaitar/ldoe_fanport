// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.BuyItems.BuyItemsDialogItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.OverlayDialogs.BuyItems.Descriptions;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Extensions;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.BuyItems
{
    public class BuyItemsDialogItem : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [Space]
        public GameObject Root;

        [Space]
        public StateGroup SelectionGroup;

        [Space]
        public Image Icon;
        public Image CurrencyIcon;

        [Space]
        public CustomText CurrencyLabel;

        [Space]
        public StateElementBase EnabledState;
        public Localize LockLabel;

        private GameManager _manager;
        private Selection<BuyItemsDialogItem> _selection;

        // PORTED_RVA: 0x4fa4968
        // PORTED_RVA: 0x4fa4970
        public BuyItemsDialogItemDescription Description { get; protected set; }

        // PORTED_RVA: 0x4fa3a40
        public void Init(GameManager manager, Selection<BuyItemsDialogItem> selection, BuyItemsDialogItemDescription itemDescription)
        {
            _manager = manager;
            _selection = selection;
            Description = itemDescription;
            Root.SetSafeActive(true);
            Icon.sprite = _manager.LoadManager.GetSprite(_manager.References.InventoryStackViews[Description.StackId].Sprite);
            CurrencyIcon.sprite = _manager.LoadManager.GetSprite(_manager.References.ResourceViewDescriptions[Description.ResourceId].IconSmall);
            CurrencyLabel.text = Description.PriceLabel;
            LockLabel.SetTerm(Description.LockTerm);
            EnabledState.State = Description.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments) ? 0 : 1;
            _selection.Selected += SelectionOnSelected;
            CallInited();
        }

        // PORTED_RVA: 0x4fa4978
        private void SelectionOnSelected(Selection<BuyItemsDialogItem> self, BuyItemsDialogItem oldItem, BuyItemsDialogItem newItem)
        {
            SelectionGroup.State = newItem == this ? 1 : 0;
        }

        // PORTED_RVA: 0x4fa4a00
        public void OnPointerDown(PointerEventData eventData)
        {
            if (Description.Requirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                _selection.Item = this;
            }

            RectTransform rectTransform = (RectTransform)CachedTransform;
            _manager.ModelView.TooltipModelView.ShowSimpleStackTooltip(
                Description.StackId,
                rectTransform.position,
                Vector3.up * rectTransform.rect.height * 0.5f);
        }

        // PORTED_RVA: 0x4fa4c40
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x4fa4c6c
        public override void Dispose()
        {
            Root.SetSafeActive(false);
            if (InitedController)
            {
                CallDisposed();
                if (_selection != null)
                {
                    _selection.Selected -= SelectionOnSelected;
                }
            }
        }

        // PORTED_RVA: 0x4fa4d34
        public BuyItemsDialogItem()
        {
        }
    }
}
