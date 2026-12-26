// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackControllers.ItemCellElementalModifierController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Inventory.StackControllers
{
    public class ItemCellElementalModifierController : global::Assets.Core.Any.BaseCoreController, global::Assets.Core.Game.Dialogs.Inventory.StackControllers.IInventoryCellElementalModifierController, global::Common.ReactCore.IController
    {
        private readonly global::Assets.Core.Game.Dialogs.Inventory.Containers.InventoryCellContainer _container;
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack _stack;

        private bool HasElementalModifierIcon
        {
            // PORTED_RVA: 0x509dfdc
            get => _container.ElementalModifierEnabledState != null;
        }

        // PORTED_RVA: 0x509e048
        public ItemCellElementalModifierController(global::Assets.Core.Game.Dialogs.Inventory.Containers.InventoryCellContainer container, global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            _container = container;
            _manager = manager;
            _stack = stack;
        }

        // PORTED_RVA: 0x509e0a8
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x509e0ac
        public void SetEnabled(bool state)
        {
            if (state)
            {
                DrawIcon();
            }
            else
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x509e25c
        public void Show()
        {
            DrawIcon();
        }

        // PORTED_RVA: 0x509e21c
        public void Hide()
        {
            if (!HasElementalModifierIcon)
            {
                return;
            }
            _container.ElementalModifierEnabledState.State = 0;
        }

        // PORTED_RVA: 0x509e0b8
        private void DrawIcon()
        {
            if (!HasElementalModifierIcon)
            {
                return;
            }
            var viewDescription = _manager.References.ElementalDamageRules.GetAttackTypeViewFromItem(_stack.Id);
            Draw(viewDescription.GetViewContext());
        }

        // PORTED_RVA: 0x509e260
        private void Draw(global::Assets.Core.Models.ElementalDamageRules.IElementalAttackModifierViewContext context)
        {
            var icon = context.GetIcon();
            _container.ElementalModifierEnabledState.State = (context.GetEnabled() && icon.IsRight) ? 1 : 0;
            if (icon.IsRight)
            {
                _container.ElementalModifierIcon.sprite = _manager.LoadManager.GetSprite(icon.AsRight);
            }
        }

        // PORTED_RVA: 0x509e528
        protected override void OnDeactivate()
        {
            Hide();
        }
    }
}
