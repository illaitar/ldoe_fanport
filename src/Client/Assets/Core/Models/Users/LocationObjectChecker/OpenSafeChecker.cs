// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.OpenSafeChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class OpenSafeChecker : IsHomeChecker
    {
        // PORTED_RVA: 0x60620ac
        public OpenSafeChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x60620b0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (base.OnCheck(context, owner, target, reasoner))
            {
                return true;
            }
            Arguments.Arguments arguments = new Arguments.Arguments();
            arguments.AddString("message", LocalizationManager.GetTermTranslation("ui_notify_locked", true, 0, true, false, null, null, true));
            arguments.AddString("type", "bad");
            reasoner.AddReason(1000, "simple_notify", arguments);
            return false;
        }
    }
}
