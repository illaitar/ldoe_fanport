// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.CharacterDefaultUseChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class CharacterDefaultUseChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6055098
        public CharacterDefaultUseChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605509c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel character = (CharacterModel)target;
            return character.IsDead && !character.Inventories.IsEmpty();
        }
    }
}
