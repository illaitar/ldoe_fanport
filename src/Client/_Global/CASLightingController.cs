// PORTED_CLASS: CASLightingController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class CASLightingController : global::UnityEngine.MonoBehaviour
{
    [global::UnityEngine.SerializeField]
    private global::System.Collections.Generic.List<global::SunLightSystemData> _lightSystemSO;
    [global::UnityEngine.SerializeField]
    private global::Assets.Core.Game.Battle.Character.CASDemoGroupSwitcher _lightingPresetSwitcher;
    [global::UnityEngine.SerializeField]
    private global::Assets.Core.Game.Battle.Location.SunLight.CASSunLightSystem _lightSystem;
    private global::SunLightSystemData _currentLightSystem;

    // PORTED_RVA: 0x44ad2b8
    private void Start()
    {
        _currentLightSystem = _lightSystemSO[0];
        var options = new global::System.Collections.Generic.List<string>
        {
            "Common",
            "InfectedForest",
            "ToxicForest",
            "Wasteland",
            "Wasteland Easy",
            "Wasteland Hard",
            "Caves",
            "Calendar Caves",
            "Christmas Factory",
            "Chinese Night"
        };
        _lightingPresetSwitcher.SetData("Lighting Preset", options);
        _lightingPresetSwitcher.OnChangeSelectIndex += (sender, index) =>
        {
            _currentLightSystem = _lightSystemSO[index];
            _lightSystem.SetSunLightSystemData(_currentLightSystem);
        };
    }

    // PORTED_RVA: 0x44ad844
    public CASLightingController()
    {
    }
}
