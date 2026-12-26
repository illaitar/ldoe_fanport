// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers.BaseBuilderController
using Assets.Core.Any;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.CategoryControllers
{
    public abstract class BaseBuilderController : BaseCoreController
    {
        protected readonly GameManager _manager;
        protected readonly BuilderController _builderController;

        // PORTED_RVA: 0x4cafa24
        public Selection<BaseBuilderItemController> SelectedBuilderItem { get; }

        // PORTED_RVA: 0x4cafa2c
        protected BaseBuilderController(GameManager manager, BuilderController builderController)
        {
            _manager = manager;
            _builderController = builderController;
            SelectedBuilderItem = new Selection<BaseBuilderItemController>();
        }

        // PORTED_RVA: 0x4cafae4
        protected override void OnActivate()
        {
            SelectedBuilderItem.Selected += OnSelectedBuilderItemChanged;
        }

        // PORTED_RVA: 0x4cafb88
        public void SetActive(bool state)
        {
            if (!state && SelectedBuilderItem.Item != null)
            {
                SelectedBuilderItem.Item = null;
            }
        }

        // PORTED_RVA: 0x4cafc40
        private void OnSelectedBuilderItemChanged(Selection<BaseBuilderItemController> self, BaseBuilderItemController oldItem, BaseBuilderItemController newItem)
        {
            if (newItem != null)
            {
                OnBuilderItemSelected(newItem);
            }
        }

        protected abstract void OnBuilderItemSelected(BaseBuilderItemController builderItem);

        // PORTED_RVA: 0x4cafcd0
        protected override void OnDeactivate()
        {
            SelectedBuilderItem.Selected -= OnSelectedBuilderItemChanged;
        }
    }
}
