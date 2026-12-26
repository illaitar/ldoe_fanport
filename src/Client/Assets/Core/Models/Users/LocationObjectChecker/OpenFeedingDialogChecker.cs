// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.OpenFeedingDialogChecker
using System.Collections.Generic;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class OpenFeedingDialogChecker : OpenEnclosureDialogChecker
    {
        // PORTED_RVA: 0x6061458
        public OpenFeedingDialogChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606145c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (target.GetProperty<PrimitiveProperty<bool>>("is_broken").Value)
            {
                return false;
            }
            return context.LocationModel.Id == "home";
        }
    }
}
