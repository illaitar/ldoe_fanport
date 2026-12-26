// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.CharacterWeaponSlotsAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class CharacterWeaponSlotsAmount : Amount
    {
        // PORTED_RVA: 0x47cbe18
        public CharacterWeaponSlotsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47cbe1c
        protected override double OnGenerate(IEntity entity, IArguments arguments = default)
        {
            if (entity is CharacterModel characterModel && characterModel.WeaponStack is WeaponInventoryStack weaponStack)
            {
                return weaponStack.ModifiedSlotsCount;
            }
            return 0.0;
        }
    }
}
