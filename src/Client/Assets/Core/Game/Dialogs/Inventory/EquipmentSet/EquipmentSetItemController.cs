// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipmentSet.EquipmentSetItemController
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.EquipmentSet
{
    public class EquipmentSetItemController : ControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
    {
        [SerializeField]
        private EquipmentSetItemContainer _container;
        private GameManager _manager;
        private IInventoryStack _stack;

        // PORTED_RVA: 0x50e338c
        public void Init(GameManager manager, IInventoryStack stack)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            _stack = stack;
            UpdateView();
        }

        // PORTED_RVA: 0x50e3564
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            _manager.ModelView.TooltipModelView.HideTooltip();
            _stack = null;
        }

        // PORTED_RVA: 0x50e33e4
        private void UpdateView()
        {
            if (_stack == null)
            {
                _container.Root.SetSafeActive(false);
                return;
            }
            _container.Root.SetSafeActive(true);
            var stackView = _manager.References.InventoryStackViews[_stack.GetDescription().Id];
            _container.Image.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
        }

        // PORTED_RVA: 0x50e35bc
        public void OnPointerDown(PointerEventData eventData)
        {
            if (!InitedController || _stack == null)
            {
                return;
            }
            _manager.ModelView.TooltipModelView.ShowInventoryStackTooltip(_stack, _container.Transform.position, Vector3.zero, false);
        }

        // PORTED_RVA: 0x50e3698
        public void OnPointerUp(PointerEventData eventData)
        {
            if (!InitedController)
            {
                return;
            }
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x50e36d4
        public EquipmentSetItemController()
        {
        }
    }
}
