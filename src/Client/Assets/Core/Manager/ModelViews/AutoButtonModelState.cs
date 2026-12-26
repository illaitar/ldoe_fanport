// PORTED_CLASS: Assets.Core.Manager.ModelViews.AutoButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class AutoButtonModelState : ButtonModelState
    {
        // PORTED_RVA: 0x5835894
        public AutoButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5835a38
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return context.Player.PerkSlots["left"].CurrentPerkId == "auto_mode_perk";
        }
    }
}
