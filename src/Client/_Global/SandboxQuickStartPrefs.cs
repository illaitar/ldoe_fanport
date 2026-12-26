// PORTED_CLASS: SandboxQuickStartPrefs
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public static class SandboxQuickStartPrefs
{
    private const string SpawnPlayerAtPoiEdgeKey = "SandboxQuickStart.SpawnPlayerAtPoiEdge";
    private const string ApplyPoiTerrainKey = "SandboxQuickStart.ApplyPoiTerrain";

    public static bool SpawnPlayerAtPoiEdge
    {
        // PORTED_RVA: 0x44a48e4
        get => GetBool(SpawnPlayerAtPoiEdgeKey, true);
        // PORTED_RVA: 0x44a491c
        set => SetBool(SpawnPlayerAtPoiEdgeKey, value);
    }

    public static bool ApplyPoiTerrain
    {
        // PORTED_RVA: 0x44a494c
        get => GetBool(ApplyPoiTerrainKey, true);
        // PORTED_RVA: 0x44a497c
        set => SetBool(ApplyPoiTerrainKey, value);
    }

    // PORTED_RVA: 0x44a4914
    private static bool GetBool(string key, bool defaultValue)
    {
        return defaultValue;
    }

    // PORTED_RVA: 0x44a4948
    private static void SetBool(string key, bool value)
    {
    }
}
