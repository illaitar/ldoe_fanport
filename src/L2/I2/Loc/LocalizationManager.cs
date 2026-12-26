// PORTED_CLASS: I2.Loc.LocalizationManager
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace I2.Loc
{
    public static class LocalizationManager
    {
        public delegate bool FnCustomApplyLocalizationParams(ref string translation, _GetParam getParam, bool allowLocalizedParameters);

        public delegate object _GetParam(string param);

        public delegate void OnLocalizeCallback();

        private static string mCurrentLanguage;
        private static string mLanguageCode;
        private static CultureInfo mCurrentCulture;
        private static bool mChangeCultureInfo;
        public static bool IsRight2Left;
        public static bool HasJoinedWords;
        public static List<ILocalizationParamsManager> ParamManagers;
        public static FnCustomApplyLocalizationParams CustomApplyLocalizationParams;
        private static string[] LanguagesRTL;
        public static List<LanguageSourceData> Sources;
        public static string[] GlobalSources;
        public static Func<LanguageSourceData, bool> Callback_AllowSyncFromGoogle;
        private static string mCurrentDeviceLanguage;
        public static List<ILocalizeTargetDescriptor> mLocalizeTargets;
        private static bool mLocalizeIsScheduled;
        private static bool mLocalizeIsScheduledWithForcedValue;
        public static bool HighlightLocalizedTargets;
        private static readonly Regex AllowedTermCharacters;

        // PORTED_RVA: 0x8c85c64
        // PORTED_RVA: 0x8c85ec8
        public static event OnLocalizeCallback OnLocalizeEvent;

        // PORTED_RVA: 0x8c8c764
        static LocalizationManager()
        {
            ParamManagers = new List<ILocalizationParamsManager>();
            LanguagesRTL = new string[]
            {
                "ar-DZ",
                "ar",
                "ar-BH",
                "ar-EG",
                "ar-IQ",
                "ar-JO",
                "ar-KW",
                "ar-LB",
                "ar-LY",
                "ar-MA",
                "ar-OM",
                "ar-QA",
                "ar-SA",
                "ar-SY",
                "ar-TN",
                "ar-AE",
                "ar-YE",
                "fa",
                "he",
                "ur",
                "ji"
            };
            Sources = new List<LanguageSourceData>();
            GlobalSources = new string[] { "I2Languages" };
            Callback_AllowSyncFromGoogle = null;
            mLocalizeTargets = new List<ILocalizeTargetDescriptor>();
            HighlightLocalizedTargets = false;
            AllowedTermCharacters = new Regex(@"^[a-zA-Z0-9\/\\\-_.+%()&@,~ ]+$");
        }

        public static string CurrentLanguage
        {
            // PORTED_RVA: 0x8c84498
            get
            {
                InitializeIfNeeded();
                return mCurrentLanguage;
            }
            // PORTED_RVA: 0x8c8567c
            set
            {
                InitializeIfNeeded();
                string supportedLanguage = GetSupportedLanguage(value, false);
                if (!string.IsNullOrEmpty(supportedLanguage) && mCurrentLanguage != supportedLanguage)
                {
                    SetLanguageAndCode(supportedLanguage, GetLanguageCode(supportedLanguage), true, false);
                }
            }
        }

        public static string CurrentLanguageCode
        {
            // PORTED_RVA: 0x8c87b58
            get
            {
                InitializeIfNeeded();
                return mLanguageCode;
            }
            // PORTED_RVA: 0x8c87bb4
            set
            {
                InitializeIfNeeded();
                if (mLanguageCode != value)
                {
                    string languageFromCode = GetLanguageFromCode(value, true);
                    if (!string.IsNullOrEmpty(languageFromCode))
                    {
                        SetLanguageAndCode(languageFromCode, value, true, false);
                    }
                }
            }
        }

        public static string CurrentRegion
        {
            // PORTED_RVA: 0x8c87e2c
            get
            {
                string currentLanguage = CurrentLanguage;
                int num = currentLanguage.IndexOfAny("/\\".ToCharArray());
                if (num > 0)
                {
                    return currentLanguage.Substring(num + 1);
                }
                num = currentLanguage.IndexOfAny("[(".ToCharArray());
                int num2 = currentLanguage.LastIndexOfAny("])".ToCharArray());
                if (num > 0 && num != num2)
                {
                    return currentLanguage.Substring(num + 1, num2 - num - 1);
                }
                return string.Empty;
            }
            // PORTED_RVA: 0x8c87f94
            set
            {
                string text = CurrentLanguage;
                int num = text.IndexOfAny("/\\".ToCharArray());
                if (num > 0)
                {
                    CurrentLanguage = text.Substring(num + 1) + value;
                    return;
                }
                num = text.IndexOfAny("[(".ToCharArray());
                int num2 = text.LastIndexOfAny("])".ToCharArray());
                if (num > 0 && num != num2)
                {
                    text = text.Substring(num);
                }
                CurrentLanguage = text + "(" + value + ")";
            }
        }

        public static string CurrentRegionCode
        {
            // PORTED_RVA: 0x8c8814c
            get
            {
                string currentLanguageCode = CurrentLanguageCode;
                int num = currentLanguageCode.IndexOfAny(" -_/\\".ToCharArray());
                if (num >= 0)
                {
                    return currentLanguageCode.Substring(num + 1);
                }
                return string.Empty;
            }
            // PORTED_RVA: 0x8c88210
            set
            {
                string text = CurrentLanguageCode;
                int num = text.IndexOfAny(" -_/\\".ToCharArray());
                if (num > 0)
                {
                    text = text.Substring(0, num);
                }
                CurrentLanguageCode = text + "-" + value;
            }
        }

        public static CultureInfo CurrentCulture
        {
            // PORTED_RVA: 0x8c88314
            get
            {
                return mCurrentCulture;
            }
        }

        // PORTED_RVA: 0x8c86c70
        public static void InitializeIfNeeded()
        {
            if (string.IsNullOrEmpty(mCurrentLanguage) || Sources.Count == 0)
            {
                AutoLoadGlobalParamManagers();
                UpdateSources();
                SelectStartupLanguage();
            }
        }

        // PORTED_RVA: 0x8c87358
        public static string GetVersion()
        {
            return "2.8.22 f6";
        }

        // PORTED_RVA: 0x8c87398
        public static int GetRequiredWebServiceVersion()
        {
            return 5;
        }

        // PORTED_RVA: 0x8c873a0
        public static string GetWebServiceURL(LanguageSourceData source = null)
        {
            if (source != null && !string.IsNullOrEmpty(source.Google_WebServiceURL))
            {
                return source.Google_WebServiceURL;
            }
            InitializeIfNeeded();
            for (int i = 0; i < Sources.Count; i++)
            {
                if (Sources[i] != null && !string.IsNullOrEmpty(Sources[i].Google_WebServiceURL))
                {
                    return Sources[i].Google_WebServiceURL;
                }
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x8c87958
        public static void SetLanguageAndCode(string LanguageName, string LanguageCode, bool RememberLanguage = true, bool Force = false)
        {
            if (mCurrentLanguage != LanguageName || mLanguageCode != LanguageCode || Force)
            {
                if (RememberLanguage)
                {
                    PersistentStorage.SetSetting_String("I2 Language", LanguageName);
                }
                mCurrentLanguage = LanguageName;
                mLanguageCode = LanguageCode;
                mCurrentCulture = CreateCultureForCode(LanguageCode);
                if (mChangeCultureInfo)
                {
                    SetCurrentCultureInfo();
                }
                IsRight2Left = IsRTL(mLanguageCode);
                HasJoinedWords = GoogleLanguages.LanguageCode_HasJoinedWord(mLanguageCode);
                LocalizeAll(Force);
            }
        }

        // PORTED_RVA: 0x8c8836c
        private static CultureInfo CreateCultureForCode(string code)
        {
            try
            {
                return CultureInfo.CreateSpecificCulture(code);
            }
            catch (Exception)
            {
                return CultureInfo.InvariantCulture;
            }
        }

        // PORTED_RVA: 0x8c88648
        public static void EnableChangingCultureInfo(bool bEnable)
        {
            if (!mChangeCultureInfo && bEnable)
            {
                SetCurrentCultureInfo();
            }
            mChangeCultureInfo = bEnable;
        }

        // PORTED_RVA: 0x8c88460
        private static void SetCurrentCultureInfo()
        {
            Thread.CurrentThread.CurrentCulture = mCurrentCulture;
        }

        // PORTED_RVA: 0x8c86f90
        private static void SelectStartupLanguage()
        {
            if (Sources.Count == 0)
            {
                return;
            }
            string setting_String = PersistentStorage.GetSetting_String("I2 Language", string.Empty);
            string currentDeviceLanguage = GetCurrentDeviceLanguage(false);
            if (!string.IsNullOrEmpty(setting_String) && HasLanguage(setting_String, true, false, true))
            {
                SetLanguageAndCode(setting_String, GetLanguageCode(setting_String), true, false);
                return;
            }
            if (!Sources[0].IgnoreDeviceLanguage)
            {
                string supportedLanguage = GetSupportedLanguage(currentDeviceLanguage, true);
                if (!string.IsNullOrEmpty(supportedLanguage))
                {
                    SetLanguageAndCode(supportedLanguage, GetLanguageCode(supportedLanguage), false, false);
                    return;
                }
            }
            int i = 0;
            for (int count = Sources.Count; i < count; i++)
            {
                for (int j = 0; j < Sources[i].mLanguages.Count; j++)
                {
                    if (Sources[i].mLanguages[j].IsEnabled())
                    {
                        SetLanguageAndCode(Sources[i].mLanguages[j].Name, Sources[i].mLanguages[j].Code, false, false);
                        return;
                    }
                }
            }
        }

        // PORTED_RVA: 0x8c88778
        public static bool HasLanguage(string Language, bool AllowDiscartingRegion = true, bool Initialize = true, bool SkipDisabled = true)
        {
            if (Initialize)
            {
                InitializeIfNeeded();
            }
            int i = 0;
            for (int count = Sources.Count; i < count; i++)
            {
                if (Sources[i].GetLanguageIndex(Language, false, SkipDisabled) >= 0)
                {
                    return true;
                }
            }
            if (AllowDiscartingRegion)
            {
                int j = 0;
                for (int count2 = Sources.Count; j < count2; j++)
                {
                    if (Sources[j].GetLanguageIndex(Language, true, SkipDisabled) >= 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x8c87520
        public static string GetSupportedLanguage(string Language, bool ignoreDisabled = false)
        {
            string languageCode = GoogleLanguages.GetLanguageCode(Language, false);
            if (!string.IsNullOrEmpty(languageCode))
            {
                int i = 0;
                for (int count = Sources.Count; i < count; i++)
                {
                    int languageIndexFromCode = Sources[i].GetLanguageIndexFromCode(languageCode, true, ignoreDisabled);
                    if (languageIndexFromCode >= 0)
                    {
                        return Sources[i].mLanguages[languageIndexFromCode].Name;
                    }
                }
                int j = 0;
                for (int count2 = Sources.Count; j < count2; j++)
                {
                    int languageIndexFromCode2 = Sources[j].GetLanguageIndexFromCode(languageCode, false, ignoreDisabled);
                    if (languageIndexFromCode2 >= 0)
                    {
                        return Sources[j].mLanguages[languageIndexFromCode2].Name;
                    }
                }
            }
            ValueTuple<bool, string> result = LocalizationExtension.LocalizationManager_Language_GetSupportedLanguage(Sources, Language);
            if (result.Item1)
            {
                return result.Item2;
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x8c877ac
        public static string GetLanguageCode(string Language)
        {
            if (Sources.Count == 0)
            {
                UpdateSources();
            }
            int i = 0;
            for (int count = Sources.Count; i < count; i++)
            {
                int languageIndex = Sources[i].GetLanguageIndex(Language, true, true);
                if (languageIndex >= 0)
                {
                    return Sources[i].mLanguages[languageIndex].Code;
                }
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x8c87c7c
        public static string GetLanguageFromCode(string Code, bool exactMatch = true)
        {
            if (Sources.Count == 0)
            {
                UpdateSources();
            }
            int i = 0;
            for (int count = Sources.Count; i < count; i++)
            {
                int languageIndexFromCode = Sources[i].GetLanguageIndexFromCode(Code, exactMatch, false);
                if (languageIndexFromCode >= 0)
                {
                    return Sources[i].mLanguages[languageIndexFromCode].Name;
                }
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x8c88938
        public static List<string> GetAllLanguages(bool SkipDisabled = true)
        {
            if (Sources.Count == 0)
            {
                UpdateSources();
            }
            List<string> Languages = new List<string>();
            int i = 0;
            for (int count = Sources.Count; i < count; i++)
            {
                Languages.AddRange(Sources[i].GetLanguages(SkipDisabled).Where((string x) => !Languages.Contains(x)));
            }
            return Languages;
        }

        // PORTED_RVA: 0x8c88bb0
        public static List<string> GetAllLanguagesCode(bool allowRegions = true, bool SkipDisabled = true)
        {
            List<string> Languages = new List<string>();
            int i = 0;
            for (int count = Sources.Count; i < count; i++)
            {
                Languages.AddRange(Sources[i].GetLanguagesCode(allowRegions, SkipDisabled).Where((string x) => !Languages.Contains(x)));
            }
            return Languages;
        }

        // PORTED_RVA: 0x8c88dec
        public static bool IsLanguageEnabled(string Language)
        {
            int i = 0;
            for (int count = Sources.Count; i < count; i++)
            {
                if (!Sources[i].IsLanguageEnabled(Language))
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8c88ef4
        private static void LoadCurrentLanguage()
        {
            for (int i = 0; i < Sources.Count; i++)
            {
                int languageIndex = Sources[i].GetLanguageIndex(mCurrentLanguage, true, false);
                Sources[i].LoadLanguage(languageIndex, true, true, true, false);
            }
        }

        // PORTED_RVA: 0x8c89024
        public static void PreviewLanguage(string NewLanguage)
        {
            mCurrentLanguage = NewLanguage;
            mLanguageCode = GetLanguageCode(mCurrentLanguage);
            IsRight2Left = IsRTL(mLanguageCode);
            HasJoinedWords = GoogleLanguages.LanguageCode_HasJoinedWord(mLanguageCode);
        }

        // PORTED_RVA: 0x8c86d30
        public static void AutoLoadGlobalParamManagers()
        {
            LocalizationParamsManager[] array = UnityEngine.Object.FindObjectsOfType<LocalizationParamsManager>();
            foreach (LocalizationParamsManager localizationParamsManager in array)
            {
                if (localizationParamsManager._IsGlobalManager && !ParamManagers.Contains(localizationParamsManager))
                {
                    Debug.Log(localizationParamsManager);
                    ParamManagers.Add(localizationParamsManager);
                }
            }
        }

        // PORTED_RVA: 0x8c89120
        public static void ApplyLocalizationParams(ref string translation, bool allowLocalizedParameters = true)
        {
            ApplyLocalizationParams(ref translation, (string p) => GetLocalizationParam(p, null), allowLocalizedParameters);
        }

        // PORTED_RVA: 0x8c846d8
        public static void ApplyLocalizationParams(ref string translation, GameObject root, bool allowLocalizedParameters = true)
        {
            ApplyLocalizationParams(ref translation, (string p) => GetLocalizationParam(p, root), allowLocalizedParameters);
        }

        // PORTED_RVA: 0x8c8976c
        public static void ApplyLocalizationParams(ref string translation, Dictionary<string, object> parameters, bool allowLocalizedParameters = true)
        {
            ApplyLocalizationParams(ref translation, (string p) =>
            {
                object value = null;
                if (parameters.TryGetValue(p, out value))
                {
                    return value;
                }
                return null;
            }, allowLocalizedParameters);
        }

        // PORTED_RVA: 0x8c892e0
        public static void ApplyLocalizationParams(ref string translation, _GetParam getParam, bool allowLocalizedParameters = true)
        {
            if (translation == null)
            {
                return;
            }
            if (CustomApplyLocalizationParams != null && CustomApplyLocalizationParams(ref translation, getParam, allowLocalizedParameters))
            {
                return;
            }
            string text = null;
            int num = 0;
            while (num >= 0 && num < translation.Length)
            {
                int num2 = translation.IndexOf("{[", num, StringComparison.Ordinal);
                if (num2 < 0)
                {
                    break;
                }
                int num3 = translation.IndexOf("]}", num2, StringComparison.Ordinal);
                if (num3 < 0)
                {
                    break;
                }
                int num4 = translation.IndexOf("{[", num2 + 1, StringComparison.Ordinal);
                if (num4 > 0 && num4 < num3)
                {
                    num = num4;
                    continue;
                }
                int num5 = (translation[num2 + 2] == '#') ? 3 : 2;
                string param = translation.Substring(num2 + num5, num3 - num2 - num5);
                string text2 = (string)getParam(param);
                if (text2 != null)
                {
                    if (allowLocalizedParameters)
                    {
                        LanguageSourceData source;
                        TermData termData = GetTermData(text2, out source);
                        if (termData != null)
                        {
                            int languageIndex = source.GetLanguageIndex(CurrentLanguage, true, true);
                            if (languageIndex >= 0)
                            {
                                text2 = termData.GetTranslation(languageIndex, null, false);
                            }
                        }
                    }
                    string oldValue = translation.Substring(num2, num3 - num2 + 2);
                    translation = translation.Replace(oldValue, text2);
                    int result = 0;
                    if (int.TryParse(text2, out result))
                    {
                        text = GoogleLanguages.GetPluralType(CurrentLanguageCode, result).ToString();
                    }
                    num = num2 + text2.Length;
                }
                else
                {
                    num = num3 + 2;
                }
            }
            if (text != null)
            {
                string text3 = "[i2p_" + text + "]";
                int num6 = translation.IndexOf(text3, StringComparison.OrdinalIgnoreCase);
                if (num6 < 0)
                {
                    num6 = 0;
                }
                else
                {
                    num6 += text3.Length;
                }
                int num7 = translation.IndexOf("[i2p_", num6 + 1, StringComparison.OrdinalIgnoreCase);
                if (num7 < 0)
                {
                    num7 = translation.Length;
                }
                translation = translation.Substring(num6, num7 - num6);
            }
        }

        // PORTED_RVA: 0x8c89ac8
        internal static string GetLocalizationParam(string ParamName, GameObject root)
        {
            string text = null;
            if ((bool)root)
            {
                MonoBehaviour[] components = root.GetComponents<MonoBehaviour>();
                int i = 0;
                for (int num = components.Length; i < num; i++)
                {
                    ILocalizationParamsManager localizationParamsManager = components[i] as ILocalizationParamsManager;
                    if (localizationParamsManager != null && components[i].enabled)
                    {
                        text = localizationParamsManager.GetParameterValue(ParamName);
                        if (text != null)
                        {
                            return text;
                        }
                    }
                }
            }
            int j = 0;
            for (int count = ParamManagers.Count; j < count; j++)
            {
                text = ParamManagers[j].GetParameterValue(ParamName);
                if (text != null)
                {
                    return text;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x8c89d50
        private static string GetPluralType(MatchCollection matches, string langCode, _GetParam getParam)
        {
            int i = 0;
            for (int count = matches.Count; i < count; i++)
            {
                Match match = matches[i];
                string value = match.Groups[match.Groups.Count - 1].Value;
                string text = (string)getParam(value);
                if (text != null)
                {
                    int result = 0;
                    if (int.TryParse(text, out result))
                    {
                        return GoogleLanguages.GetPluralType(langCode, result).ToString();
                    }
                }
            }
            return null;
        }

        // PORTED_RVA: 0x8c84b50
        public static string ApplyRTLfix(string line)
        {
            return ApplyRTLfix(line, 0, true);
        }

        // PORTED_RVA: 0x8c847cc
        public static string ApplyRTLfix(string line, int maxCharacters, bool ignoreNumbers)
        {
            if (string.IsNullOrEmpty(line))
            {
                return line;
            }
            char c = line[0];
            if (c == '!' || c == '.' || c == '?')
            {
                line = line.Substring(1) + c;
            }
            int tagStart = -1;
            int tagEnd = 0;
            List<string> list = new List<string>();
            while (I2Utils.FindNextTag(line, tagEnd, out tagStart, out tagEnd))
            {
                char c2 = (char)(65531 - list.Count);
                list.Add(line.Substring(tagStart, tagEnd - tagStart + 1));
                line = line.Substring(0, tagStart) + c2 + line.Substring(tagEnd + 1);
                tagEnd = tagStart + 1;
            }
            line = line.Replace("\r\n", "\n");
            line = I2Utils.SplitLine(line, maxCharacters);
            line = RTLFixer.Fix(line, true, !ignoreNumbers);
            for (int i = 0; i < list.Count; i++)
            {
                line = line.Replace(((char)(65531 - i)).ToString(), I2Utils.ReverseText(list[i]));
            }
            return line;
        }

        // PORTED_RVA: 0x8c8a70c
        public static string FixRTL_IfNeeded(string text, int maxCharacters = 0, bool ignoreNumber = false)
        {
            if (IsRight2Left)
            {
                return ApplyRTLfix(text, maxCharacters, ignoreNumber);
            }
            return text;
        }

        // PORTED_RVA: 0x8c884d8
        public static bool IsRTL(string Code)
        {
            return Array.IndexOf(LanguagesRTL, Code) >= 0;
        }

        // PORTED_RVA: 0x8c86f0c
        public static bool UpdateSources()
        {
            UnregisterDeletededSources();
            RegisterSourceInResources();
            RegisterSceneSources();
            return Sources.Count > 0;
        }

        // PORTED_RVA: 0x8c8a7a8
        private static void UnregisterDeletededSources()
        {
            for (int num = Sources.Count - 1; num >= 0; num--)
            {
                if (Sources[num] == null)
                {
                    RemoveSource(Sources[num]);
                }
            }
        }

        // PORTED_RVA: 0x8c8aa3c
        private static void RegisterSceneSources()
        {
            LanguageSource[] array = (LanguageSource[])Resources.FindObjectsOfTypeAll(typeof(LanguageSource));
            foreach (LanguageSource languageSource in array)
            {
                if (!Sources.Contains(languageSource.mSource))
                {
                    if (languageSource.mSource.owner == null)
                    {
                        languageSource.mSource.owner = languageSource;
                    }
                    AddSource(languageSource.mSource);
                }
            }
        }

        // PORTED_RVA: 0x8c8a8a0
        private static void RegisterSourceInResources()
        {
            string[] globalSources = GlobalSources;
            foreach (string path in globalSources)
            {
                LanguageSourceAsset asset = ResourceManager.pInstance.GetAsset<LanguageSourceAsset>(path);
                if ((bool)asset && !Sources.Contains(asset.mSource))
                {
                    if (!asset.mSource.mIsGlobalSource)
                    {
                        asset.mSource.mIsGlobalSource = true;
                    }
                    asset.mSource.owner = asset;
                    AddSource(asset.mSource);
                }
            }
        }

        // PORTED_RVA: 0x8c8ae98
        private static bool AllowSyncFromGoogle(LanguageSourceData Source)
        {
            if (Callback_AllowSyncFromGoogle == null)
            {
                return true;
            }
            return Callback_AllowSyncFromGoogle(Source);
        }

        // PORTED_RVA: 0x8c8ac44
        internal static void AddSource(LanguageSourceData Source)
        {
            if (Sources.Contains(Source))
            {
                return;
            }
            Sources.Add(Source);
            if (Source.HasGoogleSpreadsheet() && Source.GoogleUpdateFrequency != LanguageSourceData.eGoogleUpdateFrequency.Never && AllowSyncFromGoogle(Source))
            {
                Source.Import_Google_FromCache();
                bool justCheck = false;
                if (Source.GoogleUpdateDelay > 0f)
                {
                    CoroutineManager.Start(Delayed_Import_Google(Source, Source.GoogleUpdateDelay, justCheck));
                }
                else
                {
                    Source.Import_Google(false, justCheck);
                }
            }
            for (int i = 0; i < Source.mLanguages.Count; i++)
            {
                Source.mLanguages[i].SetLoaded(true);
            }
            if (Source.mDictionary.Count == 0)
            {
                Source.UpdateDictionary(true);
            }
        }

        // PORTED_RVA: 0x8c8af38
        private static IEnumerator Delayed_Import_Google(LanguageSourceData source, float delay, bool justCheck)
        {
            yield return new WaitForSeconds(delay);
            if (source != null)
            {
                source.Import_Google(false, justCheck);
            }
        }

        // PORTED_RVA: 0x8c8abc4
        internal static void RemoveSource(LanguageSourceData Source)
        {
            Sources.Remove(Source);
        }

        // PORTED_RVA: 0x8c8b014
        public static bool IsGlobalSource(string SourceName)
        {
            return Array.IndexOf(GlobalSources, SourceName) >= 0;
        }

        // PORTED_RVA: 0x8c8b098
        public static LanguageSourceData GetSourceContaining(string term, bool fallbackToFirst = true)
        {
            if (!string.IsNullOrEmpty(term))
            {
                int i = 0;
                for (int count = Sources.Count; i < count; i++)
                {
                    if (Sources[i].GetTermData(term, false) != null)
                    {
                        return Sources[i];
                    }
                }
            }
            if (!fallbackToFirst || Sources.Count <= 0)
            {
                return null;
            }
            return Sources[0];
        }

        // PORTED_RVA: 0x8c8b244
        public static UnityEngine.Object FindAsset(string value)
        {
            int i = 0;
            for (int count = Sources.Count; i < count; i++)
            {
                UnityEngine.Object @object = Sources[i].FindAsset(value);
                if ((bool)@object)
                {
                    return @object;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x8c8b374
        public static void ApplyDownloadedDataFromGoogle()
        {
            int i = 0;
            for (int count = Sources.Count; i < count; i++)
            {
                Sources[i].ApplyDownloadedDataFromGoogle();
            }
        }

        // PORTED_RVA: 0x8c886dc
        public static string GetCurrentDeviceLanguage(bool force = false)
        {
            if (force || string.IsNullOrEmpty(mCurrentDeviceLanguage))
            {
                DetectDeviceLanguage();
            }
            return mCurrentDeviceLanguage;
        }

        // PORTED_RVA: 0x8c8b450
        private static void DetectDeviceLanguage()
        {
            try
            {
                AndroidJavaClass androidJavaClass = new AndroidJavaClass("java/util/Locale");
                AndroidJavaObject androidJavaObject = androidJavaClass.CallStatic<AndroidJavaObject>("getDefault", Array.Empty<object>());
                mCurrentDeviceLanguage = androidJavaObject.Call<string>("toString", Array.Empty<object>());
                if (!string.IsNullOrEmpty(mCurrentDeviceLanguage))
                {
                    mCurrentDeviceLanguage = mCurrentDeviceLanguage.Replace('_', '-');
                    mCurrentDeviceLanguage = GoogleLanguages.GetLanguageName(mCurrentDeviceLanguage, true, true);
                    if (!string.IsNullOrEmpty(mCurrentDeviceLanguage))
                    {
                        return;
                    }
                }
            }
            catch (Exception)
            {
            }
            mCurrentDeviceLanguage = Application.systemLanguage.ToString();
            ValueTuple<bool, string> result = LocalizationExtension.LocalizationManager_SystemLanguage_DetectChineseLanguage(mCurrentDeviceLanguage);
            if (result.Item1)
            {
                mCurrentDeviceLanguage = result.Item2;
            }
        }

        // PORTED_RVA: 0x8c8b880
        public static void RegisterTarget(ILocalizeTargetDescriptor desc)
        {
            if (mLocalizeTargets.FindIndex((ILocalizeTargetDescriptor x) => x.Name == desc.Name) != -1)
            {
                return;
            }
            for (int i = 0; i < mLocalizeTargets.Count; i++)
            {
                if (mLocalizeTargets[i].Priority > desc.Priority)
                {
                    mLocalizeTargets.Insert(i, desc);
                    return;
                }
            }
            mLocalizeTargets.Add(desc);
        }

        // PORTED_RVA: 0x8c846d0
        public static string GetTranslation(string Term, bool FixForRTL = true, int maxLineLengthForRTL = 0, bool ignoreRTLnumbers = true, bool applyParameters = false, GameObject localParametersRoot = null, string overrideLanguage = null, bool allowLocalizedParameters = true)
        {
            return LocalizationExtension.LocalizationManager_Translation_GetTranslation(Term, FixForRTL, maxLineLengthForRTL, ignoreRTLnumbers, applyParameters, localParametersRoot, overrideLanguage, allowLocalizedParameters);
        }

        // PORTED_RVA: 0x8c8bb40
        public static string GetTermTranslation(string Term, bool FixForRTL = true, int maxLineLengthForRTL = 0, bool ignoreRTLnumbers = true, bool applyParameters = false, GameObject localParametersRoot = null, string overrideLanguage = null, bool allowLocalizedParameters = true)
        {
            return GetTranslation(Term, FixForRTL, maxLineLengthForRTL, ignoreRTLnumbers, applyParameters, localParametersRoot, overrideLanguage, allowLocalizedParameters);
        }

        // PORTED_RVA: 0x8c8bbf0
        [Conditional("UNITY_EDITOR")]
        private static void CheckTermForCyrillic(string term)
        {
            if (!string.IsNullOrEmpty(term) && !AllowedTermCharacters.IsMatch(term))
            {
                Debug.LogError("[I2Loc] Term \"" + term + "\" содержит кириллические символы. Возможен повторный перевод термина");
            }
        }

        // PORTED_RVA: 0x8c8bcf0
        public static bool TryGetTranslation(string Term, out string Translation, bool FixForRTL = true, int maxLineLengthForRTL = 0, bool ignoreRTLnumbers = true, bool applyParameters = false, GameObject localParametersRoot = null, string overrideLanguage = null, bool allowLocalizedParameters = true)
        {
            Translation = LocalizationExtension.LocalizationManager_Translation_TryGetTranslation_InitTerm();
            if (string.IsNullOrEmpty(Term))
            {
                return false;
            }
            InitializeIfNeeded();
            int i = 0;
            for (int count = Sources.Count; i < count; i++)
            {
                if (Sources[i].TryGetTranslation(Term, out Translation, overrideLanguage, null, false, false))
                {
                    if (applyParameters)
                    {
                        ApplyLocalizationParams(ref Translation, localParametersRoot, allowLocalizedParameters);
                    }
                    if (IsRight2Left && FixForRTL)
                    {
                        Translation = ApplyRTLfix(Translation, maxLineLengthForRTL, ignoreRTLnumbers);
                    }
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x672d134
        public static T GetTranslatedObject<T>(string AssetName, Localize optionalLocComp = null) where T : UnityEngine.Object
        {
            if (optionalLocComp != null)
            {
                return optionalLocComp.FindTranslatedObject<T>(AssetName);
            }
            T val = FindAsset(AssetName) as T;
            if ((bool)(UnityEngine.Object)val)
            {
                return val;
            }
            return ResourceManager.pInstance.GetAsset<T>(AssetName);
        }

        // PORTED_RVA: 0x672d284
        public static T GetTranslatedObjectByTermName<T>(string Term, Localize optionalLocComp = null) where T : UnityEngine.Object
        {
            return GetTranslatedObject<T>(GetTranslation(Term, false, 0, true, false, null, null, true), null);
        }

        // PORTED_RVA: 0x8c8bf04
        public static string GetAppName(string languageCode)
        {
            if (!string.IsNullOrEmpty(languageCode))
            {
                for (int i = 0; i < Sources.Count; i++)
                {
                    if (string.IsNullOrEmpty(Sources[i].mTerm_AppName))
                    {
                        continue;
                    }
                    int languageIndexFromCode = Sources[i].GetLanguageIndexFromCode(languageCode, false, false);
                    if (languageIndexFromCode < 0)
                    {
                        continue;
                    }
                    TermData termData = Sources[i].GetTermData(Sources[i].mTerm_AppName, false);
                    if (termData != null)
                    {
                        string translation = termData.GetTranslation(languageIndexFromCode, null, false);
                        if (!string.IsNullOrEmpty(translation))
                        {
                            return translation;
                        }
                    }
                }
            }
            return Application.productName;
        }

        // PORTED_RVA: 0x8c8855c
        public static void LocalizeAll(bool Force = false)
        {
            LoadCurrentLanguage();
            if (!Application.isPlaying)
            {
                DoLocalizeAll(Force);
                return;
            }
            mLocalizeIsScheduledWithForcedValue |= Force;
            if (!mLocalizeIsScheduled)
            {
                CoroutineManager.Start(Coroutine_LocalizeAll());
            }
        }

        // PORTED_RVA: 0x8c8c280
        private static IEnumerator Coroutine_LocalizeAll()
        {
            mLocalizeIsScheduled = true;
            yield return null;
            mLocalizeIsScheduled = false;
            bool force = mLocalizeIsScheduledWithForcedValue;
            mLocalizeIsScheduledWithForcedValue = false;
            DoLocalizeAll(force);
        }

        // PORTED_RVA: 0x8c8c11c
        private static void DoLocalizeAll(bool Force = false)
        {
            Localize[] array = (Localize[])Resources.FindObjectsOfTypeAll(typeof(Localize));
            int i = 0;
            for (int num = array.Length; i < num; i++)
            {
                array[i].OnLocalize(Force);
            }
            if (OnLocalizeEvent != null)
            {
                OnLocalizeEvent();
            }
        }

        // PORTED_RVA: 0x8c8c300
        public static List<string> GetCategories()
        {
            List<string> list = new List<string>();
            int i = 0;
            for (int count = Sources.Count; i < count; i++)
            {
                Sources[i].GetCategories(false, list);
            }
            return list;
        }

        // PORTED_RVA: 0x8c8c424
        public static List<string> GetTermsList(string Category = null)
        {
            if (Sources.Count == 0)
            {
                UpdateSources();
            }
            if (Sources.Count == 1)
            {
                return Sources[0].GetTermsList(Category);
            }
            HashSet<string> hashSet = new HashSet<string>();
            int i = 0;
            for (int count = Sources.Count; i < count; i++)
            {
                hashSet.UnionWith(Sources[i].GetTermsList(Category));
            }
            return new List<string>(hashSet);
        }

        // PORTED_RVA: 0x8c8c670
        public static TermData GetTermData(string term)
        {
            InitializeIfNeeded();
            int i = 0;
            for (int count = Sources.Count; i < count; i++)
            {
                TermData termData = Sources[i].GetTermData(term, false);
                if (termData != null)
                {
                    return termData;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x8c89868
        public static TermData GetTermData(string term, out LanguageSourceData source)
        {
            InitializeIfNeeded();
            int i = 0;
            for (int count = Sources.Count; i < count; i++)
            {
                TermData termData = Sources[i].GetTermData(term, false);
                if (termData != null)
                {
                    source = Sources[i];
                    return termData;
                }
            }
            source = null;
            return null;
        }
    }
}
