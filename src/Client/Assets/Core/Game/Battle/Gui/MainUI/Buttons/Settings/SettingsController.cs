// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.Settings.SettingsController
using Assets.Core.Manager.ModelViews;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.Settings
{
    public sealed class SettingsController : UiPushButtonController
    {
        private SettingsContainer _settingsContainer;
        private SettingsNotifyController _notifyController;

        // PORTED_RVA: 0x4d13f40
        public override string KeyId => "settings_button";

        // PORTED_RVA: 0x4d13f80
        protected override void OnInit()
        {
            _settingsContainer = (SettingsContainer)Container;
            _notifyController = new SettingsNotifyController(_settingsContainer.SettingsNotifyContainer, Manager);
            _notifyController.Activate();
        }

        // PORTED_RVA: 0x4d14240
        protected override bool CheckCanBePerformed()
        {
            if (!base.CheckCanBePerformed())
            {
                return false;
            }

            if (Manager.ModelView.DialogsModel.IsChatShowed)
            {
                Manager.ModelView.DialogsModel.Dialogs.CloseSideChat();
                return false;
            }

            return true;
        }

        // PORTED_RVA: 0x4d14344
        protected override void StateDeactivated()
        {
            Manager.SoundManager.PlaySound("sounds/interface/main_click");
            Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("settings"));
        }

        // PORTED_RVA: 0x4d14440
        protected override void OnDispose()
        {
            _notifyController.Deactivate();
        }

        // PORTED_RVA: 0x4d14458
        public SettingsController()
        {
        }
    }
}
