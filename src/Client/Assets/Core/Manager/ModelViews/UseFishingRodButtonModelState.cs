// PORTED_CLASS: Assets.Core.Manager.ModelViews.UseFishingRodButtonModelState
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Manager.ModelViews
{
    public class UseFishingRodButtonModelState : PriorityButtonModelState
    {
        // PORTED_RVA: 0x5855e04
        public string NibbllingLocationTriggerId { get; }

        // PORTED_RVA: 0x5855e0c
        public UseFishingRodButtonModelState(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            NibbllingLocationTriggerId = descrNode.GetString("nibbling_location_trigger", "");
        }

        // PORTED_RVA: 0x5855eac
        public override bool Up(BattleContext context, ILocationObject character)
        {
            bool result = base.Up(context, character);
            context.ManagerModelView.FishingDialogModelView.ReleaseRod();
            return result;
        }

        // PORTED_RVA: 0x5855ef4
        public override bool Push(BattleContext context, ILocationObject character)
        {
            bool result = base.Push(context, character);
            context.ManagerModelView.FishingDialogModelView.PushRod();
            return result;
        }

        // PORTED_RVA: 0x5855f3c
        public override bool Dispose(BattleContext context, ILocationObject character)
        {
            bool result = base.Dispose(context, character);
            context.ManagerModelView.FishingDialogModelView.ReleaseRod();
            return result;
        }

        // PORTED_RVA: 0x5855f84
        public override bool Check(BattleContext context, CharacterModel character)
        {
            return character.States["fishing"].Activated;
        }
    }
}
