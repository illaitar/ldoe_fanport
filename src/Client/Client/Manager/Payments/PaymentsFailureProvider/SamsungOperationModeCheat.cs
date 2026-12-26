// PORTED_CLASS: Client.Manager.Payments.PaymentsFailureProvider.SamsungOperationModeCheat
using UnityEngine;

namespace Client.Manager.Payments.PaymentsFailureProvider
{
    public static class SamsungOperationModeCheat
    {
        private const string PrefKey = "cheat.samsung.operation_mode";

        // PORTED_RVA: 0x4d9061c
        public static SamsungOperationMode Load()
        {
            return (SamsungOperationMode)PlayerPrefs.GetInt(PrefKey, 0);
        }

        // PORTED_RVA: 0x4d90664
        public static void Save(SamsungOperationMode mode)
        {
            PlayerPrefs.SetInt(PrefKey, (int)mode);
            PlayerPrefs.Save();
        }
    }
}
