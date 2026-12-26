// PORTED_CLASS: Assets.Core.Manager.ModelViews.QuickEmptyButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Manager.ModelViews
{
    public class QuickEmptyButtonModelState : ButtonModelState
    {
        // PORTED_RVA: 0x5843e60
        public string SlotTag { get; }

        // PORTED_RVA: 0x5843c58
        public QuickEmptyButtonModelState(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SlotTag = descrNode.GetString("slot", "");
        }

        // PORTED_RVA: 0x5843df8
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return character.TaggedEquip[SlotTag].Stack == null;
        }

        // PORTED_RVA: 0x5843e68
        public override bool Push(BattleContext context, ILocationObject character)
        {
            context.ManagerModelView.ActiveQuickSlotTag = SlotTag;
            return base.Push(context, character);
        }

        // PORTED_RVA: 0x5843eb8
        public override bool Up(BattleContext context, ILocationObject character)
        {
            context.ManagerModelView.ActiveQuickSlotTag = SlotTag;
            return base.Up(context, character);
        }
    }
}
