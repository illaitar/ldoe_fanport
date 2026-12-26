// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.ElementalDamageRulesLogicDescription
using System.Collections.Generic;
using Assets.Core.Models.DamageRules.AttackAssociations;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;
using Extensions;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class ElementalDamageRulesLogicDescription : Description.Description
    {
        private readonly Descriptions<IElementalArmorDescription> _armors;
        private readonly Descriptions<IElementalAttackDescription> _elementalAttacks;
        private readonly ElementalAttackAssociationsRules _elementalAttackAssociationsRules;

        // PORTED_RVA: 0x5e2a1a8
        public ElementalDamageRulesLogicDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _armors = CreateDescriptions(descrNode.GetNode("armors"), BuildTypedDescription<IElementalArmorDescription>);
            _elementalAttacks = CreateDescriptions<IElementalAttackDescription>(
                descrNode.GetNode("elemental_attacks"),
                (id, node) => new ElementalAttackDescription(id, node));
            _elementalAttackAssociationsRules = new ElementalAttackAssociationsRules(descrNode.GetNode("elemental_attack_associations"));
        }

        // PORTED_RVA: 0x5e2a6b0
        public IElementalArmorDescription GetArmor(string armorId)
        {
            return _armors.TryGetValue(armorId, out IElementalArmorDescription armor)
                ? armor
                : EmptyElementalArmorDescription.Instance;
        }

        // PORTED_RVA: 0x5e2a86c
        public IElementalAttackDescription GetAttack(string attackId)
        {
            return _elementalAttacks.TryGetValue(attackId, out IElementalAttackDescription attack)
                ? attack
                : BaseElementalAttackDescription.Instance;
        }

        // PORTED_RVA: 0x5e2a940
        public IElementalAttackDescription GetAttackType(WeaponDescription weaponDescription, IInventoryStack stack)
        {
            string attackType = _elementalAttackAssociationsRules.GetAttackType(weaponDescription, stack);
            return _elementalAttacks.TryGetValue(attackType, out IElementalAttackDescription attack)
                ? attack
                : BaseElementalAttackDescription.Instance;
        }

        // PORTED_RVA: 0x5e2ad2c
        public IElementalAttackDescription GetAttackTypeFromModule(string moduleId)
        {
            string attackType = _elementalAttackAssociationsRules.GetAttackTypeFromModule(moduleId);
            return _elementalAttacks.TryGetValue(attackType, out IElementalAttackDescription attack)
                ? attack
                : BaseElementalAttackDescription.Instance;
        }
    }
}
