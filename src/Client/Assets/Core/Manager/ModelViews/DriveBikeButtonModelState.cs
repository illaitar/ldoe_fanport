// PORTED_CLASS: Assets.Core.Manager.ModelViews.DriveBikeButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class DriveBikeButtonModelState : UseDefaultButtonModelState
    {
        // PORTED_RVA: 0x583e28c
        public DriveBikeButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x583e294
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return character.States["drive"].Activated;
        }
    }
}
