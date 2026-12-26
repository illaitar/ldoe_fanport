// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.OwnerIdChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class OwnerIdChecker : LocationObjectCheckerBase
    {
        private readonly string _ownerId;

        // PORTED_RVA: 0x6062c78
        public OwnerIdChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _ownerId = descrNode.GetString("owner_id", "");
        }

        // PORTED_RVA: 0x6062d14
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return owner.LocationObjectId == _ownerId;
        }
    }
}
