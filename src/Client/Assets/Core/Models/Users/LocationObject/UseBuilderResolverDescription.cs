// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.UseBuilderResolverDescription
using System.Collections.Generic;
using Assets.Core.Game.Battle;
using Assets.Core.Models.States;

namespace Assets.Core.Models.Users.LocationObject
{
    public class UseBuilderResolverDescription : LocationActionResolverDescription
    {
        // PORTED_RVA: 0x6081d04
        public UseBuilderResolverDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x6081d08
        protected override string GetActionId(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            return "use_builder";
        }

        // PORTED_RVA: 0x6081d48
        protected override void ResolveAction(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            if (context.ManagerModelView.BattleUiModelView.UiSelection.Item == UiState.Builder)
            {
                return;
            }

            if (context.ManagerModelView.DialogsModel.Dialogs.CurrentDialog != null)
            {
                return;
            }

            IStates states = context.Player.Character.States;
            states.Activate("cancel_action");
            states.Activate("disable_actions");
            states.Deactivate("player_stealth");

            context.ManagerModelView.BattleUiModelView.UiSelection.Item = UiState.Builder;
        }
    }
}
