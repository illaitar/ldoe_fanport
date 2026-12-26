// PORTED_CLASS: SyncPixelateController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

[global::UnityEngine.ExecuteInEditMode]
public class SyncPixelateController : global::CommandBufferPixelate
{
    [global::UnityEngine.HideInInspector]
    public global::UnityEngine.Camera GameCamera;

    // PORTED_RVA: 0x44ad8d8
    public void Init()
    {
        Init(GameCamera);
    }

    // PORTED_RVA: 0x44ad8e0
    public SyncPixelateController()
    {
    }
}
