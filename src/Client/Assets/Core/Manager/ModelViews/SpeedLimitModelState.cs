// PORTED_CLASS: Assets.Core.Manager.ModelViews.SpeedLimitModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class SpeedLimitModelState : UseDefaultButtonModelState
    {
        // PORTED_RVA: 0x584dfc0
        public SpeedLimitModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x584dfd0
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return character.States["drive"].Activated;
        }
    }
}
