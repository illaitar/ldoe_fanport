// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomParams.BaseParamsWithPrefabAndLazyData`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace Com.ForbiddenByte.OSA.CustomParams
{
    [Serializable]
    public abstract class BaseParamsWithPrefabAndLazyData<TData> : BaseParamsWithPrefab
    {
        // PORTED_RVA: 0x7e6d804
        // PORTED_RVA: 0x7e6d80c
        public LazyList<TData> Data { get; set; }

        // PORTED_RVA: 0x7e6d814
        // PORTED_RVA: 0x7e6d81c
        public Func<int, TData> NewModelCreator { get; set; }

        // PORTED_RVA: 0x7e6d824
        public override void InitIfNeeded(IOSA iAdapter)
        {
            base.InitIfNeeded(iAdapter);
            if (Data == null)
                Data = new LazyList<TData>(NewModelCreator, 0);
        }

        // PORTED_RVA: 0x7e6d904
        protected BaseParamsWithPrefabAndLazyData()
        {
        }
    }
}
