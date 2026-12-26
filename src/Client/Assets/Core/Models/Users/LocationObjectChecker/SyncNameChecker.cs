// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.SyncNameChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class SyncNameChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6067e7c
        public SyncNameChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6067e80
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return !string.IsNullOrEmpty(context.SyncContext.SyncGameManager.Models.UserModel.TagName);
        }
    }
}
