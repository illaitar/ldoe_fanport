// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.AdsChecker
using System.Collections.Generic;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class AdsChecker : LocationObjectCheckerBase
    {
        private readonly string _adUnit;

        // PORTED_RVA: 0x604e22c
        public AdsChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _adUnit = descrNode.GetString("ad_unit", "");
        }

        // PORTED_RVA: 0x604e2cc
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            return context.ManagerModelView.AdsModelView.CheckAvailable(context.Player.Context, _adUnit);
        }
    }
}
