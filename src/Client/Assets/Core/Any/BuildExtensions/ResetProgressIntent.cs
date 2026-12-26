// PORTED_CLASS: Assets.Core.Any.BuildExtensions.ResetProgressIntent
using UnityEngine;
using Utils;

namespace Assets.Core.Any.BuildExtensions
{
    public static class ResetProgressIntent
    {
        public enum Reason
        {
            None = 0,
            TesterRequest = 1,
            SaveResetOption = 2,
            FirstStartOfBuild = 3,
        }

        private const string RequestKey = "dev_save_reset_requested";
        private const string FirstResetKey = "dev_first_start_reset_build";

        // PORTED_RVA: 0x5348870
        public static bool IsManualResetAvailable =>
            Platform.CurrentEnvironment == Platform.Environment.Editor || Platform.CurrentBuild == Platform.Build.Develop;

        // PORTED_RVA: 0x53488f4
        public static bool IsRequested => LdoePlayerPrefs.GetInt(RequestKey, 0) > 0;

        // PORTED_RVA: 0x5348a50
        private static bool IsFirstStartDue => false;

        // PORTED_RVA: 0x5348af4
        public static string CurrentBuildId =>
            string.IsNullOrEmpty(Application.buildGUID) ? Application.version : Application.version + ":" + Application.buildGUID;

        // PORTED_RVA: 0x53483f4
        public static void Request()
        {
            LdoePlayerPrefs.SetInt(RequestKey, 1);
            LdoePlayerPrefs.Save();
        }

        // PORTED_RVA: 0x534896c
        public static void CancelRequest()
        {
            LdoePlayerPrefs.DeleteKey(RequestKey);
            LdoePlayerPrefs.Save();
        }

        // PORTED_RVA: 0x53489dc
        public static Reason Resolve()
        {
            if (IsManualResetAvailable)
            {
                if (IsRequested)
                {
                    return Reason.TesterRequest;
                }

                if (Options.SaveReset)
                {
                    return Reason.SaveResetOption;
                }
            }

            return Reason.None;
        }

        // PORTED_RVA: 0x5348a58
        public static void MarkDone()
        {
            LdoePlayerPrefs.DeleteKey(RequestKey);
            LdoePlayerPrefs.SetString(FirstResetKey, CurrentBuildId);
            LdoePlayerPrefs.Save();
        }
    }
}
