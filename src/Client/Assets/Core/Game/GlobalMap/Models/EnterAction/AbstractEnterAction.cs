// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.EnterAction.AbstractEnterAction
namespace Assets.Core.Game.GlobalMap.Models.EnterAction
{
    public abstract class AbstractEnterAction : global::Assets.Core.Game.GlobalMap.Models.EnterAction.IEnterAction
    {
        protected readonly global::Assets.Core.Manager.GameManager _manager;

        // PORTED_RVA: 0x484fa70
        protected AbstractEnterAction(global::Assets.Core.Manager.GameManager manager)
        {
            _manager = manager;
        }

        public abstract void Do();
        public abstract void Dispose();

        // PORTED_RVA: 0x484faa0
        protected void LoadCurrentMapLocation()
        {
            _manager.LoadingScreensManager.SetLocationScreen(true);
            global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement globalMapMovement = _manager.Player.GlobalMapMovement;
            global::Assets.Core.Models.Users.LocationModel location = _manager.LocationsManager.GetLocation(globalMapMovement.GlobalMapLocationDescription.Id, globalMapMovement.CurrentLevel);
            global::Assets.Core.Models.Location.LocationViewDescription locationView = _manager.References.LocationsView[location.Description.Id];
            _manager.GameSceneManager.SwitchLevel(locationView.Scene, null);
        }
    }
}
