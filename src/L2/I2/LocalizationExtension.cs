// PORTED_CLASS: I2.LocalizationExtension
using Extensions;
using I2.Loc;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace I2
{
    public class LocalizationExtension
    {
        public const string RussianLanguageId = "Russian";

        // PORTED_RVA: 0x8c6760c
        public static bool CheckLocalizeOnAwakeCorrectness(Localize localizeComponent, ILocalizeTarget mLocalizeTarget, string mTerm)
        {
            if (string.IsNullOrEmpty(mTerm))
            {
                Debug.LogError(string.Format("[ldoe i2 localize] empty I2 Localize term, instanceId: {0}, path: {1}", localizeComponent.gameObject.GetInstanceID(), TransformExtension.GetPath(localizeComponent.transform)));
                return false;
            }
            return true;
        }

        // PORTED_RVA: 0x8c67718
        public static string GetTranslation(LanguageSourceData data, string term, string overrideLanguage = null, string overrideSpecialization = null, bool skipDisabled = false, bool allowCategoryMistmatch = false)
        {
            data.TryGetTranslation(term, out string translation, overrideLanguage, overrideSpecialization, skipDisabled, allowCategoryMistmatch);
            if (!string.IsNullOrEmpty(translation))
            {
                return translation;
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x8c67aa8
        public static string LanguageSourceDataImportGoogle(string jsonString)
        {
            return jsonString.Replace("\\n", "\n");
        }

        // PORTED_RVA: 0x8c67b14
        public static ValueTuple<bool, string> LocalizationManager_Language_GetSupportedLanguage(List<LanguageSourceData> Sources, string Language)
        {
            int count = Sources.Count;
            for (int i = 0; i < count; i++)
            {
                int idx = Sources[i].GetLanguageIndex(Language, true, true);
                if (idx >= 0)
                {
                    return new ValueTuple<bool, string>(true, Sources[i].mLanguages[idx].Name);
                }
            }
            return new ValueTuple<bool, string>(false, string.Empty);
        }

        // PORTED_RVA: 0x8c67e08
        public static ValueTuple<bool, string> LocalizationManager_SystemLanguage_DetectChineseLanguage(string mCurrentDeviceLanguage)
        {
            if (mCurrentDeviceLanguage == "ChineseSimplified")
            {
                return new ValueTuple<bool, string>(true, "Chinese");
            }
            if (mCurrentDeviceLanguage == "ChineseTraditional")
            {
                return new ValueTuple<bool, string>(true, "Chinese_HK");
            }
            return new ValueTuple<bool, string>(false, string.Empty);
        }

        // PORTED_RVA: 0x8c67f10
        public static string LocalizationManager_Translation_GetTranslation(string Term, bool FixForRTL = true, int maxLineLengthForRTL = 0, bool ignoreRTLnumbers = true, bool applyParameters = false, GameObject localParametersRoot = null, string overrideLanguage = null, bool allowLocalizedParameters = true)
        {
            string translation = string.Empty;
            if (!string.IsNullOrEmpty(overrideLanguage))
            {
                LoadLanguage(overrideLanguage);
            }
            if (!LocalizationManager.TryGetTranslation(Term, out translation, FixForRTL, maxLineLengthForRTL, ignoreRTLnumbers, applyParameters, localParametersRoot, overrideLanguage, allowLocalizedParameters))
            {
                return string.Empty;
            }
            return translation;
        }

        // PORTED_RVA: 0x8c682a8
        public static string LocalizationManager_Translation_TryGetTranslation_InitTerm()
        {
            return string.Empty;
        }

        // PORTED_RVA: 0x8c682c0
        public static string Localize_InitSecondaryTranslation()
        {
            return string.Empty;
        }

        // PORTED_RVA: 0x8c6801c
        private static void LoadLanguage(string languangeId)
        {
            foreach (LanguageSourceData source in LocalizationManager.Sources)
            {
                if (LocalizationManager.CurrentLanguage != languangeId)
                {
                    int idx = source.GetLanguageIndex(languangeId, true, true);
                    if (!source.GetLanguageData(languangeId, true).IsLoaded())
                    {
                        source.LoadLanguage(idx, false, true, false, true);
                        Debug.Log(string.Format("[ldoe i2 localize] language is loaded. languangeId: {0}, index: {1}", languangeId, idx));
                    }
                }
            }
        }

        // PORTED_RVA: 0x8c684dc
        public LocalizationExtension()
        {
        }
    }
}
