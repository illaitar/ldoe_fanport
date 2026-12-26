// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseRaiderSelectionChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseRaiderSelectionChecker : UseCharacterSelectionChecker
    {
        // PORTED_RVA: 0x606ca4c
        public UseRaiderSelectionChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606ca50
        protected override bool CheckUse(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            CharacterModel character = (CharacterModel)target;
            if (!CheckIsDead(character))
            {
                return character.AggressionLevel < 3;
            }
            return false;
        }
    }
}
