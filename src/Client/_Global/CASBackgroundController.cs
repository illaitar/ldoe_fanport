// PORTED_CLASS: CASBackgroundController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class CASBackgroundController : global::UnityEngine.MonoBehaviour
{
    [global::System.Serializable]
    public struct BackgroundData
    {
        public global::UnityEngine.Sprite sprite;
        public bool needToStretch;
    }

    [global::UnityEngine.SerializeField]
    private global::UnityEngine.Camera _targetCamera;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.UI.Slider _redSlider;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.UI.Slider _greenSlider;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.UI.Slider _blueSlider;
    [global::UnityEngine.SerializeField]
    private global::TMPro.TMP_InputField _hexInputField;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.GameObject _background;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.UI.Button _bgToggleOn;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.UI.Button _bgToggleOff;
    [global::UnityEngine.SerializeField]
    private global::UnityEngine.RectTransform _switcherContainer;
    [global::UnityEngine.SerializeField]
    private global::Assets.Core.Game.Battle.Character.CASDemoGroupSwitcher _switcherPrefab;
    [global::UnityEngine.SerializeField]
    private global::System.Collections.Generic.List<global::CASBackgroundController.BackgroundData> _backgrounds;
    private global::Assets.Core.Game.Battle.Character.CASDemoGroupSwitcher _backgroundSwitcher;
    private bool _bgActive = true;

    // PORTED_RVA: 0x44aafb8
    private void Start()
    {
        _redSlider.onValueChanged.AddListener(UpdateColorFromSliders);
        _greenSlider.onValueChanged.AddListener(UpdateColorFromSliders);
        _blueSlider.onValueChanged.AddListener(UpdateColorFromSliders);
        _hexInputField.onEndEdit.AddListener(UpdateColorFromHex);
        _hexInputField.onValueChanged.AddListener(ValidateInput);
        _bgToggleOn.onClick.AddListener(ToggleBackground);
        _bgToggleOff.onClick.AddListener(ToggleBackground);
        _backgroundSwitcher = Instantiate(_switcherPrefab, _switcherContainer);
        var options = new global::System.Collections.Generic.List<string>
        {
            "Default",
            "Character Inventory",
            "Endgame Shop",
            "Bike Inventory"
        };
        _backgroundSwitcher.SetData("Background", options);
        _backgroundSwitcher.OnChangeSelectIndex += (sender, index) =>
        {
            if (index > _backgrounds.Count)
            {
                return;
            }
            _background.GetComponentInChildren<global::UnityEngine.UI.Image>().sprite = _backgrounds[index].sprite;
            _background.GetComponentInChildren<global::UnityEngine.UI.Image>().preserveAspect = !_backgrounds[index].needToStretch;
        };
    }

    // PORTED_RVA: 0x44ab544
    private void ToggleBackground()
    {
        _background.SetActive(!_bgActive);
        _bgToggleOn.gameObject.SetActive(_bgActive);
        _bgToggleOff.gameObject.SetActive(!_bgActive);
        _switcherContainer.gameObject.SetActive(!_bgActive);
        _bgActive = !_bgActive;
    }

    // PORTED_RVA: 0x44ab5f0
    private void UpdateColorFromSliders(float value)
    {
        global::UnityEngine.Color color = new global::UnityEngine.Color(_redSlider.value, _greenSlider.value, _blueSlider.value);
        _targetCamera.backgroundColor = color;
        _hexInputField.text = global::UnityEngine.ColorUtility.ToHtmlStringRGB(color);
    }

    // PORTED_RVA: 0x44ab6c4
    private void UpdateColorFromHex(string input)
    {
        if (global::UnityEngine.ColorUtility.TryParseHtmlString("#" + input, out global::UnityEngine.Color color))
        {
            _targetCamera.backgroundColor = color;
            _redSlider.value = color.r;
            _greenSlider.value = color.g;
            _blueSlider.value = color.b;
        }
    }

    // PORTED_RVA: 0x44ab7ac
    private void ValidateInput(string input)
    {
        string text = global::System.Text.RegularExpressions.Regex.Replace(input, "[^0-9a-fA-F]", "").ToUpper();
        if (text.Length > 6)
        {
            text = text.Substring(0, 6);
        }
        _hexInputField.text = text;
    }

    // PORTED_RVA: 0x44ab88c
    public CASBackgroundController()
    {
    }
}
