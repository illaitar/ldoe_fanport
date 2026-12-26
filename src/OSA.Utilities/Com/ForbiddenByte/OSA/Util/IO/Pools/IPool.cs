// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.IO.Pools.IPool
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Util.IO.Pools
{
    public interface IPool
    {
        int Capacity { get; }
        object Get(object key);
        void Put(object key, object value);
        void Clear();
    }
}
