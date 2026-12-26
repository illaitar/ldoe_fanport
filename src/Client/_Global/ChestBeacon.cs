// PORTED_CLASS: ChestBeacon
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class ChestBeacon : global::UnityEngine.MonoBehaviour
{
    public global::UnityEngine.AnimationCurve _curve = new global::UnityEngine.AnimationCurve(
        new global::UnityEngine.Keyframe(0f, 0f),
        new global::UnityEngine.Keyframe(1f, 1f));
    public global::System.Collections.Generic.List<global::UnityEngine.MeshRenderer> _lightMesh;
    private float _emitValue;
    private static global::UnityEngine.MaterialPropertyBlock _matBlock;
    // PORTED_RVA: 0x44b1068
    private static string _emitShaderKey = "_EmitValue";

    // PORTED_RVA: 0x44b0aac
    private void Start()
    {
        if (_matBlock == null)
        {
            _matBlock = new global::UnityEngine.MaterialPropertyBlock();
        }
        _curve.preWrapMode = global::UnityEngine.WrapMode.Loop;
        _curve.postWrapMode = global::UnityEngine.WrapMode.Loop;
        foreach (var renderer in _lightMesh)
        {
            _emitValue = renderer.material.GetFloat(_emitShaderKey);
        }
    }

    // PORTED_RVA: 0x44b0cd4
    private void Update()
    {
        foreach (var renderer in _lightMesh)
        {
            _matBlock.SetFloat(_emitShaderKey, _curve.Evaluate(global::UnityEngine.Time.time * 0.5f) * _emitValue);
            renderer.SetPropertyBlock(_matBlock);
        }
    }

    // PORTED_RVA: 0x44b0ed4
    [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        _matBlock = null;
    }

    // PORTED_RVA: 0x44b0f38
    public ChestBeacon()
    {
    }
}
