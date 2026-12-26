// PORTED_CLASS: Assets.Core.Game.GlobalMap.MapUI.Buttons.CreateBaseButton.CreateBaseButtonController
using System.Collections.Generic;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Manager.ModelViews;

namespace Assets.Core.Game.GlobalMap.MapUI.Buttons.CreateBaseButton
{
    public class CreateBaseButtonController : UiPushButtonController
    {
        // PORTED_RVA: 0x48557a4
        public override string KeyId => "create_base_button";

        // PORTED_RVA: 0x48557e4
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x48557e8
        protected override void StateDeactivated()
        {
            OnButtonClick();
        }

        // PORTED_RVA: 0x48557ec
        private void OnButtonClick()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            CustomNotifyDialog customNotifyDialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<CustomNotifyDialog>("custom_notify");
            if (!customNotifyDialog.IsShow)
            {
                customNotifyDialog.AddOnConfirm(OnConfirm);
                customNotifyDialog.Setup("new_base_notify_dialog");
                customNotifyDialog.Show();
                Manager.AnalyticsManager.BuildNewBaseButtonClick();
            }
        }

        // PORTED_RVA: 0x485595c
        private void OnConfirm(bool result)
        {
            if (result)
            {
                Manager.ModelView.DialogsModel.ShowDialogAsync(new DialogParams("craft", new Dictionary<string, object>
                {
                    { "recipe_id", "recipe_072" }
                }));
            }
        }

        // PORTED_RVA: 0x4855ac0
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x4855ac4
        public CreateBaseButtonController()
        {
        }
    }
}
