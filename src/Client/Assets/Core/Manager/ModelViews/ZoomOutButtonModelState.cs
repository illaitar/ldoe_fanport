// PORTED_CLASS: Assets.Core.Manager.ModelViews.ZoomOutButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class ZoomOutButtonModelState : ButtonModelState
    {
        // PORTED_RVA: 0x585760c
        public ZoomOutButtonModelState(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5857614
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return context.Player.PerkSlots["left"].CurrentPerkId == "zoom_out_active_perk";
        }
    }
}
