// PORTED_CLASS: GasStationBoxContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Extensions;

public class GasStationBoxContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationLimitedResourceComponentContainer
{
    public global::UnityEngine.GameObject VoidGo;
    public global::UnityEngine.GameObject FullGo;

    // PORTED_RVA: 0x44b11ac
    public GasStationBoxContainer()
    {
    }

    // PORTED_RVA: 0x44b10c8
    public void InitLocationLimitedResource(double value, double max)
    {
        UpdateView(value >= max);
    }

    // PORTED_RVA: 0x44b10d4
    private void UpdateView(bool state)
    {
        if (VoidGo != null)
        {
            VoidGo.SetSafeActive(!state);
        }
        if (FullGo != null && FullGo.activeSelf != state)
        {
            FullGo.SetActive(state);
        }
    }

    // PORTED_RVA: 0x44b11a0
    public void UpdateLocationLimitedResource(double oldValue, double newValue, double max)
    {
        UpdateView(newValue >= max);
    }
}
