// PORTED_CLASS: Assets.Core.Models.Items.WeaponItemDescription
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.InventoryModels.InventoryStack.InventoryStackWeaponSelectors;
using Assets.Core.Models.Weapon;
using Extensions;

namespace Assets.Core.Models.Items
{
    public class WeaponItemDescription : EquipItemDescription
    {
        private readonly IInventoryItemWeaponSelector _inventoryItemWeaponSelector;

        public string WeaponId { get; }
        public IRequirement SwitchWeaponAfterHitRequirement { get; }
        public IRequirement AvailableFromFirstQuickSlotRequirement { get; }
        public IRequirement AvailableFromSecondQuickSlotRequirement { get; }

        // PORTED_RVA: 0x5d541f8
        public WeaponItemDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            WeaponId = descrNode.GetString("weapon");

            IDictionary<string, object> selectorNode = descrNode.TryGetNode("weapon_selector");
            _inventoryItemWeaponSelector = FactoryManager.Factory.Build<IInventoryItemWeaponSelector>(selectorNode.GetString("type"), selectorNode);

            IDictionary<string, object> switchReqNode = descrNode.TryGetNode("switch_weapon_after_hit_requirement");
            SwitchWeaponAfterHitRequirement = FactoryManager.Factory.Build<IRequirement>(switchReqNode.GetString("type", "false"), switchReqNode);

            IDictionary<string, object> firstQuickSlotNode = descrNode.TryGetNode("available_from_first_quick_slot_requirement");
            AvailableFromFirstQuickSlotRequirement = FactoryManager.Factory.Build<IRequirement>(firstQuickSlotNode.GetString("type"), firstQuickSlotNode);

            IDictionary<string, object> secondQuickSlotNode = descrNode.TryGetNode("available_from_second_quick_slot_requirement");
            AvailableFromSecondQuickSlotRequirement = FactoryManager.Factory.Build<IRequirement>(secondQuickSlotNode.GetString("type"), secondQuickSlotNode);
        }

        // PORTED_RVA: 0x5d546c0
        public WeaponDescription GetWeaponDescription(CharacterModel characterModel, IArguments args)
        {
            return _inventoryItemWeaponSelector.GetWeapon(WeaponId, characterModel, args);
        }
    }
}
