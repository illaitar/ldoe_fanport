// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.NpcBunkerChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class NpcBunkerChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605f5ac
        public NpcBunkerChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605f5b0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return ((CharacterModel)owner).CanUse;
        }
    }
}
