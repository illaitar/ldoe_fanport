// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.RefillRewardCellController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class RefillRewardCellController : global::Assets.Core.Game.ControllerBase, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerUpHandler
    {
        public global::Assets.Core.Game.Dialogs.Inventory.RefillRewardCellContainer Container;
        private global::Assets.Core.Game.Dialogs.RefillRewardCellViewDescription _description;
        private global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController _inventoryUiController;
        private global::Assets.Core.Manager.GameManager _gameManager;

        // PORTED_RVA: 0x506de00
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.RefillRewardCellViewDescription description, global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController inventoryButtonsHandler)
        {
            _gameManager = manager;
            _inventoryUiController = inventoryButtonsHandler;
            _description = description;
            Container.Amount.text = _description.StackToResourceConvertion.ToString();
            Container.Amount.enabled = true;
            Container.Icon.sprite = manager.LoadManager.GetSprite(manager.References.InventoryStackViews[description.StackId].Sprite);
            Container.Icon.enabled = true;
            Container.Icon.SetNativeSize();
        }

        // PORTED_RVA: 0x506df94
        public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _gameManager.ModelView.TooltipModelView.ShowSimpleStackTooltip(_description.StackId, ((global::UnityEngine.RectTransform)Container.Root.transform).position, global::UnityEngine.Vector3.zero);
        }

        // PORTED_RVA: 0x506e058
        public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _gameManager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x506e084
        public override void Dispose()
        {
            Container.Icon.enabled = false;
            Container.Amount.enabled = false;
        }

        // PORTED_RVA: 0x506e0cc
        public RefillRewardCellController()
        {
        }
    }
}
