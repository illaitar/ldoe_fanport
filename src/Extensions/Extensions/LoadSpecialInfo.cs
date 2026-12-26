// PORTED_CLASS: Extensions.LoadSpecialInfo
using System;
using UnityEngine;

namespace Extensions
{
    public class LoadSpecialInfo
    {
        public static bool IsLoaded;

        // PORTED_RVA: 0x609ad54
        // PORTED_RVA: 0x609ae0c
        public static event Action OnCheck;

        // PORTED_RVA: 0x609aec4
        public static void LoadMemoryComplete()
        {
            LoadInfo();
        }

        // PORTED_RVA: 0x6099528
        public static void LoadInfo()
        {
            Debug.LogError("!!!! LoadInfo !!!!");
            IsLoaded = true;
        }

        // PORTED_RVA: 0x609aec8
        public static void CheckIsLoading()
        {
            OnCheck?.Invoke();
        }

        // PORTED_RVA: 0x609af2c
        private static void ResetStatics()
        {
            OnCheck = null;
            IsLoaded = false;
        }

        // PORTED_RVA: 0x609af94
        public LoadSpecialInfo()
        {
        }
    }
}
