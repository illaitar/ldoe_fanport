// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DogDragAndDropCellController
using Assets.Core.Game.Dialogs.Inventory.Containers;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class DogDragAndDropCellController : DragAndDropCellController
    {
        // PORTED_RVA: 0x50373b0
        public override void Init(InventoryCellContainer targetContainer)
        {
            base.Init(targetContainer);
            Container.Gender.sprite = targetContainer.Gender.sprite;
            Container.GenderTransform.anchoredPosition = targetContainer.GenderTransform.anchoredPosition - Vector2.one * 15f;
            Container.Gender.enabled = targetContainer.enabled;
        }

        // PORTED_RVA: 0x50375a0
        public DogDragAndDropCellController()
        {
        }
    }
}
