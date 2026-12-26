// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.CheckCriticalDefecateTime
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class CheckCriticalDefecateTime : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6055800
        public CheckCriticalDefecateTime(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6055804
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            ConsumableResource resource = ((CharacterModel)owner).Stats.Get<ConsumableResource>("defecate");
            return Math.Abs(resource.GetAmount() - (double)resource.Maximum) < 0.001;
        }
    }
}
