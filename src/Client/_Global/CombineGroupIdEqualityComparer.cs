// PORTED_CLASS: CombineGroupIdEqualityComparer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public sealed class CombineGroupIdEqualityComparer : global::System.Collections.Generic.IEqualityComparer<global::CombineGroupId>
{
    public static readonly global::CombineGroupIdEqualityComparer Instance = new global::CombineGroupIdEqualityComparer();

    // PORTED_RVA: 0x44a5dec
    private CombineGroupIdEqualityComparer()
    {
    }

    // PORTED_RVA: 0x44a5df4
    public bool Equals(global::CombineGroupId first, global::CombineGroupId second)
    {
        return first.Equals(second);
    }

    // PORTED_RVA: 0x44a5e50
    public int GetHashCode(global::CombineGroupId combineGroupId)
    {
        return combineGroupId.GetHashCode();
    }
}
