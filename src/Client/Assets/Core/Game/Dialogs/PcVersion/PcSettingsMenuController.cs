// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.PcSettingsMenuController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using Assets.Core.Game.Dialogs.PcVersion.Descriptions;
using Assets.Core.Manager;
using Assets.Core.Models.PcSettings;
using Core.Game.Input.View;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.PcVersion
{
    public class PcSettingsMenuController
    {
        private enum SettingsMenuState
        {
            MainSettingsOpened = 0,
            ControlsSettingsOpened = 1,
        }

        private readonly GameManager _manager;
        private readonly PcSettingsMenuContainer _container;
        private readonly PcMainSettingsController _mainSettingsController;
        private readonly PcControlsSettingsController _controlsSettingsController;
        private Coroutine _menuChangeAnimationRoutine;
        private Coroutine _settingsMenuAnimationRoutine;
        private YieldInstruction _waitForMenuChange;
        private YieldInstruction _waitForSettingsAnimation;
        private SettingsMenuState _state;

        // PORTED_RVA: 0x4f01094
        public PcSettingsMenuController(
            GameManager manager,
            PcSettingsModels settingsModels,
            PcSettingsMenuContainer container,
            PcPauseMenuSettingsDescription description,
            string modalDialogId)
        {
            _manager = manager;
            _container = container;
            _mainSettingsController = new PcMainSettingsController(
                manager,
                settingsModels,
                _container.MainSettingsContainer,
                description.MainSettingsDescription,
                modalDialogId);
            _controlsSettingsController = new PcControlsSettingsController(
                manager,
                _container.ControlsSettingsContainer,
                modalDialogId);
            _waitForMenuChange = new WaitForSeconds(container.MainSettingsAlphaAnimation.Duration);
            _waitForSettingsAnimation = new WaitForSeconds(container.SettingsMenuAlphaAnimation.Duration);
        }

        // PORTED_RVA: 0x4f01254
        public void Init()
        {
            _container.OpenMainSettingsButton.onClick.AddListener(OpenMainSettings);
            _container.OpenControlsSettingsButton.onClick.AddListener(OpenControlsSettings);
            _mainSettingsController.Init();
            _controlsSettingsController.Init();
        }

        // PORTED_RVA: 0x4f01694
        public void Show()
        {
            if (_settingsMenuAnimationRoutine != null)
            {
                _manager.StopCoroutine(_settingsMenuAnimationRoutine);
                _settingsMenuAnimationRoutine = null;
            }
            _settingsMenuAnimationRoutine = _manager.StartCoroutine(ShowRoutine(_container));
            SetInitialState(_container);
        }

        // PORTED_RVA: 0x4f01714
        public void Hide()
        {
            if (_settingsMenuAnimationRoutine != null)
            {
                _manager.StopCoroutine(_settingsMenuAnimationRoutine);
                _settingsMenuAnimationRoutine = null;
            }
            _settingsMenuAnimationRoutine = _manager.StartCoroutine(HideRoutine(_container));
        }

        // PORTED_RVA: 0x4f01458
        public void OnShow()
        {
            if (_settingsMenuAnimationRoutine != null)
            {
                _manager.StopCoroutine(_settingsMenuAnimationRoutine);
                _settingsMenuAnimationRoutine = null;
            }
            _container.SettingsMenuInteractableState.SetState("Inactive");
            _container.SettingsMenuCanvasGroup.alpha = 0f;
        }

        // PORTED_RVA: 0x4f015fc
        public void OnHide()
        {
            _controlsSettingsController.CancelRebinding();
        }

        // PORTED_RVA: 0x4f01d68
        private void SetInitialState(PcSettingsMenuContainer container)
        {
            container.SettingsMenuInteractableState.SetState("Active");
            container.ControlsSettingsSelection.State = 0;
            container.ControlsSettingsState.SetState("Inactive");
            container.ControlsSettingsContainer.CanvasGroup.alpha = 0f;
            container.MainSettingsSelection.State = 1;
            container.MainSettingsState.SetState("Active");
            container.MainSettingsContainer.CanvasGroup.alpha = 1f;
            _state = SettingsMenuState.MainSettingsOpened;
        }

        // PORTED_RVA: 0x4f01f04
        private void OpenMainSettings()
        {
            if (_state != SettingsMenuState.MainSettingsOpened)
            {
                if (_menuChangeAnimationRoutine != null)
                {
                    _manager.StopCoroutine(_menuChangeAnimationRoutine);
                    _menuChangeAnimationRoutine = null;
                }
                _menuChangeAnimationRoutine = _container.StartCoroutine(OpenMainSettingsRoutine(_container));
                _state = SettingsMenuState.MainSettingsOpened;
            }
        }

        // PORTED_RVA: 0x4f01f8c
        // PORTED_RVA: 0x4f02014
        // PORTED_RVA: 0x4f024c4
        // PORTED_RVA: 0x4f024c8
        // PORTED_RVA: 0x4f02644
        // PORTED_RVA: 0x4f0264c
        // PORTED_RVA: 0x4f02684
        private IEnumerator OpenMainSettingsRoutine(PcSettingsMenuContainer container)
        {
            container.ControlsSettingsSelection.State = 0;
            container.MainSettingsSelection.State = 1;
            container.MainSettingsState.SetState("Active");
            container.MainSettingsAlphaAnimation.Play();
            container.ControlsSettingsAlphaAnimation.PlayInvert();
            yield return _waitForMenuChange;
            container.ControlsSettingsState.SetState("Inactive");
            _menuChangeAnimationRoutine = null;
        }

        // PORTED_RVA: 0x4f0203c
        private void OpenControlsSettings()
        {
            if (_state != SettingsMenuState.ControlsSettingsOpened)
            {
                if (_menuChangeAnimationRoutine != null)
                {
                    _manager.StopCoroutine(_menuChangeAnimationRoutine);
                    _menuChangeAnimationRoutine = null;
                }
                _menuChangeAnimationRoutine = _container.StartCoroutine(OpenControlsSettingsRoutine(_container));
                _state = SettingsMenuState.ControlsSettingsOpened;
            }
        }

        // PORTED_RVA: 0x4f020cc
        // PORTED_RVA: 0x4f02154
        // PORTED_RVA: 0x4f022fc
        // PORTED_RVA: 0x4f02300
        // PORTED_RVA: 0x4f0247c
        // PORTED_RVA: 0x4f02484
        // PORTED_RVA: 0x4f024bc
        private IEnumerator OpenControlsSettingsRoutine(PcSettingsMenuContainer container)
        {
            container.ControlsSettingsSelection.State = 1;
            container.MainSettingsSelection.State = 0;
            container.ControlsSettingsState.SetState("Active");
            container.ControlsSettingsAlphaAnimation.Play();
            container.MainSettingsAlphaAnimation.PlayInvert();
            yield return _waitForMenuChange;
            container.MainSettingsState.SetState("Inactive");
            _menuChangeAnimationRoutine = null;
        }

        // PORTED_RVA: 0x4f01ce0
        // PORTED_RVA: 0x4f0217c
        // PORTED_RVA: 0x4f0268c
        // PORTED_RVA: 0x4f02690
        // PORTED_RVA: 0x4f02778
        // PORTED_RVA: 0x4f02780
        // PORTED_RVA: 0x4f027b8
        private IEnumerator ShowRoutine(PcSettingsMenuContainer container)
        {
            container.SettingsMenuInteractableState.SetState("Active");
            container.SettingsMenuAlphaAnimation.Play();
            yield return _waitForSettingsAnimation;
            _settingsMenuAnimationRoutine = null;
        }

        // PORTED_RVA: 0x4f01e7c
        // PORTED_RVA: 0x4f021a4
        // PORTED_RVA: 0x4f021cc
        // PORTED_RVA: 0x4f021d0
        // PORTED_RVA: 0x4f022b4
        // PORTED_RVA: 0x4f022bc
        // PORTED_RVA: 0x4f022f4
        private IEnumerator HideRoutine(PcSettingsMenuContainer container)
        {
            container.SettingsMenuAlphaAnimation.PlayInvert();
            yield return _waitForSettingsAnimation;
            container.SettingsMenuInteractableState.SetState("Inactive");
            _settingsMenuAnimationRoutine = null;
        }

        // PORTED_RVA: 0x4f019d8
        public void Dispose()
        {
            if (_menuChangeAnimationRoutine != null)
            {
                _container.StopCoroutine(_menuChangeAnimationRoutine);
                _menuChangeAnimationRoutine = null;
            }
            if (_settingsMenuAnimationRoutine != null)
            {
                _manager.StopCoroutine(_settingsMenuAnimationRoutine);
                _settingsMenuAnimationRoutine = null;
            }
            _mainSettingsController.Dispose();
            _controlsSettingsController.Dispose();
        }
    }
}
