// PORTED_CLASS: Assets.Core.Manager.ModelViews.EmptyAttackButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class EmptyAttackButtonModelState : AttackButtonModelState
    {
        // PORTED_RVA: 0x583ebe0
        public EmptyAttackButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x583ebe4
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return GetTarget(character) == null && SelectionCheck(context, character, PushResolverIds);
        }
    }
}
