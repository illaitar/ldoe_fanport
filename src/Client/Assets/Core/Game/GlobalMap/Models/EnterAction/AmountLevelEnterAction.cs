// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.EnterAction.AmountLevelEnterAction
namespace Assets.Core.Game.GlobalMap.Models.EnterAction
{
    public class AmountLevelEnterAction : global::Assets.Core.Game.GlobalMap.Models.EnterAction.DefaultEnterAction
    {
        // PORTED_RVA: 0x4850318
        public AmountLevelEnterAction(global::Assets.Core.Manager.GameManager manager)
            : base(manager)
        {
        }

        // PORTED_RVA: 0x4850378
        public override void Do()
        {
            _manager.LoadingScreensManager.SetLocationScreen(true);
            global::Assets.Core.Models.Users.Player player = _manager.Player;
            global::Assets.Core.Models.GlobalMapMovementModel.GlobalMapMovement movement = player.GlobalMapMovement;
            global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription locationDescription = movement.GlobalMapLocationDescription;
            int levelIndex;
            if (!movement.IsFirstLocationEnter && locationDescription.UseLevelAmountOnlyFirstEnter)
            {
                levelIndex = movement.CurrentLevel;
            }
            else
            {
                string levelAmountId = locationDescription.LevelAmountId;
                global::Assets.Core.Models.Arguments.Arguments arguments = new global::Assets.Core.Models.Arguments.Arguments();
                arguments.AddEntity("global_map", _manager.LocationsManager.GlobalMap);
                levelIndex = (int)_manager.References.Amounts[levelAmountId].Amount.Generate(player, arguments);
            }
            movement.SetLocation(locationDescription, levelIndex, string.Empty);
            base.Do();
        }
    }
}
