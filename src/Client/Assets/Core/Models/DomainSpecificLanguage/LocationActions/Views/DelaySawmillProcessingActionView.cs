// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DelaySawmillProcessingActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DelaySawmillProcessingActionView : LocationActionView<DelayLocationAction<DelayLocationActionDescription>, DelayRewardLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45ff208
        public DelaySawmillProcessingActionView(GameManager manager, BattleController battleController, DelayLocationAction<DelayLocationActionDescription> action)
            : base(manager, battleController, action)
        {
            battleController.Characters[action.Character].CharacterContainer.AnimatorController.DropTheBox(2);
        }

        // PORTED_RVA: 0x45ff340
        protected override void OnActionComplete(ILocationAction action)
        {
            if (string.IsNullOrEmpty(ViewDescription.Reward))
            {
                return;
            }

            global::Assets.Core.Models.Arguments.Arguments arguments = new global::Assets.Core.Models.Arguments.Arguments();
            arguments.AddEntity("location", BattleController.Location);
            Manager.References.Rewards[ViewDescription.Reward].Reward.Award(Manager.Player, arguments);
        }
    }
}
