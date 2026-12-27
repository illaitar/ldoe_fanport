// PORTED_CLASS: Assets.Core.Game.Dialogs.DeliveryContracts.DeliveryContractPossibleRewardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.DeliveryContracts
{
    public class DeliveryContractPossibleRewardController : global::Assets.Core.Game.ControllerBase, global::UnityEngine.EventSystems.IPointerDownHandler, global::UnityEngine.EventSystems.IEventSystemHandler, global::UnityEngine.EventSystems.IPointerUpHandler
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.UI.Image Icon;
        [global::UnityEngine.SpaceAttribute]
        public global::Assets.Core.Game.UI.State.StateGroup RewardState;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.RectTransform Rect;
        [global::UnityEngine.SpaceAttribute]
        public global::TMPro.CustomText CountLabel;
        private string _stackId;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions.DeliveryContractPossibleRewardViewDescription _viewDescription;

        // PORTED_RVA: 0x51f8974
        public void Init(global::Assets.Core.Manager.GameManager manager, int state, string stackId, int amount)
        {
            _manager = manager;
            _stackId = stackId;
            RewardState.State = state;
            if (string.IsNullOrEmpty(_stackId))
            {
                CountLabel.enabled = false;
                return;
            }
            var stackView = _manager.References.InventoryStackViews[_stackId];
            Icon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
            CountLabel.enabled = amount > 1;
            CountLabel.text = amount.ToString();
        }

        // PORTED_RVA: 0x51f6cdc
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.DeliveryContracts.Descriptions.DeliveryContractPossibleRewardViewDescription viewDescription)
        {
            _manager = manager;
            _viewDescription = viewDescription;
            RewardState.State = _viewDescription.State;
            CountLabel.enabled = false;
            if (!string.IsNullOrEmpty(_viewDescription.Icon))
            {
                Icon.sprite = _manager.LoadManager.GetSprite(_viewDescription.Icon);
            }
        }

        // PORTED_RVA: 0x51fcb14
        public void OnPointerDown(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            global::UnityEngine.Vector3 offset = global::UnityEngine.Vector3.up * Rect.rect.height * 0.5f;
            if (!string.IsNullOrEmpty(_stackId))
            {
                var stackView = _manager.References.InventoryStackViews[_stackId];
                _manager.ModelView.TooltipModelView.ShowTooltip(stackView.Name, stackView.Description, Rect.position, offset);
            }
            else
            {
                _manager.ModelView.TooltipModelView.ShowTooltip(_viewDescription.Caption, _viewDescription.Description, Rect.position, offset);
            }
        }

        // PORTED_RVA: 0x51fccb0
        public void OnPointerUp(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x51fccdc
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x51fcce0
        public DeliveryContractPossibleRewardController() { }
    }
}
