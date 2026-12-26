// PORTED_CLASS: Assets.Core.Models.ElementalDamageRules.ElementalDamageRulesViewDescription
using System.Collections.Generic;
using Assets.Core.Models.DamageRules.AttackAssociations;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;
using Extensions;

namespace Assets.Core.Models.ElementalDamageRules
{
    public class ElementalDamageRulesViewDescription : Description.Description
    {
        private readonly Descriptions<IElementalArmorViewDescription> _armors;
        private readonly Descriptions<IElementalAttackViewDescription> _elementalAttacks;
        private readonly ElementalAttackAssociationsRules _elementalAttackAssociationsRules;

        // PORTED_RVA: 0x5e2a42c
        public ElementalDamageRulesViewDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _armors = CreateDescriptions(descrNode.GetNode("armors"), BuildTypedDescription<IElementalArmorViewDescription>);
            _elementalAttacks = CreateDescriptions<IElementalAttackViewDescription>(
                descrNode.GetNode("elemental_attacks"),
                (id, node) => new ElementalAttackViewDescription(id, node));
            _elementalAttackAssociationsRules = new ElementalAttackAssociationsRules(descrNode.GetNode("elemental_attack_associations"));
        }

        // PORTED_RVA: 0x5e2a784
        public IElementalArmorViewDescription GetArmor(string armorId)
        {
            return _armors.TryGetValue(armorId, out IElementalArmorViewDescription armor)
                ? armor
                : EmptyElementalArmorViewDescription.Instance;
        }

        // PORTED_RVA: 0x5e2aa44
        public IElementalAttackViewDescription GetAttackType(WeaponDescription weaponDescription, IInventoryStack stack)
        {
            string attackType = _elementalAttackAssociationsRules.GetAttackType(weaponDescription, stack);
            return _elementalAttacks.TryGetValue(attackType, out IElementalAttackViewDescription attack)
                ? attack
                : BaseElementalAttackViewDescription.Instance;
        }

        // PORTED_RVA: 0x5e2ab48
        public IElementalAttackViewDescription GetAttackTypeFromModule(string moduleId)
        {
            string attackType = _elementalAttackAssociationsRules.GetAttackTypeFromModule(moduleId);
            return _elementalAttacks.TryGetValue(attackType, out IElementalAttackViewDescription attack)
                ? attack
                : BaseElementalAttackViewDescription.Instance;
        }

        // PORTED_RVA: 0x5e2ac44
        public IElementalAttackViewDescription GetAttackTypeFromItem(string itemId)
        {
            string attackType = _elementalAttackAssociationsRules.GetAttackTypeFromItem(itemId);
            return _elementalAttacks.TryGetValue(attackType, out IElementalAttackViewDescription attack)
                ? attack
                : BaseElementalAttackViewDescription.Instance;
        }
    }
}
