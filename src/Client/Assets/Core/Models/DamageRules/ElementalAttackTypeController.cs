// PORTED_CLASS: Assets.Core.Models.DamageRules.ElementalAttackTypeController
using Assets.Core.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Common.ReactCore;

namespace Assets.Core.Models.DamageRules
{
    public class ElementalAttackTypeController : BaseCoreController, IAttackTypeController, IController
    {
        private readonly CharacterModel _character;
        private readonly IInventoryCell _weaponCell;
        private readonly ElementalDamageRulesDescription _damageRules;

        // PORTED_RVA: 0x5e2419c
        public IElementalAttackDescription ElementalAttack { get; private set; }

        // PORTED_RVA: 0x5e241ac
        public ElementalAttackTypeController(CharacterModel character, IInventoryCell weaponCell)
        {
            _character = character;
            _weaponCell = weaponCell ?? VoidInventoryCell.Instance;
            _damageRules = character.Context.References.ElementalDamageRules;
        }

        // PORTED_RVA: 0x5e2429c
        protected override void OnActivate()
        {
            UpdateAttackType();
            _character.WeaponSwitched += OnWeaponSwitched;
            _weaponCell.Changed += OnWeaponCellChanged;
        }

        // PORTED_RVA: 0x5e2445c
        private void OnWeaponCellChanged(IInventoryCell cell)
        {
            UpdateAttackType();
        }

        // PORTED_RVA: 0x5e24460
        private void OnWeaponSwitched(bool obj)
        {
            UpdateAttackType();
        }

        // PORTED_RVA: 0x5e243f0
        private void UpdateAttackType()
        {
            ElementalAttack = _damageRules.GetAttackType(_character.Weapon, _character.WeaponStack);
        }

        // PORTED_RVA: 0x5e24478
        protected override void OnDeactivate()
        {
            _character.WeaponSwitched -= OnWeaponSwitched;
            _weaponCell.Changed -= OnWeaponCellChanged;
        }
    }
}
