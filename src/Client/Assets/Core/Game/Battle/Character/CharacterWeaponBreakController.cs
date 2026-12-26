// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterWeaponBreakController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Battle.Character
{
    public class CharacterWeaponBreakController : BaseCoreController
    {
        private readonly CharacterModel _model;
        private readonly IInventoryCell _weaponCell;
        private WeaponInventoryStack _weaponStack;

        // PORTED_RVA: 0x4bbe594
        public CharacterWeaponBreakController(CharacterModel model, IInventoryCell weaponCell)
        {
            _model = model;
            _weaponCell = weaponCell;
        }

        // PORTED_RVA: 0x4bbe5d8
        protected override void OnActivate()
        {
            UpdateWeaponStack();
            _weaponCell.StackAdded += OnWeaponStackAdded;
            _weaponCell.StackRemoved += OnWeaponStackRemoved;
        }

        // PORTED_RVA: 0x4bbe968
        protected override void OnDeactivate()
        {
            if (_weaponStack != null)
            {
                _weaponStack.DurabilityChanged -= OnWeaponStackDurabilityChanged;
            }
            _weaponCell.StackAdded -= OnWeaponStackAdded;
            _weaponCell.StackRemoved -= OnWeaponStackRemoved;
        }

        // PORTED_RVA: 0x4bbeb80
        private void OnWeaponStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            UpdateWeaponStack();
        }

        // PORTED_RVA: 0x4bbeb84
        private void OnWeaponStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            UpdateWeaponStack();
        }

        // PORTED_RVA: 0x4bbe788
        private void UpdateWeaponStack()
        {
            if (_weaponStack != null)
            {
                _weaponStack.DurabilityChanged -= OnWeaponStackDurabilityChanged;
            }
            _weaponStack = (WeaponInventoryStack)_model.WeaponStack;
            if (_weaponStack == null)
            {
                return;
            }
            _weaponStack.DurabilityChanged += OnWeaponStackDurabilityChanged;
            OnWeaponStackDurabilityChanged(_weaponStack, _weaponStack.Durability, _weaponStack.Durability);
        }

        // PORTED_RVA: 0x4bbeb88
        private void OnWeaponStackDurabilityChanged(IDurabilityInventoryStack stack, int oldDurability, int newDurability)
        {
            if (_weaponStack.Durability > 0 || !_weaponStack.Description.Brokeable)
            {
                return;
            }
            _model.Equip.RemoveStack(_weaponStack);
            _model.TryToSwitchWeapon();
        }
    }
}
