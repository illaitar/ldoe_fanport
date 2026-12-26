// PORTED_CLASS: Assets.Core.Manager.ModelViews.AttackButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class AttackButtonModelState : PriorityButtonModelState
    {
        // PORTED_RVA: 0x5834088
        public AttackButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5834104
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return SelectionCheck(context, character, PushResolverIds);
        }

        // PORTED_RVA: 0x58341a4
        protected override ILocationObject GetTarget(ILocationObject owner)
        {
            return ((CharacterModel)owner).EnemyTarget.Item;
        }
    }
}
