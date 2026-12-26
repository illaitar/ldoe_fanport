// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.BunkerDoorLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Location.Triggers;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class BunkerDoorLocationActionView : LocationActionView<UseTriggerLocationObjectLocationAction, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45f0608
        public BunkerDoorLocationActionView(GameManager manager, BattleController battleController, UseTriggerLocationObjectLocationAction action)
            : base(manager, battleController, action)
        {
            BunkerDoorTriggerController door = (BunkerDoorTriggerController)((BunkerBattleController)battleController).Doors[action.Target];
            door.Open();
            door.PlaySoundOpen();
        }

        // PORTED_RVA: 0x45f0764
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
