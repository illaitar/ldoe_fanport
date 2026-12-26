using System.Collections.Generic;
using Assets.Core.Game.Battle.InputModule;
using Assets.Core.Game.Dialogs.PcVersion;
using Assets.Core.Manager;
using Extensions;
using UnityEngine.InputSystem;

namespace Core.Game.Input.View
{
    public class PcControlsSettingsController
    {
        private readonly PcControlsPanelContainer _container;
        private readonly GameManager _manager;
        private readonly InputRebinder _inputRebinder;
        private readonly Dictionary<string, ControlsGroupViewDescription> _viewDescriptions;
        private const int _defaultControlButtonState = 0;
        private const int _waitingForInputState = 1;
        private readonly string _confirmActionModalDialogId;
        private PcControlButtonContainer _ongoingRebindingContainer;

        private bool RebindingInProcess => _ongoingRebindingContainer != null;

        public PcControlsSettingsController(GameManager manager, PcControlsPanelContainer container, string confirmActionModalDialogId)
        {
            _manager = manager;
            _container = container;
            _inputRebinder = manager.InputController.PcInputSettings.InputRebinder;
            _viewDescriptions = manager.References.PcPauseMenuDialogDescription.SettingsDescription.ControlsSettingsDescription.ControlsGroupsViewDescriptions;
            _confirmActionModalDialogId = confirmActionModalDialogId;
        }

        public void Init()
        {
            InitControlButtons(_manager, _container, _viewDescriptions);
            _container.ResetToDefaultsButton.onClick.AddListener(OnResetToDefaultsButtonPressed);
            _container.ResetToDefaultsButton.interactable = !_manager.InputController.PcInputSettings.AllSettingsDefault();
            Attach();
        }

        public void CancelRebinding()
        {
            if (RebindingInProcess)
            {
                _inputRebinder.CancelRebinding();
            }
        }

        private void Attach()
        {
            _inputRebinder.RebindingStopped += OnRebindingStopped;
            _inputRebinder.BindingsReset += OnBindingsReset;
            _manager.InputController.PcInputSettings.ControlDeviceSettings.DeviceSwitched += OnDeviceSwitched;
        }

        private void InitControlButtons(GameManager manager, PcControlsPanelContainer container, Dictionary<string, ControlsGroupViewDescription> viewDescriptions)
        {
            foreach (PcControlsGroupContainer groupContainer in container.ControlsGroupContainers)
            {
                foreach (PcControlButtonContainer buttonContainer in groupContainer.ButtonContainers)
                {
                    PcControlButtonContainer capturedButton = buttonContainer;
                    string actionPath = capturedButton.ActionMapName + "/" + capturedButton.ActionName;
                    InputAction action = manager.InputController.InputSource.FindAction(actionPath);
                    ControlsGroupViewDescription groupViewDescription = viewDescriptions[groupContainer.GroupName];
                    bool updated = TryUpdateBindingView(manager.InputController.PcInputSettings, action, capturedButton);
                    capturedButton.gameObject.SetSafeActive(updated);
                    for (int i = 0; i < capturedButton.ControlButtons.Length; i++)
                    {
                        int bindingOrder = i;
                        capturedButton.ControlButtons[bindingOrder].Button.onClick.AddListener(() => BeginRebinding(capturedButton, bindingOrder, manager.InputController.InputSource, manager.InputController.PcInputSettings));
                    }
                    SingleControlViewDescription controlView = groupViewDescription.ControlViews[actionPath + "/" + capturedButton.NameOfCompositePart];
                    string localizationTerm = controlView.LocalizationTerm;
                    capturedButton.ActionLocalize.Term = localizationTerm;
                    if (string.IsNullOrEmpty(localizationTerm))
                    {
                        capturedButton.ActionText.text = action.name;
                    }
                }
            }
        }

        private void BeginRebinding(PcControlButtonContainer buttonContainer, int bindingOrder, UnifiedInputSource inputSource, PcInputSettings inputSettings)
        {
            if (RebindingInProcess)
            {
                return;
            }
            _ongoingRebindingContainer = buttonContainer;
            buttonContainer.SettingTypeStateGroup.State = 1;
            SetButtonsInteractable(false, _container.ControlsGroupContainers, buttonContainer);
            InputAction action = inputSource.FindAction(buttonContainer.ActionMapName + "/" + buttonContainer.ActionName);
            int bindingIndex;
            bool found = !buttonContainer.IsPartOfComposite
                ? inputSettings.ControlDeviceSettings.TryGetSingleBindingIndex(action, out bindingIndex)
                : inputSettings.ControlDeviceSettings.TryGetPartOfCompositeBindingIndex(action, out bindingIndex, buttonContainer.NameOfCompositePart);
            if (found)
            {
                inputSettings.InputRebinder.Rebind(action, bindingIndex + bindingOrder);
            }
        }

        private bool TryUpdateBindingView(PcInputSettings inputSettings, InputAction action, PcControlButtonContainer buttonContainer)
        {
            int bindingIndex;
            bool found = !buttonContainer.IsPartOfComposite
                ? inputSettings.ControlDeviceSettings.TryGetSingleBindingIndex(action, out bindingIndex)
                : inputSettings.ControlDeviceSettings.TryGetPartOfCompositeBindingIndex(action, out bindingIndex, buttonContainer.NameOfCompositePart);
            if (!found)
            {
                return false;
            }
            int count = buttonContainer.HasAlternativeBinding ? 2 : 1;
            for (int i = 0; i < count; i++)
            {
                string displayString = action.GetBindingDisplayString(bindingIndex + i);
                if (buttonContainer.ControlButtons[i].BindingText.text != displayString)
                {
                    buttonContainer.ControlButtons[i].BindingText.text = displayString;
                }
            }
            return true;
        }

        private void RedrawChangedButtons(PcControlsGroupContainer[] controlsGroups, InputActionAsset allActions, PcInputSettings inputSettings)
        {
            foreach (PcControlsGroupContainer groupContainer in controlsGroups)
            {
                foreach (PcControlButtonContainer buttonContainer in groupContainer.ButtonContainers)
                {
                    InputAction action = allActions.FindAction(buttonContainer.ActionMapName + "/" + buttonContainer.ActionName, true);
                    TryUpdateBindingView(inputSettings, action, buttonContainer);
                }
            }
        }

        private void SetButtonsInteractable(bool isInteractable, PcControlsGroupContainer[] groupsContainers, PcControlButtonContainer ongoingRebindingButton)
        {
            foreach (PcControlsGroupContainer groupContainer in groupsContainers)
            {
                foreach (PcControlButtonContainer buttonContainer in groupContainer.ButtonContainers)
                {
                    if (!(buttonContainer == ongoingRebindingButton))
                    {
                        buttonContainer.ButtonAlphaState.State = isInteractable ? 1 : 0;
                    }
                }
            }
        }

        private void OnRebindingStopped(bool successfull, InputAction action)
        {
            SetButtonsInteractable(true, _container.ControlsGroupContainers, _ongoingRebindingContainer);
            _ongoingRebindingContainer.SettingTypeStateGroup.State = 0;
            _ongoingRebindingContainer = null;
            if (successfull)
            {
                RedrawChangedButtons(_container.ControlsGroupContainers, _manager.InputController.Controls.asset, _manager.InputController.PcInputSettings);
                _container.ResetToDefaultsButton.interactable = !_manager.InputController.PcInputSettings.AllSettingsDefault();
            }
        }

        private void OnBindingsReset()
        {
            RedrawChangedButtons(_container.ControlsGroupContainers, _manager.InputController.Controls.asset, _manager.InputController.PcInputSettings);
        }

        private void OnDeviceChangeRequested(string device)
        {
            _manager.InputController.PcInputSettings.ControlDeviceSettings.SwitchCurrentDevice(device);
        }

        private void OnDeviceSwitched()
        {
            foreach (PcControlsGroupContainer groupContainer in _container.ControlsGroupContainers)
            {
                foreach (PcControlButtonContainer buttonContainer in groupContainer.ButtonContainers)
                {
                    InputAction action = _manager.InputController.InputSource.FindAction(buttonContainer.ActionMapName + "/" + buttonContainer.ActionName);
                    bool updated = TryUpdateBindingView(_manager.InputController.PcInputSettings, action, buttonContainer);
                    buttonContainer.gameObject.SetSafeActive(updated);
                }
            }
            _container.ResetToDefaultsButton.interactable = !_manager.InputController.PcInputSettings.AllSettingsDefault();
        }

        private void OnResetToDefaultsButtonPressed()
        {
            PauseMenuConfirmModalDialogController dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<PauseMenuConfirmModalDialogController>(_confirmActionModalDialogId);
            dialog.Setup(_manager.References.PcPauseMenuDialogDescription.SettingsDescription.ResetToDefaultsDialogDescription, ResetToDefaults);
            dialog.Show();
        }

        private void ResetToDefaults()
        {
            _manager.InputController.PcInputSettings.ResetToDefaults();
            _container.ResetToDefaultsButton.interactable = !_manager.InputController.PcInputSettings.AllSettingsDefault();
        }

        private void Detach()
        {
            _inputRebinder.RebindingStopped -= OnRebindingStopped;
            _inputRebinder.BindingsReset -= OnBindingsReset;
            _manager.InputController.PcInputSettings.ControlDeviceSettings.DeviceSwitched -= OnDeviceSwitched;
        }

        public void Dispose()
        {
            Detach();
            foreach (PcControlsGroupContainer groupContainer in _container.ControlsGroupContainers)
            {
                foreach (PcControlButtonContainer buttonContainer in groupContainer.ButtonContainers)
                {
                    for (int i = 0; i < buttonContainer.ControlButtons.Length; i++)
                    {
                        buttonContainer.ControlButtons[i].Button.onClick.RemoveAllListeners();
                    }
                }
            }
            _ongoingRebindingContainer = null;
        }
    }
}
