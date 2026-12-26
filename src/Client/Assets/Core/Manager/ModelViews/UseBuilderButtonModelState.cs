// PORTED_CLASS: Assets.Core.Manager.ModelViews.UseBuilderButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class UseBuilderButtonModelState : ButtonModelState
    {
        // PORTED_RVA: 0x58551dc
        public UseBuilderButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x58551e4
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return true;
        }
    }
}
