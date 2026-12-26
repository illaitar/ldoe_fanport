// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.CurrentWeaponAttackRequirementLocationLimitChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class CurrentWeaponAttackRequirementLocationLimitChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6057264
        public CurrentWeaponAttackRequirementLocationLimitChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6057268
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (owner is CharacterModel character)
            {
                return character.Weapon.AttackRequirement.Check(character, context.StandardArguments);
            }
            return false;
        }
    }
}
