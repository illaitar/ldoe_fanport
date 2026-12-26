// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.LocationObjectIdChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class LocationObjectIdChecker : LocationObjectCheckerBase
    {
        private readonly string _id;

        // PORTED_RVA: 0x605cbdc
        public LocationObjectIdChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _id = descrNode.GetString("id", "");
        }

        // PORTED_RVA: 0x605cc78
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return target != null && target.LocationObjectId == _id;
        }
    }
}
