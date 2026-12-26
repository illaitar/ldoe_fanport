// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackControllers.WeaponCellElementalModifierController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Assets.Core.Models.Weapon;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Game.Dialogs.Inventory.StackControllers
{
    public class WeaponCellElementalModifierController : BaseCoreController, IInventoryCellElementalModifierController, Common.ReactCore.IController
    {
        private readonly InventoryCellContainer _container;
        private readonly GameManager _manager;
        private readonly IInventoryStack _stack;
        private readonly WeaponDescription _weaponDescription;

        private bool HasElementalModifierIcon
        {
            // PORTED_RVA: 0x509e52c
            get => _container.ElementalModifierEnabledState != null;
        }

        // PORTED_RVA: 0x509e598
        public WeaponCellElementalModifierController(InventoryCellContainer container, GameManager manger, IInventoryStack stack)
        {
            _container = container;
            _manager = manger;
            _stack = stack;
            WeaponItemDescription weaponItemDescription = _manager.References.Items.Get<WeaponItemDescription>(_stack.Id);
            _weaponDescription = _manager.References.Weapons[weaponItemDescription.WeaponId];
        }

        // PORTED_RVA: 0x509e714
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x509e718
        public void SetEnabled(bool state)
        {
            if (state)
            {
                SetArmorPenetrationLevel();
            }
            else
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x509e724
        private void SetArmorPenetrationLevel()
        {
            if (!HasElementalModifierIcon)
            {
                return;
            }

            IElementalAttackViewDescription attackTypeView = _manager.References.ElementalDamageRules.GetAttackTypeView(_weaponDescription, _stack);
            Draw(attackTypeView.GetViewContext());
        }

        // PORTED_RVA: 0x509eb18
        public void Show()
        {
            SetArmorPenetrationLevel();
        }

        // PORTED_RVA: 0x509e810
        public void Hide()
        {
            if (!HasElementalModifierIcon)
            {
                return;
            }

            _container.ElementalModifierEnabledState.State = 0;
        }

        // PORTED_RVA: 0x509e850
        private void Draw(IElementalAttackModifierViewContext context)
        {
            IEither<Unit, string> icon = context.GetIcon();
            _container.ElementalModifierEnabledState.State = context.GetEnabled() && icon.IsRight ? 1 : 0;
            if (icon.IsRight)
            {
                _container.ElementalModifierIcon.sprite = _manager.LoadManager.GetSprite(icon.AsRight);
            }
        }

        // PORTED_RVA: 0x509eb1c
        protected override void OnDeactivate()
        {
            Hide();
        }
    }
}
