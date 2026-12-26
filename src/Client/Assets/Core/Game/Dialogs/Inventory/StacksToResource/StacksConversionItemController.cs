// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StacksToResource.StacksConversionItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack.View;
using Extensions;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory.StacksToResource
{
    public class StacksConversionItemController : ControllerBase, IPointerUpHandler, IEventSystemHandler, IPointerDownHandler
    {
        public StacksConversionItemContainer Container;
        private string _stackId;
        private GameManager _manager;

        // PORTED_RVA: 0x50990c4
        public void Init(GameManager manager, string stackId, int amount)
        {
            _manager = manager;
            _stackId = stackId;
            InventoryStackView stackView = _manager.References.InventoryStackViews[_stackId];
            Container.Icon.sprite = _manager.LoadManager.GetSprite(stackView.Sprite);
            Container.Icon.SetNativeSize();
            Container.Count.text = "+" + amount.ToString();
            Container.Root.SetSafeActive(true);
        }

        // PORTED_RVA: 0x5099238
        public void OnPointerDown(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.ShowSimpleStackTooltip(
                _stackId,
                Container.RootTransform.position,
                Vector3.up * (Container.RootTransform.rect.height * 0.5f));
        }

        // PORTED_RVA: 0x5099348
        public void OnPointerUp(PointerEventData eventData)
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }

        // PORTED_RVA: 0x5099374
        public void Hide()
        {
            if (Container.Root.activeSelf)
            {
                Container.Root.SetActive(false);
            }
        }

        // PORTED_RVA: 0x5099394
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x5099398
        public StacksConversionItemController()
        {
        }
    }
}
