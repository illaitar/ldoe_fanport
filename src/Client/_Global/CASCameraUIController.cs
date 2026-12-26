// PORTED_CLASS: CASCameraUIController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class CASCameraUIController : global::UnityEngine.MonoBehaviour
{
    [global::UnityEngine.SerializeField]
    private global::Assets.Core.Game.Battle.Character.CASOrbitCamera _cameraController;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.UI.Button _cameraButtonActive;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.UI.Button _cameraButtonDisabled;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.RectTransform _switcherContainer;
    [global::UnityEngine.SerializeField]
    private global::Assets.Core.Game.Battle.Character.CASDemoGroupSwitcher _switcherPrefab;
    [global::UnityEngine.SerializeField]
    private global::System.Collections.Generic.List<global::CASCameraSettings> _uIScriptableObjects;
    private global::Assets.Core.Game.Battle.Character.CASDemoGroupSwitcher _UISwitcher;

    // PORTED_RVA: 0x44ac064
    private void Start()
    {
        _UISwitcher = Instantiate(_switcherPrefab, _switcherContainer);
        var options = new global::System.Collections.Generic.List<string>
        {
            "Default",
            "Character Inventory",
            "Endgame Shop",
            "Bike Inventory"
        };
        _UISwitcher.SetData("Camera Settings", options);
        _UISwitcher.OnChangeSelectIndex += (sender, index) =>
        {
            _cameraController.SetCameraSettings(_uIScriptableObjects[index]);
        };
    }

    // PORTED_RVA: 0x44ac398
    public CASCameraUIController()
    {
    }
}
