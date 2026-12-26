// PORTED_CLASS: Assets.Core.Manager.ModelViews.RollButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class RollButtonModelState : ButtonModelState
    {
        // PORTED_RVA: 0x5848518
        public RollButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x584851c
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return context.Player.PerkSlots["right"].CurrentPerkId == "tumbling_active_perk";
        }
    }
}
