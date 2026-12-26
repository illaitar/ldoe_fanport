// PORTED_CLASS: QualitySetter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class QualitySetter : global::UnityEngine.MonoBehaviour
{
    internal int _shaderFogParamZID;
    internal int _shaderFogParamWID;
    internal int _shaderFogColorID;
    public global::UnityEngine.Color FogColor = new global::UnityEngine.Color(0.46f, 0.56f, 1f, 1f);
    public global::UnityEngine.Vector2 FogDistance = new global::UnityEngine.Vector2(29f, 50f);
    protected global::Assets.Core.Manager.GameManager _manager;

    // PORTED_RVA: 0x44bcaa8
    public QualitySetter()
    {
    }

    // PORTED_RVA: 0x44bc938
    public virtual void Init(global::Assets.Core.Manager.GameManager manager)
    {
        _manager = manager;
        _manager.QualityChanged.Selected += QualityChangedOnSelected;
    }

    // PORTED_RVA: 0x44bc9f0
    public virtual void QualityChangedOnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality> self, global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality oldItem, global::Assets.Core.Game.Battle.Location.SunLight.GraphicsQuality newItem)
    {
    }

    // PORTED_RVA: 0x44bc9f4
    public void Dispose()
    {
        OnDispose();
        _manager.QualityChanged.Selected -= QualityChangedOnSelected;
    }

    // PORTED_RVA: 0x44bcaa4
    protected virtual void OnDispose()
    {
    }
}
