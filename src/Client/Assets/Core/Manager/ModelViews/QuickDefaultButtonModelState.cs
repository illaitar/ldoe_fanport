// PORTED_CLASS: Assets.Core.Manager.ModelViews.QuickDefaultButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class QuickDefaultButtonModelState : QuickEmptyButtonModelState
    {
        // PORTED_RVA: 0x5843c54
        public QuickDefaultButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5843cf4
        public override bool Check(BattleContext context, CharacterModel character)
        {
            if (base.Check(context, character))
            {
                return false;
            }

            return character.TaggedEquip[SlotTag].Stack.GetDescription().ThrowData == null;
        }
    }
}
