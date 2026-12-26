// PORTED_CLASS: Assets.Core.Manager.ModelViews.TimeStackAttackButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class TimeStackAttackButtonModelState : PriorityButtonModelState
    {
        // PORTED_RVA: 0x584ffe4
        public TimeStackAttackButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x584ffec
        public override bool Check(BattleContext context, CharacterModel character)
        {
            if (character.WeaponStack is WeaponTimeInventoryStack)
            {
                return SelectionCheck(context, character, PushResolverIds);
            }

            return false;
        }

        // PORTED_RVA: 0x58500a8
        protected override ILocationObject GetTarget(ILocationObject owner)
        {
            return ((CharacterModel)owner).EnemyTarget.Item;
        }
    }
}
