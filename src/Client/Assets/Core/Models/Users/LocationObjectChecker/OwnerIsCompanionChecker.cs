// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.OwnerIsCompanionChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class OwnerIsCompanionChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6062dc0
        public OwnerIsCompanionChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6062dc4
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (owner is CharacterModel characterModel)
            {
                return characterModel.IsCompanion;
            }
            return false;
        }
    }
}
