// PORTED_CLASS: Assets.Core.Manager.ModelViews.SpeedUpButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class SpeedUpButtonModelState : ButtonModelState
    {
        // PORTED_RVA: 0x584e10c
        public SpeedUpButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x584e114
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return context.Player.PerkSlots["right"].CurrentPerkId == "running_active_perk";
        }
    }
}
