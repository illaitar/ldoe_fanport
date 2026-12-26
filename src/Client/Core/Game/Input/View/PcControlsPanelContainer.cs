using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Core.Game.Input.View
{
    public class PcControlsPanelContainer : MonoBehaviour
    {
        public InputActionAsset InputActionAsset;
        public PcInputDeviceToggle InputDeviceToggle;
        public PcControlsGroupContainer[] ControlsGroupContainers;
        public Button ResetToDefaultsButton;
        public CanvasGroup CanvasGroup;

        public PcControlsPanelContainer()
        {
        }
    }
}
