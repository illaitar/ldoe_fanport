// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseTransportObjectChecker
using System.Collections.Generic;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseTransportObjectChecker : UnlockChestChecker
    {
        // PORTED_RVA: 0x606d520
        public UseTransportObjectChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606d524
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return CheckIsSelf(context, owner, target);
        }

        // PORTED_RVA: 0x606d528
        private bool CheckIsSelf(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return target is TransportUsePointModel;
        }
    }
}
