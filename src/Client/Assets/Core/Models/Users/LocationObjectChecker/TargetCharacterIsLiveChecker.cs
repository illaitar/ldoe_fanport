// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.TargetCharacterIsLiveChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class TargetCharacterIsLiveChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6068394
        public TargetCharacterIsLiveChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6068398
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return !((CharacterModel)target).IsDead;
        }
    }
}
