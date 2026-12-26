// PORTED_CLASS: Assets.Core.Manager.ModelViews.QuickUseDpadButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class QuickUseDpadButtonModelState : QuickDefaultButtonModelState
    {
        // PORTED_RVA: 0x5844b3c
        public QuickUseDpadButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5844b40
        public override bool Check(BattleContext context, CharacterModel character)
        {
            if (character.TaggedEquip[SlotTag].IsEmpty())
            {
                return false;
            }

            return character.TaggedEquip[SlotTag].Stack.GetDescription().ThrowData != null;
        }

        // PORTED_RVA: 0x5844c58
        protected override ILocationObject GetTarget(ILocationObject owner)
        {
            return ((CharacterModel)owner).EnemyTarget.Item;
        }
    }
}
