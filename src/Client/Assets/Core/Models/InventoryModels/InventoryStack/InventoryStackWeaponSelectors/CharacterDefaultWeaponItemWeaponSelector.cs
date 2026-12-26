// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.InventoryStackWeaponSelectors.CharacterDefaultWeaponItemWeaponSelector
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;

namespace Assets.Core.Models.InventoryModels.InventoryStack.InventoryStackWeaponSelectors
{
    public class CharacterDefaultWeaponItemWeaponSelector : InventoryItemWeaponSelector
    {
        // PORTED_RVA: 0x5da9ffc
        public CharacterDefaultWeaponItemWeaponSelector(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5daa020
        protected override string GetWeaponId(string standardWeaponId, CharacterModel characterModel, IArguments args)
        {
            return characterModel.CurrentDefaultWeaponDescription.Id;
        }
    }
}
