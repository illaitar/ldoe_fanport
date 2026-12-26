// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomParams.BaseParamsWithPrefabAndData`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;

namespace Com.ForbiddenByte.OSA.CustomParams
{
    [Serializable]
    public class BaseParamsWithPrefabAndData<TData> : BaseParamsWithPrefab
    {
        private List<TData> _Data = new List<TData>();

        public List<TData> Data
        {
            // PORTED_RVA: 0x7e6d77c
            get => _Data;
            // PORTED_RVA: 0x7e6d784
            set => _Data = value;
        }

        // PORTED_RVA: 0x7e6d78c
        public BaseParamsWithPrefabAndData()
        {
        }
    }
}
