// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.HuntingChecker
using System.Collections.Generic;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class HuntingChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x605bcac
        public HuntingChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x605bcb0
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            IPlayerPerkSlot slot = context.Player.PerkSlots["left"];
            return slot.CurrentPerkId == "setting_trap_active_perk" && slot.CheckUsePerk(context.Player);
        }
    }
}
