// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.WeaponCanAttackFromBikeChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class WeaponCanAttackFromBikeChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x606e3a4
        public WeaponCanAttackFromBikeChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606e3a8
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = (CharacterModel)owner;
            if (character.Weapon != null)
            {
                return character.Weapon.CanAttackFromBike;
            }
            return false;
        }
    }
}
