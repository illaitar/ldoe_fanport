// PORTED_CLASS: Assets.Core.Manager.ModelViews.QuickUseDroneActiveButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class QuickUseDroneActiveButtonModelState : QuickUseDroneDefaultButtonModelState
    {
        // PORTED_RVA: 0x584531c
        public QuickUseDroneActiveButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5845324
        public override bool Check(BattleContext context, CharacterModel character)
        {
            if (TryGetDroneStack(character.TaggedEquip[SlotTag], out var stack) && stack.DurabilityStackDescription.ThrowData != null)
            {
                return IsDroneActivated(character);
            }

            return false;
        }

        // PORTED_RVA: 0x5845704
        protected override ILocationObject GetTarget(ILocationObject owner)
        {
            return ((CharacterModel)owner).EnemyTarget.Item;
        }
    }
}
