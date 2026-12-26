// PORTED_CLASS: CustomTorch
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class CustomTorch : global::UnityEngine.MonoBehaviour
{
    private global::UnityEngine.Light _light;
    private int _tourchID;
    private int _tourchColorID;
    private global::UnityEngine.Vector4 _torchData;

    // PORTED_RVA: 0x44c69f8
    public CustomTorch()
    {
    }

    // PORTED_RVA: 0x44c6824
    private void Awake()
    {
        _light = GetComponent<global::UnityEngine.Light>();
        _tourchID = global::UnityEngine.Shader.PropertyToID("_TorchPos");
        _tourchColorID = global::UnityEngine.Shader.PropertyToID("_TorchColor");
    }

    // PORTED_RVA: 0x44c68d4
    private void Update()
    {
        global::UnityEngine.Vector3 pos = transform.position;
        float range = _light.range;
        _torchData = new global::UnityEngine.Vector4(pos.x, pos.y, pos.z, 25f / (range * range));
        global::UnityEngine.Color color = _light.enabled ? _light.color * _light.intensity : global::UnityEngine.Color.black;
        global::UnityEngine.Shader.SetGlobalVector(_tourchID, _torchData);
        global::UnityEngine.Shader.SetGlobalColor(_tourchColorID, color);
    }

    // PORTED_RVA: 0x44c69dc
    private void OnDisable()
    {
        global::UnityEngine.Shader.SetGlobalColor(_tourchColorID, global::UnityEngine.Color.black);
    }
}
