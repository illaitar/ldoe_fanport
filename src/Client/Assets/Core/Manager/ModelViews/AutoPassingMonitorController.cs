// PORTED_CLASS: Assets.Core.Manager.ModelViews.AutoPassingMonitorController
using Assets.Core.Game.Dialogs.GoToLocation;
using Assets.Core.Game.GlobalMap.Models;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.PlayerInventories;

namespace Assets.Core.Manager.ModelViews
{
    public class AutoPassingMonitorController
    {
        private readonly GameManager _manager;
        private readonly IServerCommandModel _commandModel;
        private readonly IInventories _autoPassingInventories;
        private readonly LocationAutoPassingModel _autoPassingModel;
        private readonly GlobalMapDescription _globalMapDescription;

        // PORTED_RVA: 0x58364fc
        public AutoPassingMonitorController(GameManager gameManager)
        {
            _manager = gameManager;
            _commandModel = _manager.Player.ServerCommandModel;
            _autoPassingModel = _manager.Player.GlobalMapMovement.LocationAutopassingModel;
            _globalMapDescription = _manager.Player.GlobalMapMovement.GlobalMapDescription;
            _autoPassingInventories = _manager.Player.Get<PlayerInventoriesModel>("player_inventories").Get(_globalMapDescription.AutoPassingPlayerInventory);
        }

        // PORTED_RVA: 0x5836644
        public void Init()
        {
            if (!_autoPassingInventories.IsEmpty())
            {
                ShowAutoPassingRewardDialog(_autoPassingModel);
            }

            Attach();
        }

        // PORTED_RVA: 0x5836964
        private void OnActionClear()
        {
            if (!_autoPassingInventories.IsEmpty())
            {
                ShowAutoPassingRewardDialog(_autoPassingModel);
            }
        }

        // PORTED_RVA: 0x5836a24
        private void OnAutoPassingComplete()
        {
            if (!_autoPassingInventories.IsEmpty())
            {
                ShowAutoPassingRewardDialog(_autoPassingModel);
            }
        }

        // PORTED_RVA: 0x5836700
        private void ShowAutoPassingRewardDialog(LocationAutoPassingModel model)
        {
            if (string.IsNullOrEmpty(model.LastLocation))
            {
                return;
            }

            if (!_globalMapDescription.Locations.TryGetValue(model.LastLocation, out var locationDescription))
            {
                return;
            }

            var dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<AutoPassingRewardDialog>("autopassing_reward");
            dialog.Setup(locationDescription, model);
            dialog.Show();
        }

        // PORTED_RVA: 0x5836804
        private void Attach()
        {
            if (_commandModel == null)
            {
                return;
            }

            _commandModel.OnActionClear += OnActionClear;
            _manager.Player.GlobalMapMovement.AutoPassingComplete += OnAutoPassingComplete;
        }

        // PORTED_RVA: 0x5836ae4
        private void Detach()
        {
            if (_commandModel == null)
            {
                return;
            }

            _commandModel.OnActionClear -= OnActionClear;
            _manager.Player.GlobalMapMovement.AutoPassingComplete -= OnAutoPassingComplete;
        }

        // PORTED_RVA: 0x5836c44
        public void Dispose()
        {
            Detach();
        }
    }
}
