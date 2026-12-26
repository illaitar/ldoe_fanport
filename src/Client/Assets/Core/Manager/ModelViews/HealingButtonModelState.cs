// PORTED_CLASS: Assets.Core.Manager.ModelViews.HealingButtonModelState
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class HealingButtonModelState : ButtonModelState
    {
        // PORTED_RVA: 0x58406cc
        public HealingButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x58406d0
        public override bool Check(BattleContext context, CharacterModel character)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            return context.Player.PerkSlots["left"].CurrentPerkId == "regeneration_active_perk";
        }
    }
}
