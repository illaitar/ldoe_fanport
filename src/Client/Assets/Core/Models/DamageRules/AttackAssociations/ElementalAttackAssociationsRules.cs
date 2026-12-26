// PORTED_CLASS: Assets.Core.Models.DamageRules.AttackAssociations.ElementalAttackAssociationsRules
using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;
using Assets.Core.Models.WeaponSlots;
using Extensions;

namespace Assets.Core.Models.DamageRules.AttackAssociations
{
    public class ElementalAttackAssociationsRules
    {
        private readonly IDictionary<string, string> _weaponsRules;
        private readonly IDictionary<string, string> _weaponModulesRules;
        private readonly IDictionary<string, string> _itemsRules;

        // PORTED_RVA: 0x5e24720
        public ElementalAttackAssociationsRules(IDictionary<string, object> descNode)
        {
            _weaponsRules = descNode.GetDictionaryStringString("weapons");
            _weaponModulesRules = descNode.GetDictionaryStringString("weapon_modules");
            _itemsRules = descNode.GetDictionaryStringString("items");
        }

        // PORTED_RVA: 0x5e24804
        public string GetAttackType(WeaponDescription weaponDescription, IInventoryStack stack)
        {
            if (TryGetTypeFromStack(stack, out string attackTypeId))
            {
                return attackTypeId;
            }
            if (weaponDescription != null && _weaponsRules.TryGetValue(weaponDescription.Id, out attackTypeId))
            {
                return attackTypeId;
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x5e24cf0
        public string GetAttackTypeFromModule(string moduleId)
        {
            if (_weaponModulesRules.TryGetValue(moduleId, out string attackTypeId))
            {
                return attackTypeId;
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x5e24dcc
        public string GetAttackTypeFromItem(string itemId)
        {
            if (_itemsRules.TryGetValue(itemId, out string attackTypeId))
            {
                return attackTypeId;
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x5e24904
        private bool TryGetTypeFromStack(IInventoryStack stack, out string attackTypeId)
        {
            attackTypeId = string.Empty;
            if (stack is WeaponInventoryStack weaponStack)
            {
                foreach (KeyValuePair<string, WeaponSlot> slot in weaponStack.Slots)
                {
                    if (_weaponModulesRules.TryGetValue(slot.Value.CurrentModule.Id, out attackTypeId))
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
