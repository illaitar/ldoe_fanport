// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.TransportControlButtonsController
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    public class TransportControlButtonsController : ControllerBase
    {
        public TransportControlButtonsContainer Container;
        private IDpadProducer _dpadProducer;
        private bool _shown;
        private ButtonViewModelController _buttonViewModelController;
        private ButtonViewModelController _activeModuleViewModelController;
        private ButtonViewModelController _turretModuleViewModelController;
        private ButtonViewModelController _harpoonModuleViewModelController;
        private ButtonViewModelController _quickButtonViewModelController;
        private ButtonViewModelController _secondQuickButtonViewModelController;

        // PORTED_RVA: 0x4cead7c
        public void Init(GameManager manager, BattleController battleController, IDpadProducer dpadProducer)
        {
            _dpadProducer = dpadProducer;

            ButtonViewModel speedLimitViewModel = manager.ModelView.UiButtonsModelView.GetButton<ButtonViewModel>(Container.SpeedLimitController.KeyId);
            _buttonViewModelController = new ButtonViewModelController(
                speedLimitViewModel,
                Container.SpeedLimitController.Container,
                battleController.BattleContext,
                battleController,
                battleController.BattleContext.Player.Character);
            Container.SpeedLimitController.Init(manager, speedLimitViewModel);

            foreach (ControlButtonGroup buttonGroup in Container.ButtonsControllers)
            {
                buttonGroup.Controller.Init(manager, null);
            }

            ButtonViewModel activeModuleViewModel = manager.ModelView.UiButtonsModelView.GetButton<ButtonViewModel>(Container.ActiveModuleController.KeyId);
            _activeModuleViewModelController = new ButtonViewModelController(
                activeModuleViewModel,
                Container.ActiveModuleController.Container,
                battleController.BattleContext,
                battleController,
                battleController.BattleContext.Player.Character);
            Container.ActiveModuleController.Init(manager, activeModuleViewModel);

            ButtonViewModel turretModuleViewModel = manager.ModelView.UiButtonsModelView.GetButton<ButtonViewModel>(Container.TurretModuleController.KeyId);
            _turretModuleViewModelController = new ButtonViewModelController(
                turretModuleViewModel,
                Container.TurretModuleController.Container,
                battleController.BattleContext,
                battleController,
                battleController.BattleContext.Player.Character);
            Container.TurretModuleController.Init(manager, turretModuleViewModel);

            ButtonViewModel harpoonModuleViewModel = manager.ModelView.UiButtonsModelView.GetButton<ButtonViewModel>(Container.HarpoonModuleController.KeyId);
            _harpoonModuleViewModelController = new ButtonViewModelController(
                harpoonModuleViewModel,
                Container.HarpoonModuleController.Container,
                battleController.BattleContext,
                battleController,
                battleController.BattleContext.Player.Character);
            Container.HarpoonModuleController.Init(manager, harpoonModuleViewModel);

            ButtonViewModel quickButtonViewModel = manager.ModelView.UiButtonsModelView.GetButton<ButtonViewModel>(Container.QuickButtonController.KeyId);
            _quickButtonViewModelController = new ButtonViewModelController(
                quickButtonViewModel,
                Container.QuickButtonController.Container,
                battleController.BattleContext,
                battleController,
                battleController.BattleContext.Player.Character);
            Container.QuickButtonController.Init(manager, quickButtonViewModel);

            ButtonViewModel secondQuickButtonViewModel = manager.ModelView.UiButtonsModelView.GetButton<ButtonViewModel>(Container.SecondQuickButtonController.KeyId);
            _secondQuickButtonViewModelController = new ButtonViewModelController(
                secondQuickButtonViewModel,
                Container.SecondQuickButtonController.Container,
                battleController.BattleContext,
                battleController,
                battleController.BattleContext.Player.Character);
            Container.SecondQuickButtonController.Init(manager, secondQuickButtonViewModel);

            UpdatePanel(LdoePlayerPrefs.GetInt("bike_controls", 0));
        }

        // PORTED_RVA: 0x4ceb45c
        public void Show(string transportType)
        {
            _shown = true;
            Container.SpeedLimitController.gameObject.SetActive(transportType != "atv");
        }

        // PORTED_RVA: 0x4ceb4e8
        private void Update()
        {
            if (!_shown)
            {
                return;
            }

            Vector2 direction = Vector2.zero;
            foreach (ControlButtonGroup buttonGroup in Container.ButtonsControllers)
            {
                if (buttonGroup.Controller.Pressed)
                {
                    direction += buttonGroup.Direction;
                }
            }

            _dpadProducer.Add(direction, 0f);
        }

        // PORTED_RVA: 0x4ceb434
        public void UpdatePanel(int newitemId)
        {
            Container.State.State = newitemId;
        }

        // PORTED_RVA: 0x4ceb6e8
        public void Hide()
        {
            _shown = false;
            foreach (ControlButtonGroup buttonGroup in Container.ButtonsControllers)
            {
                buttonGroup.Controller.Reset();
            }
        }

        // PORTED_RVA: 0x4ceb82c
        public override void Dispose()
        {
            _buttonViewModelController.Dispose();
            Container.SpeedLimitController.Dispose();
            foreach (ControlButtonGroup buttonGroup in Container.ButtonsControllers)
            {
                buttonGroup.Controller.Dispose();
            }

            _activeModuleViewModelController.Dispose();
            Container.ActiveModuleController.Dispose();
            _turretModuleViewModelController.Dispose();
            Container.TurretModuleController.Dispose();
            _harpoonModuleViewModelController.Dispose();
            Container.HarpoonModuleController.Dispose();
            _quickButtonViewModelController.Dispose();
            Container.QuickButtonController.Dispose();
            _secondQuickButtonViewModelController.Dispose();
            Container.SecondQuickButtonController.Dispose();
            _dpadProducer = null;
        }

        // PORTED_RVA: 0x4cebabc
        public TransportControlButtonsController()
        {
        }
    }
}
