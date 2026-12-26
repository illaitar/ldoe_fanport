// PORTED_CLASS: CASCameraSettingsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class CASCameraSettingsController : global::UnityEngine.MonoBehaviour
{
    [global::System.Serializable]
    public struct CameraButtonSettings
    {
        public global::CASCameraSettings cameraScriptableObject;
        public global::UnityEngine.UI.Button cameraButtonActive;
        public global::UnityEngine.UI.Button cameraButtonDisabled;
        public global::UnityEngine.RectTransform switcherContainer;
    }

    [global::UnityEngine.SerializeField]
    private global::System.Collections.Generic.List<global::CASCameraSettingsController.CameraButtonSettings> cameraButtons;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.GameObject groundObject;
    [global::UnityEngine.SerializeField]
    private global::Assets.Core.Game.Battle.Character.CASOrbitCamera cameraController;
    private int activeIndex;

    // PORTED_RVA: 0x44ab9c8
    private void Start()
    {
        for (int i = 0; i < cameraButtons.Count; i++)
        {
            int index = i;
            cameraButtons[i].cameraButtonActive.onClick.AddListener(() => OnCameraButtonClicked(index));
            cameraButtons[i].cameraButtonDisabled.onClick.AddListener(() => OnCameraButtonClicked(index));
        }
    }

    // PORTED_RVA: 0x44abb94
    private void OnCameraButtonClicked(int index)
    {
        if (index == 0)
        {
            ToggleFreeCamera();
        }
        else if (index == 1)
        {
            ToggleGameplayCamera();
        }
        else if (index == 2)
        {
            ToggleUICamera();
        }
    }

    // PORTED_RVA: 0x44abbb8
    public void ToggleFreeCamera()
    {
        ActivateButton(0);
        ApplyCommonSettings(0);
        if ((bool)groundObject)
        {
            groundObject.SetActive(false);
        }
    }

    // PORTED_RVA: 0x44abc54
    public void ToggleGameplayCamera()
    {
        ActivateButton(1);
        ApplyCommonSettings(1);
        if ((bool)groundObject)
        {
            groundObject.SetActive(true);
        }
    }

    // PORTED_RVA: 0x44abcf0
    public void ToggleUICamera()
    {
        ActivateButton(2);
        ApplyCommonSettings(2);
        if ((bool)groundObject)
        {
            groundObject.SetActive(false);
        }
    }

    // PORTED_RVA: 0x44abd8c
    private void ActivateButton(int index)
    {
        if (activeIndex == index)
        {
            return;
        }
        if (activeIndex >= 0)
        {
            SetButtonState(cameraButtons[activeIndex], false);
        }
        SetButtonState(cameraButtons[index], true);
        activeIndex = index;
    }

    // PORTED_RVA: 0x44abe4c
    private void ApplyCommonSettings(int index)
    {
        if ((bool)cameraController && (bool)cameraButtons[index].cameraScriptableObject)
        {
            cameraController.SetCameraSettings(cameraButtons[index].cameraScriptableObject);
        }
    }

    // PORTED_RVA: 0x44abf48
    private void SetButtonState(global::CASCameraSettingsController.CameraButtonSettings buttonSettings, bool isActive)
    {
        buttonSettings.cameraButtonActive.gameObject.SetActive(isActive);
        buttonSettings.cameraButtonDisabled.gameObject.SetActive(!isActive);
        if (buttonSettings.switcherContainer != null)
        {
            buttonSettings.switcherContainer.gameObject.SetActive(isActive);
        }
    }

    // PORTED_RVA: 0x44ac024
    public CASCameraSettingsController()
    {
    }
}
