// PORTED_CLASS: Assets.Core.Game.Dialogs.HardMode.HardModeTerminalDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any.Tween;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.HardMode
{
    public sealed class HardModeTerminalDialog : DialogController
    {
        public HardModeTerminalContainer Container;
        private LocationModel _location;
        private IActionDescription _actionHardmode;
        private IActionDescription _actionHardmodeCancel;
        private Arguments _arguments;

        // PORTED_RVA: 0x4ffd35c
        public override string DialogId => "hard_mode_terminal";

        // PORTED_RVA: 0x4ffd39c
        protected override void OnInit()
        {
            Container.CloseButton.onClick.AddListener(OnCloseClick);
            Container.ExitButton.onClick.AddListener(OnCancelClick);
            Container.ConfirmButton.onClick.AddListener(OnConfirmClick);
            _location = Manager.LocationsManager.Current;
            _arguments = new Arguments();
            _arguments.AddEntity("global_map", Manager.LocationsManager.GlobalMap);
            _arguments.Set<IEntity>("location", _location);
        }

        // PORTED_RVA: 0x4ffd5b0
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x4ffd5c8
        protected override void OnShow()
        {
            Container.Root.SetActive(true);
            Container.CanvasGroup.interactable = true;
            HardModeTerminalViewDescription viewDescription = new HardModeTerminalViewDescription(DialogDescription.Params);
            Container.CaptionLabel.SetTerm(viewDescription.CaptionLabel);
            Container.DescriptionLabel.SetTerm(viewDescription.DescriptionLabel);
            Container.StatusLabel.SetTerm(viewDescription.StatusLabel);
            Container.ConfirmLabel.SetTerm(viewDescription.ConfirmLabel);
            Container.ExitLabel.SetTerm(viewDescription.ExitLabel);
            _actionHardmode = Manager.References.Actions[viewDescription.ActionId];
            if (!string.IsNullOrEmpty(viewDescription.CancelActionId))
            {
                _actionHardmodeCancel = Manager.References.Actions[viewDescription.CancelActionId];
            }

            Container.BarAnimation.Duration = viewDescription.BarFillDuration;
            bool canUse = _actionHardmode.Check(Player, _arguments);
            Container.BarGo.SetSafeActive(false);
            Container.StatusPanelGo.SetSafeActive(!canUse);
            Container.ExitButtonGo.SetSafeActive(canUse);
            Container.ConfirmButtonGo.SetSafeActive(canUse);
        }

        // PORTED_RVA: 0x4ffdac8
        protected override void OnHide()
        {
            _actionHardmode = null;
            _actionHardmodeCancel = null;
            Container.CanvasGroup.interactable = true;
            Container.BarAnimation.StopAndReset();
            Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x4ffdb50
        private void OnConfirmClick()
        {
            if (_actionHardmode == null || !_actionHardmode.Check(Player, _arguments))
            {
                return;
            }

            _actionHardmode.Make(Player, _arguments);
            Container.BarGo.SetSafeActive(true);
            Container.ExitButtonGo.SetSafeActive(false);
            Container.ConfirmButtonGo.SetSafeActive(false);
            Container.CanvasGroup.interactable = false;
            Manager.SoundManager.PlaySound("sounds_interface_key_beep");
            Container.BarAnimation.AddOnFinish(_ =>
            {
                Container.CanvasGroup.interactable = true;
                Container.BarGo.SetSafeActive(false);
                Container.StatusPanelGo.SetSafeActive(true);
                Manager.SoundManager.PlaySound(GetAlarmSound(_location));
            });
            Container.BarAnimation.Play();

            static string GetAlarmSound(LocationModel location)
            {
                return location.Id == "police_station"
                    ? "sounds_police_station_siren"
                    : "sounds_bunker_hard_mode_alarm";
            }
        }

        // PORTED_RVA: 0x4ffddd0
        private void OnCancelClick()
        {
            if (_actionHardmodeCancel != null && _actionHardmodeCancel.Check(Player, _arguments))
            {
                _actionHardmodeCancel.Make(Player, _arguments);
            }

            if (Container.BarAnimation.IsPlaying)
            {
                return;
            }

            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x4ffdf2c
        private void OnCloseClick()
        {
            if (Container.BarAnimation.IsPlaying)
            {
                return;
            }

            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x4ffdf60
        protected override void OnNativeReturn()
        {
            OnCloseClick();
        }

        // PORTED_RVA: 0x4ffdf64
        protected override void OnDispose()
        {
            Container.CloseButton.onClick.RemoveListener(OnCloseClick);
            Container.ExitButton.onClick.RemoveListener(OnCancelClick);
            Container.ConfirmButton.onClick.RemoveListener(OnConfirmClick);
            _actionHardmode = null;
            _actionHardmodeCancel = null;
            Container.CanvasGroup.interactable = true;
            Container.BarAnimation.Stop();
        }

        // PORTED_RVA: 0x4ffe10c
        public HardModeTerminalDialog()
        {
        }
    }
}
