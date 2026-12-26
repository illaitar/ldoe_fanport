// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.CanUseCharacterModelSelectionChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class CanUseCharacterModelSelectionChecker : UseCharacterSelectionChecker
    {
        // PORTED_RVA: 0x605502c
        public CanUseCharacterModelSelectionChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6055034
        protected override bool CheckUse(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return ((CharacterModel)target).CanUse;
        }
    }
}
