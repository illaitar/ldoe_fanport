// PORTED_CLASS: Extensions.ICustomValue
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Extensions
{
    public interface ICustomValue
    {
        object GetInsideData();
        int GetHash();
    }
}
