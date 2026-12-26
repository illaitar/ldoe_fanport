// PORTED_CLASS: Client.Manager.Payments.PaymentsFailureProvider.SamsungCheatStepStore
using UnityEngine;

namespace Client.Manager.Payments.PaymentsFailureProvider
{
    public static class SamsungCheatStepStore
    {
        private const string PrefKey = "cheat.samsung.startup_fail_step";

        // PORTED_RVA: 0x4d90534
        public static SamsungCheatStep Load()
        {
            return (SamsungCheatStep)PlayerPrefs.GetInt(PrefKey, 0);
        }

        // PORTED_RVA: 0x4d9057c
        public static void Save(SamsungCheatStep step)
        {
            PlayerPrefs.SetInt(PrefKey, (int)step);
            PlayerPrefs.Save();
        }

        // PORTED_RVA: 0x4d905d0
        public static void Clear()
        {
            PlayerPrefs.DeleteKey(PrefKey);
            PlayerPrefs.Save();
        }
    }
}
