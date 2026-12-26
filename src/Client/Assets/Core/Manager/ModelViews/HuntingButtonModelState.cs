// PORTED_CLASS: Assets.Core.Manager.ModelViews.HuntingButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class HuntingButtonModelState : ButtonModelState
    {
        // PORTED_RVA: 0x5840df0
        public HuntingButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5840df4
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return context.Player.PerkSlots["left"].CurrentPerkId == "setting_trap_active_perk";
        }
    }
}
