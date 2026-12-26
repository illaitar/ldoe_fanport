// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Trader.TraderInfoController
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.Trader
{
    public class TraderInfoController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        public TraderInfoContainer Container;
        private GameManager _manager;
        private InventoryViewModel _inventoryViewModel;
        private string _text;
        private string _caption;
        private bool _hasView;
        private InventoryStackView _inventoryStackView;

        // PORTED_RVA: 0x508b3e8
        public void Init(GameManager manager, InventoryViewModel inventoryViewModel, InventoryStackView view)
        {
            _manager = manager;
            _inventoryViewModel = inventoryViewModel;
            Container.SlotIcon.enabled = true;
            SetAmount(string.Empty);
            _inventoryStackView = view;
            _hasView = _inventoryStackView != null;
            if (!_hasView)
            {
                if (Container.SlotIcon != null)
                {
                    Container.SlotIcon.enabled = false;
                }
                Container.CanvasGroup.blocksRaycasts = false;
                return;
            }
            _caption = _inventoryStackView.Name;
            _text = _inventoryStackView.Description;
            if (Container.SlotIcon != null)
            {
                Container.SlotIcon.sprite = _manager.LoadManager.GetSprite(_inventoryStackView.Sprite);
                Container.SlotIcon.SetNativeSize();
            }
        }

        // PORTED_RVA: 0x508b60c
        public void SetAmount(string str)
        {
            if (Container.Amountlabel != null)
            {
                Container.Amountlabel.text = str;
            }
        }

        // PORTED_RVA: 0x508b6a8
        public void SetActive(bool state)
        {
            if (Container.SlotIcon != null)
            {
                Container.SlotIcon.enabled = _hasView && state;
            }
            if (Container.Amountlabel != null)
            {
                Container.Amountlabel.enabled = _hasView || !state;
            }
            if (Container.Unknownlabel != null)
            {
                Container.Unknownlabel.enabled = !_hasView && state;
            }
            Container.CanvasGroup.blocksRaycasts = _hasView && state;
        }

        // PORTED_RVA: 0x50949ac
        public void OnPointerDown(PointerEventData eventData)
        {
            if (!_hasView)
            {
                return;
            }
            _manager.ModelView.TooltipModelView.ShowTooltip(_caption, _text, Container.RootTransform.position, new Vector3(0f, 60f, 0f));
        }

        // PORTED_RVA: 0x5094a1c
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x5094a48
        public override void Dispose()
        {
            _inventoryViewModel = null;
        }

        // PORTED_RVA: 0x5094a54
        public TraderInfoController()
        {
        }
    }
}
