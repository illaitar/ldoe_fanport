// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.EnterAction.RegionalEncounterLevelEnterAction
namespace Assets.Core.Game.GlobalMap.Models.EnterAction
{
    public class RegionalEncounterLevelEnterAction : global::Assets.Core.Game.GlobalMap.Models.EnterAction.DefaultEnterAction
    {
        public const string Type = "regional_encounter_level";

        // PORTED_RVA: 0x4850c20
        public RegionalEncounterLevelEnterAction(global::Assets.Core.Manager.GameManager manager)
            : base(manager)
        {
        }

        // PORTED_RVA: 0x4850c50
        public override void Do()
        {
            _manager.LoadingScreensManager.SetLocationScreen(true);
            global::Assets.Core.Models.Users.Player player = _manager.Player;
            global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement movement = player.GlobalMapMovement;
            global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription locationDescription = movement.GlobalMapLocationDescription;
            global::Assets.Core.Models.RegionalEncounters.RegionalEncountersModelProvider provider = player.RegionalEncountersModelProvider;
            provider.ReloadUnopenedActiveEncounterLevel(locationDescription.Id);
            int levelIndex = provider.GetActiveEncounterLevel(locationDescription.Id);
            movement.SetLocation(locationDescription, levelIndex, string.Empty);
            base.Do();
        }
    }
}
