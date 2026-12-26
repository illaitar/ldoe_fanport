// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.HealingChecker
using System.Collections.Generic;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class HealingChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605bb2c
        public HealingChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605bb30
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            IPlayerPerkSlot slot = context.Player.PerkSlots["left"];
            return slot.CurrentPerkId == "regeneration_active_perk" && slot.CheckUsePerk(context.Player);
        }
    }
}
