// PORTED_CLASS: Utils.Runtime.CheatsChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Utils.Runtime
{
    public class CheatsChecker
    {
        public static bool SignatureResult;
        public static string ActivityResult;
        public static bool SuResult;
        public static bool CheaterAppsInstalled;

        // PORTED_RVA: 0x9e78c7c
        public static bool IsCheater
        {
            get => !SignatureResult;
        }

        // PORTED_RVA: 0x9e79c7c
        static CheatsChecker()
        {
            SignatureResult = true;
            ActivityResult = "";
            SuResult = false;
            CheaterAppsInstalled = false;
        }

        // PORTED_RVA: 0x9e78cdc
        public static void FullCheck()
        {
            SignatureResult = CheckSignature();
            ActivityResult = CheckActivity();
            SuResult = CheckRooted();
            CheaterAppsInstalled = CheckCheaterAppInstalled();
        }

        // PORTED_RVA: 0x9e78d80
        public static bool CheckSignature()
        {
            // LDOE_PATCH: skip Android Kefir anti-cheat JNI probe on standalone/iOS
            return true;
        }

        // PORTED_RVA: 0x9e79178
        public static string CheckActivity()
        {
            return "";
        }

        // PORTED_RVA: 0x9e794c0
        public static bool CheckRooted()
        {
            return false;
        }

        // PORTED_RVA: 0x9e797fc
        public static bool CheckCheaterAppInstalled()
        {
            return false;
        }

        // PORTED_RVA: 0x9e79bec
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            SignatureResult = true;
            ActivityResult = "";
            SuResult = false;
            CheaterAppsInstalled = false;
        }

        // PORTED_RVA: 0x9e79c74
        public CheatsChecker()
        {
        }
    }
}
