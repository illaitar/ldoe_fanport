// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.InventoryStackWeaponSelectors.SimpleInventoryItemWeaponSelector
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;

namespace Assets.Core.Models.InventoryModels.InventoryStack.InventoryStackWeaponSelectors
{
    public class SimpleInventoryItemWeaponSelector : InventoryItemWeaponSelector
    {
        // PORTED_RVA: 0x5daa0d8
        public SimpleInventoryItemWeaponSelector(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5daa0fc
        protected override string GetWeaponId(string standardWeaponId, CharacterModel characterModel, IArguments args)
        {
            return standardWeaponId;
        }
    }
}
