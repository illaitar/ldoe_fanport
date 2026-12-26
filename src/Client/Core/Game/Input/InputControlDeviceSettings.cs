using System;
using Assets.Core.Extensions;
using Extensions;
using UnityEngine.InputSystem;

namespace Core.Game.Input
{
    public class InputControlDeviceSettings
    {
        public const string DefaultDevice = "keyboard/mouse";

        public event Action DeviceSwitched;

        public string ActiveDevice { get; private set; }

        public bool TryGetSingleBindingIndex(InputAction action, out int bindingIndex)
        {
            for (int i = 0; i < action.bindings.Count; i++)
            {
                if (!action.bindings[i].isPartOfComposite && action.bindings[i].UsedWithDevice(ActiveDevice))
                {
                    bindingIndex = i;
                    return true;
                }
            }
            bindingIndex = -1;
            return false;
        }

        public bool TryGetPartOfCompositeBindingIndex(InputAction action, out int bindingIndex, string nameOfCompositePart = "")
        {
            for (int i = 0; i < action.bindings.Count; i++)
            {
                if (action.bindings[i].isComposite)
                {
                    int compositePartsCount = action.bindings.FindCompositePartsCount(i);
                    for (int j = i + 1; j < i + 1 + compositePartsCount; j++)
                    {
                        InputBinding binding = action.bindings[j];
                        if (binding.name == nameOfCompositePart && binding.UsedWithDevice(ActiveDevice))
                        {
                            bindingIndex = j;
                            return true;
                        }
                    }
                }
            }
            bindingIndex = -1;
            return false;
        }

        public void SwitchCurrentDevice(string device)
        {
            if (!string.IsNullOrEmpty(device))
            {
                ActiveDevice = device;
                DeviceSwitched?.Invoke();
            }
        }

        public bool IsDefaultSettings()
        {
            return ActiveDevice == "keyboard/mouse" || string.IsNullOrEmpty(ActiveDevice);
        }

        public void ResetToDefaults()
        {
            ActiveDevice = "keyboard/mouse";
            DeviceSwitched?.Invoke();
        }

        public InputControlDeviceSettings()
        {
            ActiveDevice = "keyboard/mouse";
        }
    }
}
