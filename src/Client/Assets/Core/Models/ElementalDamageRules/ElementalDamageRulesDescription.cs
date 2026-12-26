// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.ElementalDamageRulesDescription
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;
using Extensions;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class ElementalDamageRulesDescription : Description.Description
    {
        private readonly ElementalDamageRulesLogicDescription _logic;
        private readonly ElementalDamageRulesViewDescription _view;

        // PORTED_RVA: 0x5e2a074
        public ElementalDamageRulesDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _logic = new ElementalDamageRulesLogicDescription(descrNode.GetNode("logic"));
            _view = new ElementalDamageRulesViewDescription(descrNode.GetNode("view"));
        }

        // PORTED_RVA: 0x5e25650
        public IElementalArmorDescription GetArmor(string armorId)
        {
            return _logic.GetArmor(armorId);
        }

        // PORTED_RVA: 0x5e27008
        public IElementalArmorViewDescription GetArmorView(string armorId)
        {
            return _view.GetArmor(armorId);
        }

        // PORTED_RVA: 0x5e2a858
        public IElementalAttackDescription GetAttack(string attackId)
        {
            return _logic.GetAttack(attackId);
        }

        // PORTED_RVA: 0x5e24464
        public IElementalAttackDescription GetAttackType(WeaponDescription weaponDescription, IInventoryStack stack)
        {
            return _logic.GetAttackType(weaponDescription, stack);
        }

        // PORTED_RVA: 0x5e2aa30
        public IElementalAttackViewDescription GetAttackTypeView(WeaponDescription weaponDescription, IInventoryStack stack)
        {
            return _view.GetAttackType(weaponDescription, stack);
        }

        // PORTED_RVA: 0x5e2ab34
        public IElementalAttackViewDescription GetAttackTypeViewFromModule(string moduleId)
        {
            return _view.GetAttackTypeFromModule(moduleId);
        }

        // PORTED_RVA: 0x5e2ac30
        public IElementalAttackViewDescription GetAttackTypeViewFromItem(string itemId)
        {
            return _view.GetAttackTypeFromItem(itemId);
        }
    }
}
