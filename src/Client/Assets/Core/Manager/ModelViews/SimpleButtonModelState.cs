// PORTED_CLASS: Assets.Core.Manager.ModelViews.SimpleButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class SimpleButtonModelState : ButtonModelState
    {
        // PORTED_RVA: 0x5849ff0
        public SimpleButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5849ff8
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return character.States["default"].Activated;
        }
    }
}
