// PORTED_CLASS: Assets.Core.Manager.ModelViews.SneakButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class SneakButtonModelState : ButtonModelState
    {
        // PORTED_RVA: 0x584c9f0
        public SneakButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x584c9f8
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return context.Player.PerkSlots["right"].CurrentPerkId == "stealth_mode_perk";
        }
    }
}
