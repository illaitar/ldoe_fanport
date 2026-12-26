// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.IconStackTagViewItem
namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class IconStackTagViewItem : global::Assets.Core.Game.Dialogs.Inventory.IStackTagViewItem
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.IStackTagViewDescription _description;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.Containers.TagViewSlot _viewSlot;

        // PORTED_RVA: 0x5057924
        public IconStackTagViewItem(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.IStackTagViewDescription description, global::Assets.Core.Game.Dialogs.Inventory.Containers.TagViewSlot viewSlot)
        {
            _manager = manager;
            _description = description;
            _viewSlot = viewSlot;
        }

        // PORTED_RVA: 0x5057984
        public void Draw()
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_viewSlot.Root, true);
            _viewSlot.Icon.sprite = _manager.LoadManager.GetSprite(_description.Icon);
        }

        // PORTED_RVA: 0x5057a7c
        public void Hide()
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_viewSlot.Root, false);
        }
    }
}
