// PORTED_CLASS: EnumFlagAttribute
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

public class EnumFlagAttribute : global::UnityEngine.PropertyAttribute
{
    public int columnCount;

    // PORTED_RVA: 0x44c6a00
    public EnumFlagAttribute(int rowCount)
    {
        columnCount = rowCount;
    }
}
