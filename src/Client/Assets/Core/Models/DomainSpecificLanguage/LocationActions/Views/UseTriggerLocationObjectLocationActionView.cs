// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseTriggerLocationObjectLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.Triggers;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseTriggerLocationObjectLocationActionView : LocationActionView<UseTriggerLocationObjectLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x466300c
        public UseTriggerLocationObjectLocationActionView(GameManager manager, BattleController battleController, UseTriggerLocationObjectLocationAction action)
            : base(manager, battleController, action)
        {
            BunkerDoorTriggerController controller = (BunkerDoorTriggerController)battleController.LocationController.ObjectsCollection.LocationTriggers[Action.Target];
            controller.Open();
            controller.PlaySoundOpen();
        }

        // PORTED_RVA: 0x4663138
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
