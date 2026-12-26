// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.InventoryStackWeaponSelectors.InventoryItemWeaponSelector
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Weapon;
using Core.Models.Typed;

namespace Assets.Core.Models.InventoryModels.InventoryStack.InventoryStackWeaponSelectors
{
    public abstract class InventoryItemWeaponSelector : TypedDescription, IInventoryItemWeaponSelector, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x5da9df4
        protected InventoryItemWeaponSelector(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
        }

        // PORTED_RVA: 0x5daa040
        public WeaponDescription GetWeapon(string standardWeaponId, CharacterModel characterModel, IArguments args)
        {
            string weaponId = GetWeaponId(standardWeaponId, characterModel, args);
            return characterModel.Context.References.Weapons[weaponId];
        }

        protected abstract string GetWeaponId(string standardWeaponId, CharacterModel characterModel, IArguments args);
    }
}
