// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.PcPauseMenuDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using Assets.Core.Game.Dialogs.PcVersion.Descriptions;
using Assets.Core.Models.PcSettings;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.PcVersion
{
    public class PcPauseMenuDialog : DialogController
    {
        private const string _confirmActionModalDialogId = "confirm_action_in_pause_menu";

        [SerializeField]
        private PcPauseMenuDialogContainer _container;
        private PcSettingsMenuController _settingsMenuController;
        private PcPauseMenuDialogDescription _description;
        private PcSettingsModels _settingsModels;
        private Coroutine _changeSelfVisibilityRoutine;
        private YieldInstruction _waitForSelfAlphaAnimation;
        private bool _inited;

        // PORTED_RVA: 0x4f00d88
        public override string DialogId => "pc_pause_menu_dialog";

        // PORTED_RVA: 0x4f00dc8
        protected override void OnInit()
        {
            InitButtons(_container);
            _description = Manager.References.PcPauseMenuDialogDescription;
            _waitForSelfAlphaAnimation = new WaitForSeconds(_container.PauseMenuAnimation.Duration);
            _settingsModels = Manager.Player.PcSettingsModels;
            _settingsMenuController = new PcSettingsMenuController(
                Manager,
                _settingsModels,
                _container.SettingsMenuContainer,
                _description.SettingsDescription,
                _confirmActionModalDialogId);
            _settingsMenuController.Init();
            _inited = true;
        }

        // PORTED_RVA: 0x4f00f54
        private void InitButtons(PcPauseMenuDialogContainer container)
        {
            container.ContinueButton.onClick.AddListener(OnContinueButtonPressed);
            container.ExitGameButton.onClick.AddListener(OnExitButtonPressed);
            container.OpenSettingsButton.onClick.AddListener(OnOpenSettingsButtonPressed);
        }

        // PORTED_RVA: 0x4f01368
        protected override void OnShow()
        {
            if (_changeSelfVisibilityRoutine != null)
            {
                StopCoroutine(_changeSelfVisibilityRoutine);
            }
            _changeSelfVisibilityRoutine = StartCoroutine(ShowRoutine(_container));
            _settingsMenuController.OnShow();
        }

        // PORTED_RVA: 0x4f013d0
        // PORTED_RVA: 0x4f01b9c
        // PORTED_RVA: 0x4f01ba0
        // PORTED_RVA: 0x4f01c88
        // PORTED_RVA: 0x4f01c90
        // PORTED_RVA: 0x4f01cc8
        private IEnumerator ShowRoutine(PcPauseMenuDialogContainer container)
        {
            container.PauseMenuState.SetState("Active");
            container.PauseMenuAnimation.Play();
            yield return _waitForSelfAlphaAnimation;
            _changeSelfVisibilityRoutine = null;
        }

        // PORTED_RVA: 0x4f01500
        protected override void OnHide()
        {
            if (_changeSelfVisibilityRoutine != null)
            {
                StopCoroutine(_changeSelfVisibilityRoutine);
            }
            _changeSelfVisibilityRoutine = StartCoroutine(HideRoutine(_container));
            _settingsMenuController.OnHide();
        }

        // PORTED_RVA: 0x4f01574
        // PORTED_RVA: 0x4f01a6c
        // PORTED_RVA: 0x4f01a70
        // PORTED_RVA: 0x4f01b54
        // PORTED_RVA: 0x4f01b5c
        // PORTED_RVA: 0x4f01b94
        private IEnumerator HideRoutine(PcPauseMenuDialogContainer container)
        {
            container.PauseMenuAnimation.PlayInvert();
            yield return _waitForSelfAlphaAnimation;
            container.PauseMenuState.SetState("Inactive");
            _changeSelfVisibilityRoutine = null;
        }

        // PORTED_RVA: 0x4f01614
        private void OnContinueButtonPressed()
        {
            CloseDialog();
            _settingsModels.SaveAllSettings();
        }

        // PORTED_RVA: 0x4f0163c
        private void OnOpenSettingsButtonPressed()
        {
            if (_container.SettingsMenuContainer.SettingsMenuInteractableState.State != 1)
            {
                _settingsMenuController.Show();
            }
            else
            {
                _settingsMenuController.Hide();
            }
        }

        // PORTED_RVA: 0x4f017d8
        private void OnExitButtonPressed()
        {
            PauseMenuConfirmModalDialogController dialog = Manager.ModelView.DialogsModel.OverlayDialogs.Get<PauseMenuConfirmModalDialogController>(_confirmActionModalDialogId);
            dialog.Setup(_description.ConfirmExitDialog, OnExitGameConfirm);
            dialog.Show();
        }

        // PORTED_RVA: 0x4f018f8
        private void OnExitGameConfirm()
        {
            _settingsModels.SaveAllSettings();
            Manager.CallApplicationQuit();
        }

        // PORTED_RVA: 0x4f01928
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x4f01930
        protected override GameObject GetRoot() => _container.gameObject;

        // PORTED_RVA: 0x4f01948
        protected override void OnDispose()
        {
            if (_inited)
            {
                DisposeButtons(_container);
                _settingsMenuController.Dispose();
                _inited = false;
            }
        }

        // PORTED_RVA: 0x4f0197c
        private void DisposeButtons(PcPauseMenuDialogContainer dialogContainer)
        {
            dialogContainer.ExitGameButton.onClick.RemoveAllListeners();
            dialogContainer.ContinueButton.onClick.RemoveAllListeners();
            dialogContainer.OpenSettingsButton.onClick.RemoveAllListeners();
        }

        // PORTED_RVA: 0x4f01a64
        public PcPauseMenuDialog()
        {
        }
    }
}
