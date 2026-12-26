// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseHealerSelectionChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseHealerSelectionChecker : UseCharacterSelectionChecker
    {
        // PORTED_RVA: 0x606bb38
        public UseHealerSelectionChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606bb3c
        protected override bool CheckUse(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            IRequirement requirement = context.References.Requirements["healer_check_use"].Requirement;
            CharacterModel character = (CharacterModel)target;
            if (CheckIsDead(character) || character.AggressionLevel > 2)
            {
                return false;
            }
            return requirement.Check(context.Player);
        }
    }
}
