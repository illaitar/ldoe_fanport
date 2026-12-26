// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerWeaponOverheatRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlayerWeaponOverheatRequirement : Requirement
    {
        // PORTED_RVA: 0x47718bc
        public PlayerWeaponOverheatRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4771920
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.Player.Character.WeaponStack is OverheatInventoryStack overheatStack)
            {
                return overheatStack.IsOverheat;
            }
            return false;
        }
    }
}
