// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.NotificationPanel.NotificationPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.NotificationPanel
{
    public class NotificationPanelController : global::Assets.Core.Any.BaseCoreController
    {
        private readonly global::Assets.Core.Game.UI.State.StateElementBase _notificationPanelState;
        private readonly global::Assets.Core.Models.Entity.EntityContext _context;
        private const int MainMode = 0;
        private const int BuilderMode = 1;

        // PORTED_RVA: 0x4cd0f70
        public NotificationPanelController(global::Assets.Core.Game.UI.State.StateElementBase notificationPanelState, global::Assets.Core.Models.Entity.EntityContext context)
        {
            _notificationPanelState = notificationPanelState;
            _context = context;
        }

        // PORTED_RVA: 0x4cd0fb4
        protected override void OnActivate()
        {
            SwitchMode(global::Assets.Core.Game.Battle.UiState.Main);
            _context.ModelView.BattleUiModelView.UiSelection.Selected += OnBattleUiModelViewSelected;
        }

        // PORTED_RVA: 0x4cd1134
        private void OnBattleUiModelViewSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Battle.UiState> self, global::Assets.Core.Game.Battle.UiState oldState, global::Assets.Core.Game.Battle.UiState newState)
        {
            SwitchMode(newState);
        }

        // PORTED_RVA: 0x4cd10a0
        private void SwitchMode(global::Assets.Core.Game.Battle.UiState uiState)
        {
            if (uiState == global::Assets.Core.Game.Battle.UiState.Builder)
            {
                _notificationPanelState.State = BuilderMode;
            }
            else
            {
                _notificationPanelState.State = MainMode;
            }
        }

        // PORTED_RVA: 0x4cd113c
        protected override void OnDeactivate()
        {
            _context.ModelView.BattleUiModelView.UiSelection.Selected -= OnBattleUiModelViewSelected;
        }
    }
}
