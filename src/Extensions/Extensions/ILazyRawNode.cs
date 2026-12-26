// PORTED_CLASS: Extensions.ILazyRawNode
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Extensions
{
    public interface ILazyRawNode
    {
        global::System.Collections.Generic.IDictionary<string, object> Materialize();
    }
}
