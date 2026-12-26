// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.GradeUpBuildingButtonController
using System;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Manager;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Users;
using Client.Helpers;
using Client.Models.Builder.Building.UpgradeResolvers;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class GradeUpBuildingButtonController : IBuildingButtonController
    {
        private readonly ButtonContainer _gradeUpButton;
        private readonly IFurnitureBuilding _furniture;
        private readonly GameManager _manager;
        private readonly ButtonContainer _paintButton;
        private readonly UpgradeBuildingProvider _upgradeBuildingProvider;
        private readonly IBuilderModel _builderModel;
        private readonly Action<IBuilding> _onGradeAction;

        // PORTED_RVA: 0x5044a78
        public GradeUpBuildingButtonController(GameManager manager, InventoryUiController inventoryUiController, IBuilderModel builderModel, IFurnitureBuilding gradableContainerFurnitureBuilding, ButtonContainer gradeUpButton, Action<IBuilding> onGradeAction = null)
        {
            _manager = manager;
            _gradeUpButton = gradeUpButton;
            _paintButton = inventoryUiController != null ? inventoryUiController.Container.ChestPaintButton : null;
            _furniture = gradableContainerFurnitureBuilding;
            _builderModel = builderModel;
            _onGradeAction = onGradeAction;
            _upgradeBuildingProvider = new UpgradeBuildingProvider("GradeUpBuilding", manager, gradableContainerFurnitureBuilding, builderModel);
        }

        // PORTED_RVA: 0x5044be4
        public void Activate()
        {
            _gradeUpButton.Root.SetSafeActive(GetCanGradeUp());
            if (_paintButton != null)
            {
                _paintButton.Root.SetSafeActive(GetCanPaint());
            }

            if (_furniture == null)
            {
                return;
            }

            _gradeUpButton.Button.onClick.AddListener(OnChestGradeUpClick);
            _builderModel.BuilderEventsDispatcher.BuildingUpgraded += OnBuildingUpgraded;
        }

        // PORTED_RVA: 0x5044fc0
        private void OnBuildingUpgraded(IBuilding oldBuilding, IBuilding newBuilding)
        {
            if (_furniture == oldBuilding)
            {
                _onGradeAction?.Invoke(newBuilding);
            }
        }

        // PORTED_RVA: 0x5044df8
        private bool GetCanGradeUp()
        {
            if (_furniture == null || !GetBuildingUpgrader().Item1)
            {
                return false;
            }

            return CheckIsHome(_manager.Player);
        }

        // PORTED_RVA: 0x5044e38
        private bool GetCanPaint()
        {
            if (!_manager.References.FurnitureViews[_furniture.Description.Id].CanPaint)
            {
                return false;
            }

            return CheckIsHome(_manager.Player);
        }

        // PORTED_RVA: 0x5045194
        private static bool CheckIsHome(Player player)
        {
            return player.GlobalMapMovement.IsHomeLocation || player.GlobalMapMovement.GlobalMapLocationDescription.Id == "NewBase";
        }

        // PORTED_RVA: 0x50451b4
        private void OnChestGradeUpClick()
        {
            _upgradeBuildingProvider.ShowUpgradeDialog();
        }

        // PORTED_RVA: 0x5044ff0
        private ValueTuple<bool, IBuildingUpgraderDescription> GetBuildingUpgrader()
        {
            bool found = _manager.References.BuildingUpgraders.TryGetValue(_furniture.Description.UpgraderId, out IBuildingUpgraderDescription upgrader);
            return new ValueTuple<bool, IBuildingUpgraderDescription>(found, upgrader);
        }

        // PORTED_RVA: 0x50451cc
        public void Deactivate()
        {
            if (_furniture == null)
            {
                return;
            }

            _gradeUpButton.Button.onClick.RemoveListener(OnChestGradeUpClick);
            _builderModel.BuilderEventsDispatcher.BuildingUpgraded -= OnBuildingUpgraded;
        }
    }
}
