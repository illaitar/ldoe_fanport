// PORTED_CLASS: SfxFishingRodBobber
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class SfxFishingRodBobber : global::UnityEngine.MonoBehaviour
{
    private const string StartSfxId = "prefab_sfx_WaterImpactMedium";
    public global::UnityEngine.Vector3 splashLocalPosition;
    private global::UnityEngine.GameObject _startSfxGo;

    // PORTED_RVA: 0x44af668
    private void Start()
    {
        _startSfxGo = global::Assets.Core.Manager.GameManager.Instance.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Sfx).Get<global::UnityEngine.GameObject>(StartSfxId);
    }

    // PORTED_RVA: 0x44af724
    private void Splash()
    {
        global::UnityEngine.GameObject go = global::UnityEngine.Object.Instantiate(_startSfxGo, transform.parent);
        global::UnityEngine.Vector3 pos = transform.position + transform.TransformDirection(splashLocalPosition);
        global::Assets.Core.Any.SfxInstanceController sfx = go.GetComponent<global::Assets.Core.Any.SfxInstanceController>();
        sfx.SetSelfDestruction(true);
        sfx.Play(pos, global::UnityEngine.Quaternion.identity, null);
    }

    // PORTED_RVA: 0x44af8b4
    private void OnDestroy()
    {
        if (_startSfxGo != null && global::Assets.Core.Manager.GameManager.Instance != null)
        {
            _startSfxGo = null;
        }
    }

    // PORTED_RVA: 0x44af98c
    public SfxFishingRodBobber()
    {
    }
}
