// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryCell.StackTagsViewController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.InventoryCell
{
    public class StackTagsViewController : global::Assets.Core.Any.BaseCoreController, global::Assets.Core.Game.Dialogs.Inventory.IStackTagsViewController, global::Common.ReactCore.IController
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.Containers.InventoryCellContainer _container;
        private readonly global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack _stack;
        private readonly global::System.Collections.Generic.IList<global::Assets.Core.Game.Dialogs.Inventory.IStackTagViewItem> _tagViews;

        // PORTED_RVA: 0x50c1bf0
        public StackTagsViewController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.Containers.InventoryCellContainer container, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            _manager = manager;
            _container = container;
            _stack = stack;
            _tagViews = new global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Inventory.IStackTagViewItem>(_stack.GetDescription().Tags.Count);
        }

        // PORTED_RVA: 0x50c1d54
        protected override void OnActivate()
        {
            foreach (string tag in _stack.GetDescription().Tags)
            {
                if (_manager.References.StackTagsViewDescriptions.TryGetValue(tag, out global::Assets.Core.Game.Dialogs.Inventory.IStackTagViewDescription description))
                {
                    AddViewController(description);
                }
            }
        }

        // PORTED_RVA: 0x50c1f78
        private void AddViewController(global::Core.Models.Typed.ITyped description)
        {
            global::Assets.Core.Game.Dialogs.Inventory.Containers.TagViewSlot tagViewSlot = _container.GetTagViewSlot();
            if (tagViewSlot == null)
            {
                return;
            }
            global::Assets.Core.Game.Dialogs.Inventory.IStackTagViewItem viewItem = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Dialogs.Inventory.IStackTagViewItem>(description.Type, _manager, description, tagViewSlot);
            viewItem.Draw();
            _tagViews.Add(viewItem);
        }

        // PORTED_RVA: 0x50c2278
        public void SetEnabled(bool state)
        {
            foreach (global::Assets.Core.Game.Dialogs.Inventory.IStackTagViewItem tagView in _tagViews)
            {
                if (state)
                {
                    tagView.Draw();
                }
                else
                {
                    tagView.Hide();
                }
            }
        }

        // PORTED_RVA: 0x50c2604
        protected override void OnDeactivate()
        {
            foreach (global::Assets.Core.Game.Dialogs.Inventory.IStackTagViewItem tagView in _tagViews)
            {
                tagView.Hide();
            }
            _tagViews.Clear();
            _container.ClearSlots();
        }
    }
}
