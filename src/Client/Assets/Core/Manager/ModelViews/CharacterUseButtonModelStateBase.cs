// PORTED_CLASS: Assets.Core.Manager.ModelViews.CharacterUseButtonModelStateBase
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public abstract class CharacterUseButtonModelStateBase : PriorityButtonModelState
    {
        // PORTED_RVA: 0x58393d8
        protected CharacterUseButtonModelStateBase(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x58393dc
        protected override ILocationObject GetTarget(ILocationObject owner)
        {
            return ((CharacterModel)owner).UseTarget.Item;
        }

        // PORTED_RVA: 0x5839454
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return true;
        }
    }
}
