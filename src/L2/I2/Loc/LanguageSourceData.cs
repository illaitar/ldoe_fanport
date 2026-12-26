// PORTED_CLASS: I2.Loc.LanguageSourceData
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

namespace I2.Loc
{
    [Serializable]
    [ExecuteInEditMode]
    public class LanguageSourceData
    {
        public enum MissingTranslationAction
        {
            Empty = 0,
            Fallback = 1,
            ShowWarning = 2,
            ShowTerm = 3
        }

        public enum eAllowUnloadLanguages
        {
            Never = 0,
            OnlyInDevice = 1,
            EditorAndDevice = 2
        }

        public enum eGoogleUpdateFrequency
        {
            Always = 0,
            Never = 1,
            Daily = 2,
            Weekly = 3,
            Monthly = 4,
            OnlyOnce = 5,
            EveryOtherDay = 6
        }

        public enum eGoogleUpdateSynchronization
        {
            Manual = 0,
            OnSceneLoaded = 1,
            AsSoonAsDownloaded = 2
        }

        [NonSerialized]
        public ILanguageSource owner;
        public bool UserAgreesToHaveItOnTheScene;
        public bool UserAgreesToHaveItInsideThePluginsFolder;
        public bool GoogleLiveSyncIsUptoDate;
        public bool mIsGlobalSource;
        public List<TermData> mTerms;
        public bool CaseInsensitiveTerms;
        [NonSerialized]
        public Dictionary<string, TermData> mDictionary;
        public MissingTranslationAction OnMissingTranslation;
        public string mTerm_AppName;
        public List<LanguageData> mLanguages;
        public bool IgnoreDeviceLanguage;
        public eAllowUnloadLanguages _AllowUnloadingLanguages;
        public string Google_WebServiceURL;
        public string Google_SpreadsheetKey;
        public string Google_SpreadsheetName;
        public string Google_LastUpdatedVersion;
        public eGoogleUpdateFrequency GoogleUpdateFrequency;
        public eGoogleUpdateFrequency GoogleInEditorCheckFrequency;
        public eGoogleUpdateSynchronization GoogleUpdateSynchronization;
        public float GoogleUpdateDelay;
        public List<UnityEngine.Object> Assets;
        [NonSerialized]
        public Dictionary<string, UnityEngine.Object> mAssetDictionary;
        private string mDelayedGoogleData;
        public static string EmptyCategory;
        public static char[] CategorySeparators;

        // PORTED_RVA: 0x8c7a140
        // PORTED_RVA: 0x8c7a5e8
        public event LanguageSource.fnOnSourceUpdated Event_OnSourceUpdateFromGoogle;

        // PORTED_RVA: 0x8c81bb8
        static LanguageSourceData()
        {
            EmptyCategory = "Default";
            CategorySeparators = "/\\".ToCharArray();
        }

        // PORTED_RVA: 0x8c79eb4
        public LanguageSourceData()
        {
            GoogleLiveSyncIsUptoDate = true;
            mTerms = new List<TermData>();
            mDictionary = new Dictionary<string, TermData>(StringComparer.Ordinal);
            OnMissingTranslation = MissingTranslationAction.Fallback;
            mLanguages = new List<LanguageData>();
            GoogleUpdateFrequency = eGoogleUpdateFrequency.Weekly;
            GoogleInEditorCheckFrequency = eGoogleUpdateFrequency.Daily;
            GoogleUpdateSynchronization = eGoogleUpdateSynchronization.OnSceneLoaded;
            Assets = new List<UnityEngine.Object>();
            mAssetDictionary = new Dictionary<string, UnityEngine.Object>(StringComparer.Ordinal);
        }

        public UnityEngine.Object ownerObject
        {
            // PORTED_RVA: 0x8c7a56c
            get
            {
                return owner as UnityEngine.Object;
            }
        }

        // PORTED_RVA: 0x8c79894
        public void Awake()
        {
            LocalizationManager.AddSource(this);
            UpdateDictionary(false);
            UpdateAssetDictionary();
            LocalizationManager.LocalizeAll(true);
        }

        // PORTED_RVA: 0x8c79928
        public void OnDestroy()
        {
            LocalizationManager.RemoveSource(this);
        }

        // PORTED_RVA: 0x8c7ad90
        public bool IsEqualTo(LanguageSourceData Source)
        {
            if (Source.mLanguages.Count != mLanguages.Count)
            {
                return false;
            }
            int i = 0;
            for (int langCount = mLanguages.Count; i < langCount; i++)
            {
                if (Source.GetLanguageIndex(mLanguages[i].Name, true, true) < 0)
                {
                    return false;
                }
            }
            if (Source.mTerms.Count != mTerms.Count)
            {
                return false;
            }
            for (int j = 0; j < mTerms.Count; j++)
            {
                if (Source.GetTermData(mTerms[j].Term, false) == null)
                {
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8c7b134
        internal bool ManagerHasASimilarSource()
        {
            int idx = 0;
            for (int total = LocalizationManager.Sources.Count; idx < total; idx++)
            {
                LanguageSourceData candidate = LocalizationManager.Sources[idx];
                if (candidate != null && candidate.IsEqualTo(this) && candidate != this)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x8c7b244
        public void ClearAllData()
        {
            mTerms.Clear();
            mLanguages.Clear();
            mDictionary.Clear();
            mAssetDictionary.Clear();
        }

        // PORTED_RVA: 0x8c7b328
        public bool IsGlobalSource()
        {
            return mIsGlobalSource;
        }

        // PORTED_RVA: 0x8c7b330
        public void Editor_SetDirty()
        {
        }

        // PORTED_RVA: 0x8c7a988
        public void UpdateAssetDictionary()
        {
            Assets.RemoveAll((UnityEngine.Object x) => x == null);
            mAssetDictionary = Assets.Distinct().GroupBy((UnityEngine.Object o) => o.name, StringComparer.Ordinal).ToDictionary((IGrouping<string, UnityEngine.Object> g) => g.Key, (IGrouping<string, UnityEngine.Object> g) => g.First(), StringComparer.Ordinal);
        }

        // PORTED_RVA: 0x8c7b334
        public UnityEngine.Object FindAsset(string Name)
        {
            if (Assets != null)
            {
                if (mAssetDictionary == null || mAssetDictionary.Count != Assets.Count)
                {
                    UpdateAssetDictionary();
                }
                UnityEngine.Object found;
                if (mAssetDictionary.TryGetValue(Name, out found))
                {
                    return found;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x8c7b408
        public bool HasAsset(UnityEngine.Object Obj)
        {
            return Assets.Contains(Obj);
        }

        // PORTED_RVA: 0x8c7b460
        public void AddAsset(UnityEngine.Object Obj)
        {
            if (!Assets.Contains(Obj))
            {
                Assets.Add(Obj);
                UpdateAssetDictionary();
            }
        }

        // PORTED_RVA: 0x8c7b548
        private string Export_Language_to_Cache(int langIndex, bool fillTermWithFallback)
        {
            if (!mLanguages[langIndex].IsLoaded())
            {
                return null;
            }
            StringBuilder sb = new StringBuilder();
            for (int idx = 0; idx < mTerms.Count; idx++)
            {
                if (idx > 0)
                {
                    sb.Append("[i2t]");
                }
                TermData td = mTerms[idx];
                sb.Append(td.Term);
                sb.Append("=");
                string val = td.Languages[langIndex];
                if (OnMissingTranslation == MissingTranslationAction.Fallback && string.IsNullOrEmpty(val) && TryGetFallbackTranslation(td, out val, langIndex, null, true))
                {
                    sb.Append("[i2fb]");
                    if (fillTermWithFallback)
                    {
                        td.Languages[langIndex] = val;
                    }
                }
                if (!string.IsNullOrEmpty(val))
                {
                    sb.Append(val);
                }
            }
            return sb.ToString();
        }

        // PORTED_RVA: 0x8c7ba68
        public string Export_I2CSV(string Category, char Separator = ',', bool specializationsAsRows = true, bool sortRows = true)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Key[*]Type[*]Desc");
            foreach (LanguageData lang in mLanguages)
            {
                sb.Append("[*]");
                if (!lang.IsEnabled())
                {
                    sb.Append('$');
                }
                sb.Append(GoogleLanguages.GetCodedLanguage(lang.Name, lang.Code));
            }
            sb.Append("[ln]");
            if (sortRows)
            {
                mTerms.Sort((TermData a, TermData b) => string.CompareOrdinal(a.Term, b.Term));
            }
            int langCount = mLanguages.Count;
            bool isFirst = true;
            foreach (TermData td in mTerms)
            {
                string keyName;
                if (string.IsNullOrEmpty(Category) || (Category == EmptyCategory && td.Term.IndexOfAny(CategorySeparators) < 0))
                {
                    keyName = td.Term;
                }
                else
                {
                    if (!td.Term.StartsWith(Category + "/", StringComparison.Ordinal) || !(Category != td.Term))
                    {
                        continue;
                    }
                    keyName = td.Term.Substring(Category.Length + 1);
                }
                if (!isFirst)
                {
                    sb.Append("[ln]");
                }
                isFirst = false;
                if (!specializationsAsRows)
                {
                    AppendI2Term(sb, langCount, keyName, td, Separator, null);
                    continue;
                }
                List<string> specs = td.GetAllSpecializations();
                for (int i = 0; i < specs.Count; i++)
                {
                    if (i != 0)
                    {
                        sb.Append("[ln]");
                    }
                    string spec = specs[i];
                    AppendI2Term(sb, langCount, keyName, td, Separator, spec);
                }
            }
            return sb.ToString();
        }

        // PORTED_RVA: 0x8c7c168
        private static void AppendI2Term(StringBuilder Builder, int nLanguages, string Term, TermData termData, char Separator, string forceSpecialization)
        {
            AppendI2Text(Builder, Term);
            if (!string.IsNullOrEmpty(forceSpecialization) && forceSpecialization != "Any")
            {
                Builder.Append("[");
                Builder.Append(forceSpecialization);
                Builder.Append("]");
            }
            Builder.Append("[*]");
            Builder.Append(termData.TermType.ToString());
            Builder.Append("[*]");
            Builder.Append(termData.Description);
            for (int i = 0; i < Mathf.Min(nLanguages, termData.Languages.Length); i++)
            {
                Builder.Append("[*]");
                string entry = termData.Languages[i];
                if (!string.IsNullOrEmpty(forceSpecialization))
                {
                    entry = termData.GetTranslation(i, forceSpecialization, false);
                }
                AppendI2Text(Builder, entry);
            }
        }

        // PORTED_RVA: 0x8c7c3c4
        private static void AppendI2Text(StringBuilder Builder, string text)
        {
            if (!string.IsNullOrEmpty(text))
            {
                if (text.StartsWith("'", StringComparison.Ordinal) || text.StartsWith("=", StringComparison.Ordinal))
                {
                    Builder.Append('\'');
                }
                Builder.Append(text);
            }
        }

        // PORTED_RVA: 0x8c7c498
        public string Export_CSV(string Category, char Separator = ',', bool specializationsAsRows = true, bool sortRows = true)
        {
            StringBuilder sb = new StringBuilder();
            int langCount = mLanguages.Count;
            sb.AppendFormat("Key{0}Type{0}Desc", Separator);
            foreach (LanguageData lang in mLanguages)
            {
                sb.Append(Separator);
                if (!lang.IsEnabled())
                {
                    sb.Append('$');
                }
                AppendString(sb, GoogleLanguages.GetCodedLanguage(lang.Name, lang.Code), Separator);
            }
            sb.Append("\n");
            if (sortRows)
            {
                mTerms.Sort((TermData a, TermData b) => string.CompareOrdinal(a.Term, b.Term));
            }
            foreach (TermData td in mTerms)
            {
                string keyName;
                if (string.IsNullOrEmpty(Category) || (Category == EmptyCategory && td.Term.IndexOfAny(CategorySeparators) < 0))
                {
                    keyName = td.Term;
                }
                else
                {
                    if (!td.Term.StartsWith(Category + "/", StringComparison.Ordinal) || !(Category != td.Term))
                    {
                        continue;
                    }
                    keyName = td.Term.Substring(Category.Length + 1);
                }
                if (specializationsAsRows)
                {
                    foreach (string spec in td.GetAllSpecializations())
                    {
                        AppendTerm(sb, langCount, keyName, td, spec, Separator);
                    }
                }
                else
                {
                    AppendTerm(sb, langCount, keyName, td, null, Separator);
                }
            }
            return sb.ToString();
        }

        // PORTED_RVA: 0x8c7cd94
        private static void AppendTerm(StringBuilder Builder, int nLanguages, string Term, TermData termData, string specialization, char Separator)
        {
            AppendString(Builder, Term, Separator);
            if (!string.IsNullOrEmpty(specialization) && specialization != "Any")
            {
                Builder.AppendFormat("[{0}]", specialization);
            }
            Builder.Append(Separator);
            Builder.Append(termData.TermType.ToString());
            Builder.Append(Separator);
            AppendString(Builder, termData.Description, Separator);
            for (int i = 0; i < Mathf.Min(nLanguages, termData.Languages.Length); i++)
            {
                Builder.Append(Separator);
                string entry = termData.Languages[i];
                if (!string.IsNullOrEmpty(specialization))
                {
                    entry = termData.GetTranslation(i, specialization, false);
                }
                AppendTranslation(Builder, entry, Separator, null);
            }
            Builder.Append("\n");
        }

        // PORTED_RVA: 0x8c7cc14
        private static void AppendString(StringBuilder Builder, string Text, char Separator)
        {
            if (!string.IsNullOrEmpty(Text))
            {
                Text = Text.Replace("\\n", "\n");
                if (Text.IndexOfAny((Separator + "\n\"").ToCharArray()) >= 0)
                {
                    Text = Text.Replace("\"", "\"\"");
                    Builder.AppendFormat("\"{0}\"", Text);
                }
                else
                {
                    Builder.Append(Text);
                }
            }
        }

        // PORTED_RVA: 0x8c7cff4
        private static void AppendTranslation(StringBuilder Builder, string Text, char Separator, string tags)
        {
            if (!string.IsNullOrEmpty(Text))
            {
                Text = Text.Replace("\\n", "\n");
                if (Text.IndexOfAny((Separator + "\n\"").ToCharArray()) >= 0)
                {
                    Text = Text.Replace("\"", "\"\"");
                    Builder.AppendFormat("\"{0}{1}\"", tags, Text);
                }
                else
                {
                    Builder.Append(tags);
                    Builder.Append(Text);
                }
            }
        }

        // PORTED_RVA: 0x8c7d18c
        public UnityWebRequest Export_Google_CreateWWWcall(eSpreadsheetUpdateMode UpdateMode = eSpreadsheetUpdateMode.Replace)
        {
            string payload = Export_Google_CreateData();
            WWWForm form = new WWWForm();
            form.AddField("key", Google_SpreadsheetKey);
            form.AddField("action", "SetLanguageSource");
            form.AddField("data", payload);
            form.AddField("updateMode", UpdateMode.ToString());
            UnityWebRequest req = UnityWebRequest.Post(LocalizationManager.GetWebServiceURL(this), form);
            I2Utils.SendWebRequest(req);
            return req;
        }

        // PORTED_RVA: 0x8c7d354
        private string Export_Google_CreateData()
        {
            List<string> cats = GetCategories(true, null);
            StringBuilder sb = new StringBuilder();
            bool isFirst = true;
            foreach (string cat in cats)
            {
                if (isFirst)
                {
                    isFirst = false;
                }
                else
                {
                    sb.Append("<I2Loc>");
                }
                string csv = Export_I2CSV(cat, ',', true, true);
                sb.Append(cat);
                sb.Append("<I2Loc>");
                sb.Append(csv);
            }
            return sb.ToString();
        }

        // PORTED_RVA: 0x8c7d838
        public string Import_CSV(string Category, string CSVstring, eSpreadsheetUpdateMode UpdateMode = eSpreadsheetUpdateMode.Replace, char Separator = ',')
        {
            List<string[]> rows = LocalizationReader.ReadCSV(CSVstring, Separator);
            return Import_CSV(Category, rows, UpdateMode);
        }

        // PORTED_RVA: 0x8c7e470
        public string Import_I2CSV(string Category, string I2CSVstring, eSpreadsheetUpdateMode UpdateMode = eSpreadsheetUpdateMode.Replace)
        {
            List<string[]> rows = LocalizationReader.ReadI2CSV(I2CSVstring);
            return Import_CSV(Category, rows, UpdateMode);
        }

        // PORTED_RVA: 0x8c7d870
        public string Import_CSV(string Category, List<string[]> CSV, eSpreadsheetUpdateMode UpdateMode = eSpreadsheetUpdateMode.Replace)
        {
            string[] header = CSV[0];
            int langStartCol = 1;
            int typeCol = -1;
            int descCol = -1;
            string[] keyHeaders = new string[] { "Key" };
            string[] typeHeaders = new string[] { "Type" };
            string[] descHeaders = new string[] { "Desc", "Description" };
            if (header.Length > 1 && ArrayContains(header[0], keyHeaders))
            {
                if (UpdateMode == eSpreadsheetUpdateMode.Replace)
                {
                    ClearAllData();
                }
                if (header.Length > 2)
                {
                    if (ArrayContains(header[1], typeHeaders))
                    {
                        typeCol = 1;
                        langStartCol = 2;
                    }
                    if (ArrayContains(header[1], descHeaders))
                    {
                        descCol = 1;
                        langStartCol = 2;
                    }
                }
                if (header.Length > 3)
                {
                    if (ArrayContains(header[2], typeHeaders))
                    {
                        typeCol = 2;
                        langStartCol = 3;
                    }
                    if (ArrayContains(header[2], descHeaders))
                    {
                        descCol = 2;
                        langStartCol = 3;
                    }
                }
                int langColsCount = Mathf.Max(header.Length - langStartCol, 0);
                int[] colToLangIdx = new int[langColsCount];
                for (int col = 0; col < langColsCount; col++)
                {
                    if (string.IsNullOrEmpty(header[col + langStartCol]))
                    {
                        colToLangIdx[col] = -1;
                        continue;
                    }
                    string rawHeader = header[col + langStartCol];
                    bool isDisabled = false;
                    if (rawHeader.StartsWith("$", StringComparison.Ordinal))
                    {
                        isDisabled = true;
                        rawHeader = rawHeader.Substring(1);
                    }
                    string unpackedName;
                    string unpackedCode;
                    GoogleLanguages.UnPackCodeFromLanguageName(rawHeader, out unpackedName, out unpackedCode);
                    int langIdx = string.IsNullOrEmpty(unpackedCode) ? GetLanguageIndex(unpackedName, true, false) : GetLanguageIndexFromCode(unpackedCode, true, false);
                    if (langIdx < 0)
                    {
                        LanguageData newLang = new LanguageData();
                        newLang.Name = unpackedName;
                        newLang.Code = unpackedCode;
                        newLang.Flags = (byte)(isDisabled ? 1 : 0);
                        mLanguages.Add(newLang);
                        langIdx = mLanguages.Count - 1;
                    }
                    colToLangIdx[col] = langIdx;
                }
                int totalLangs = mLanguages.Count;
                int t = 0;
                for (int termCount = mTerms.Count; t < termCount; t++)
                {
                    TermData existing = mTerms[t];
                    if (existing.Languages.Length < totalLangs)
                    {
                        Array.Resize(ref existing.Languages, totalLangs);
                        Array.Resize(ref existing.Flags, totalLangs);
                    }
                }
                int rowIdx = 1;
                for (int rowCount = CSV.Count; rowIdx < rowCount; rowIdx++)
                {
                    header = CSV[rowIdx];
                    string Term = header[0];
                    string spec = null;
                    if (Term.EndsWith("]", StringComparison.Ordinal))
                    {
                        int bracketPos = Term.LastIndexOf('[');
                        if (bracketPos > 0)
                        {
                            spec = Term.Substring(bracketPos + 1, Term.Length - bracketPos - 2);
                            if (spec == "touch")
                            {
                                spec = "Touch";
                            }
                            Term = Term.Remove(bracketPos);
                        }
                    }
                    ValidateFullTerm(ref Term);
                    if (string.IsNullOrEmpty(Term) || IsCyrillic(Term) || IsVersion(Term))
                    {
                        continue;
                    }
                    TermData td = GetTermData(Term, false);
                    if (td == null)
                    {
                        td = new TermData();
                        td.Term = Term;
                        td.Languages = new string[mLanguages.Count];
                        td.Flags = new byte[mLanguages.Count];
                        for (int k = 0; k < mLanguages.Count; k++)
                        {
                            td.Languages[k] = string.Empty;
                        }
                        mTerms.Add(td);
                        mDictionary.Add(Term, td);
                    }
                    else if (UpdateMode == eSpreadsheetUpdateMode.AddNewTerms)
                    {
                        continue;
                    }
                    if (typeCol > 0)
                    {
                        td.TermType = GetTermType(header[typeCol]);
                    }
                    if (descCol > 0)
                    {
                        td.Description = header[descCol];
                    }
                    for (int col = 0; col < colToLangIdx.Length && col < header.Length - langStartCol; col++)
                    {
                        if (!string.IsNullOrEmpty(header[col + langStartCol]))
                        {
                            int targetLang = colToLangIdx[col];
                            if (targetLang >= 0)
                            {
                                string cell = header[col + langStartCol];
                                if (cell == "-")
                                {
                                    cell = string.Empty;
                                }
                                else if (cell == "")
                                {
                                    cell = null;
                                }
                                td.SetTranslation(targetLang, cell, spec);
                            }
                        }
                    }
                }
                if (Application.isPlaying)
                {
                    SaveLanguages(HasUnloadedLanguages(), PersistentStorage.eFileType.Temporal);
                }
                return string.Empty;
            }
            return "Bad Spreadsheet Format.\nFirst columns should be 'Key', 'Type' and 'Desc'";
        }

        // PORTED_RVA: 0x8c7e864
        private static bool IsCyrillic(string text)
        {
            return Regex.IsMatch(text, @"^[\p{IsCyrillic}0-9 _\-\.,:;!\?\(\)@#]+$");
        }

        // PORTED_RVA: 0x8c7e8d4
        private static bool IsVersion(string text)
        {
            Version parsed;
            return Version.TryParse(text, out parsed);
        }

        // PORTED_RVA: 0x8c7e4a4
        private bool ArrayContains(string MainText, params string[] texts)
        {
            int idx = 0;
            for (int len = texts.Length; idx < len; idx++)
            {
                if (MainText.IndexOf(texts[idx], StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x8c7e8f0
        public static eTermType GetTermType(string type)
        {
            int idx = 0;
            for (int max = 10; idx <= max; idx++)
            {
                if (string.Equals(((eTermType)idx).ToString(), type, StringComparison.OrdinalIgnoreCase))
                {
                    return (eTermType)idx;
                }
            }
            return eTermType.Text;
        }

        // PORTED_RVA: 0x8c7ebec
        private void Import_Language_from_Cache(int langIndex, string langData, bool useFallback, bool onlyCurrentSpecialization)
        {
            int pos = 0;
            while (pos < langData.Length)
            {
                int nextEntry = langData.IndexOf("[i2t]", pos, StringComparison.Ordinal);
                if (nextEntry < 0)
                {
                    nextEntry = langData.Length;
                }
                int eqPos = langData.IndexOf("=", pos, StringComparison.Ordinal);
                if (eqPos >= nextEntry)
                {
                    break;
                }
                string key = langData.Substring(pos, eqPos - pos);
                pos = nextEntry + 5;
                TermData td = GetTermData(key, false);
                if (td != null)
                {
                    string val = null;
                    if (eqPos + 1 != nextEntry)
                    {
                        val = langData.Substring(eqPos + 1, nextEntry - eqPos - 1);
                        if (val.StartsWith("[i2fb]", StringComparison.Ordinal))
                        {
                            val = useFallback ? val.Substring(6) : null;
                        }
                        if (onlyCurrentSpecialization && val != null)
                        {
                            val = SpecializationManager.GetSpecializedText(val, null);
                        }
                    }
                    td.Languages[langIndex] = val;
                }
            }
        }

        // PORTED_RVA: 0x8c7edf0
        public static void FreeUnusedLanguages()
        {
            LanguageSourceData src = LocalizationManager.Sources[0];
            int currentIdx = src.GetLanguageIndex(LocalizationManager.CurrentLanguage, true, true);
            for (int t = 0; t < src.mTerms.Count; t++)
            {
                TermData td = src.mTerms[t];
                for (int l = 0; l < td.Languages.Length; l++)
                {
                    if (l != currentIdx)
                    {
                        td.Languages[l] = null;
                    }
                }
            }
        }

        // PORTED_RVA: 0x8c7ef58
        public void Import_Google_FromCache()
        {
            if (GoogleUpdateFrequency == eGoogleUpdateFrequency.Never || !I2Utils.IsPlaying())
            {
                return;
            }
            string prefKey = GetSourcePlayerPrefName();
            string cached = PersistentStorage.LoadFile(PersistentStorage.eFileType.Persistent, "I2Source_" + prefKey + ".loc", false);
            if (string.IsNullOrEmpty(cached))
            {
                return;
            }
            if (cached.StartsWith("[i2e]", StringComparison.Ordinal))
            {
                cached = StringObfucator.Decode(cached.Substring(5, cached.Length - 5));
            }
            bool valid = false;
            string cachedVer = Google_LastUpdatedVersion;
            if (PersistentStorage.HasSetting("I2SourceVersion_" + prefKey))
            {
                cachedVer = PersistentStorage.GetSetting_String("I2SourceVersion_" + prefKey, Google_LastUpdatedVersion);
                valid = IsNewerVersion(Google_LastUpdatedVersion, cachedVer);
            }
            if (!valid)
            {
                PersistentStorage.DeleteFile(PersistentStorage.eFileType.Persistent, "I2Source_" + prefKey + ".loc", false);
                PersistentStorage.DeleteSetting("I2SourceVersion_" + prefKey);
                return;
            }
            if (cachedVer.Length > 19)
            {
                cachedVer = string.Empty;
            }
            Google_LastUpdatedVersion = cachedVer;
            Import_Google_Result(cached, eSpreadsheetUpdateMode.Replace, false);
        }

        // PORTED_RVA: 0x8c7f358
        private bool IsNewerVersion(string currentVersion, string newVersion)
        {
            if (string.IsNullOrEmpty(newVersion))
            {
                return false;
            }
            if (string.IsNullOrEmpty(currentVersion))
            {
                return true;
            }
            long newNum;
            long curNum;
            if (!long.TryParse(newVersion, out newNum) || !long.TryParse(currentVersion, out curNum))
            {
                return true;
            }
            return newNum > curNum;
        }

        // PORTED_RVA: 0x8c7fa20
        public void Import_Google(bool ForceUpdate, bool justCheck)
        {
            if ((!ForceUpdate && GoogleUpdateFrequency == eGoogleUpdateFrequency.Never) || !I2Utils.IsPlaying())
            {
                return;
            }
            eGoogleUpdateFrequency freq = GoogleUpdateFrequency;
            string prefKey = GetSourcePlayerPrefName();
            if (!ForceUpdate && freq != eGoogleUpdateFrequency.Always)
            {
                string lastStr = PersistentStorage.GetSetting_String("LastGoogleUpdate_" + prefKey, "");
                try
                {
                    DateTime lastDt;
                    if (DateTime.TryParse(lastStr, out lastDt))
                    {
                        double elapsedDays = (DateTime.Now - lastDt).TotalDays;
                        switch (freq)
                        {
                            case eGoogleUpdateFrequency.Daily:
                                if (elapsedDays < 1.0)
                                {
                                    return;
                                }
                                break;
                            case eGoogleUpdateFrequency.Weekly:
                                if (elapsedDays < 8.0)
                                {
                                    return;
                                }
                                break;
                            case eGoogleUpdateFrequency.Monthly:
                                if (elapsedDays < 31.0)
                                {
                                    return;
                                }
                                break;
                            case eGoogleUpdateFrequency.OnlyOnce:
                                return;
                            case eGoogleUpdateFrequency.EveryOtherDay:
                                if (elapsedDays < 2.0)
                                {
                                    return;
                                }
                                break;
                        }
                    }
                }
                catch (Exception)
                {
                }
            }
            PersistentStorage.SetSetting_String("LastGoogleUpdate_" + prefKey, DateTime.Now.ToString());
            CoroutineManager.Start(Import_Google_Coroutine(ForceUpdate, justCheck));
        }

        // PORTED_RVA: 0x8c7f198
        private string GetSourcePlayerPrefName()
        {
            if (owner == null)
            {
                return null;
            }
            string name = (owner as UnityEngine.Object).name;
            if (!string.IsNullOrEmpty(Google_SpreadsheetKey))
            {
                name += Google_SpreadsheetKey;
            }
            if (Array.IndexOf(LocalizationManager.GlobalSources, (owner as UnityEngine.Object).name) >= 0)
            {
                return name;
            }
            return SceneManager.GetActiveScene().name + "_" + name;
        }

        // PORTED_RVA: 0x8c7fcf4
        private IEnumerator Import_Google_Coroutine(bool forceUpdate, bool JustCheck)
        {
            UnityWebRequest www = Import_Google_CreateWWWcall(forceUpdate, JustCheck);
            if (www == null)
            {
                yield break;
            }
            while (!www.isDone)
            {
                yield return null;
            }
            byte[] rawBytes = www.downloadHandler.data;
            if (string.IsNullOrEmpty(www.error) && rawBytes != null)
            {
                string body = Encoding.UTF8.GetString(rawBytes, 0, rawBytes.Length);
                bool emptyResponse = string.IsNullOrEmpty(body) || body == "\"\"";
                if (JustCheck)
                {
                    if (!emptyResponse)
                    {
                        Debug.LogWarning("Spreadsheet is not up-to-date and Google Live Synchronization is enabled\nWhen playing in the device the Spreadsheet will be downloaded and translations may not behave as what you see in the editor.\nTo fix this, Import or Export replace to Google");
                        GoogleLiveSyncIsUptoDate = false;
                    }
                    yield break;
                }
                if (!emptyResponse)
                {
                    mDelayedGoogleData = body;
                    switch (GoogleUpdateSynchronization)
                    {
                        case eGoogleUpdateSynchronization.OnSceneLoaded:
                            SceneManager.sceneLoaded += ApplyDownloadedDataOnSceneLoaded;
                            break;
                        case eGoogleUpdateSynchronization.AsSoonAsDownloaded:
                            ApplyDownloadedDataFromGoogle();
                            break;
                    }
                    yield break;
                }
            }
            if (Event_OnSourceUpdateFromGoogle != null)
            {
                Event_OnSourceUpdateFromGoogle(this, false, www.error);
            }
            Debug.Log("Language Source was up-to-date with Google Spreadsheet");
        }

        // PORTED_RVA: 0x8c7fd88
        private void ApplyDownloadedDataOnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            SceneManager.sceneLoaded -= ApplyDownloadedDataOnSceneLoaded;
            ApplyDownloadedDataFromGoogle();
        }

        // PORTED_RVA: 0x8c7fe34
        public void ApplyDownloadedDataFromGoogle()
        {
            if (string.IsNullOrEmpty(mDelayedGoogleData))
            {
                return;
            }
            if (string.IsNullOrEmpty(Import_Google_Result(mDelayedGoogleData, eSpreadsheetUpdateMode.Replace, true)))
            {
                if (Event_OnSourceUpdateFromGoogle != null)
                {
                    Event_OnSourceUpdateFromGoogle(this, true, "");
                }
                LocalizationManager.LocalizeAll(true);
                Debug.Log("Done Google Sync");
            }
            else
            {
                if (Event_OnSourceUpdateFromGoogle != null)
                {
                    Event_OnSourceUpdateFromGoogle(this, false, "");
                }
                Debug.Log("Done Google Sync: source was up-to-date");
            }
        }

        // PORTED_RVA: 0x8c7ff98
        public UnityWebRequest Import_Google_CreateWWWcall(bool ForceUpdate, bool justCheck)
        {
            if (!HasGoogleSpreadsheet())
            {
                return null;
            }
            string savedVer = PersistentStorage.GetSetting_String("I2SourceVersion_" + GetSourcePlayerPrefName(), Google_LastUpdatedVersion);
            if (savedVer.Length > 19)
            {
                savedVer = string.Empty;
            }
            if (IsNewerVersion(savedVer, Google_LastUpdatedVersion))
            {
                Google_LastUpdatedVersion = savedVer;
            }
            string url = string.Format("{0}?key={1}&action=GetLanguageSource&version={2}", LocalizationManager.GetWebServiceURL(this), Google_SpreadsheetKey, ForceUpdate ? "0" : Google_LastUpdatedVersion);
            UnityWebRequest req = UnityWebRequest.Get(url);
            I2Utils.SendWebRequest(req);
            return req;
        }

        // PORTED_RVA: 0x8c80100
        public bool HasGoogleSpreadsheet()
        {
            if (!string.IsNullOrEmpty(Google_WebServiceURL) && !string.IsNullOrEmpty(Google_SpreadsheetKey))
            {
                return !string.IsNullOrEmpty(LocalizationManager.GetWebServiceURL(this));
            }
            return false;
        }

        // PORTED_RVA: 0x8c7f3e8
        public string Import_Google_Result(string JsonString, eSpreadsheetUpdateMode UpdateMode, bool saveInPlayerPrefs = false)
        {
            try
            {
                string err = string.Empty;
                if (string.IsNullOrEmpty(JsonString) || JsonString == "\"\"")
                {
                    return err;
                }
                int verPos = JsonString.IndexOf("version=", StringComparison.Ordinal);
                int scriptVerPos = JsonString.IndexOf("script_version=", StringComparison.Ordinal);
                if (verPos < 0 || scriptVerPos < 0)
                {
                    return "Invalid Response from Google, Most likely the WebService needs to be updated";
                }
                JsonString = LocalizationExtension.LanguageSourceDataImportGoogle(JsonString);
                verPos += "version=".Length;
                scriptVerPos += "script_version=".Length;
                string verStr = JsonString.Substring(verPos, JsonString.IndexOf(",", verPos, StringComparison.Ordinal) - verPos);
                int scriptVer = int.Parse(JsonString.Substring(scriptVerPos, JsonString.IndexOf(",", scriptVerPos, StringComparison.Ordinal) - scriptVerPos));
                if (verStr.Length > 19)
                {
                    verStr = string.Empty;
                }
                if (scriptVer != LocalizationManager.GetRequiredWebServiceVersion())
                {
                    return "The current Google WebService is not supported.\nPlease, delete the WebService from the Google Drive and Install the latest version.";
                }
                if (saveInPlayerPrefs && !IsNewerVersion(Google_LastUpdatedVersion, verStr))
                {
                    return "LanguageSource is up-to-date";
                }
                if (saveInPlayerPrefs)
                {
                    string prefKey = GetSourcePlayerPrefName();
                    PersistentStorage.SaveFile(PersistentStorage.eFileType.Persistent, "I2Source_" + prefKey + ".loc", "[i2e]" + StringObfucator.Encode(JsonString), true);
                    PersistentStorage.SetSetting_String("I2SourceVersion_" + prefKey, verStr);
                    PersistentStorage.ForceSaveSettings();
                }
                Google_LastUpdatedVersion = verStr;
                if (UpdateMode == eSpreadsheetUpdateMode.Replace)
                {
                    ClearAllData();
                }
                int catPos = JsonString.IndexOf("[i2category]", StringComparison.Ordinal);
                while (catPos > 0)
                {
                    catPos += "[i2category]".Length;
                    int catEnd = JsonString.IndexOf("[/i2category]", catPos, StringComparison.Ordinal);
                    string catName = JsonString.Substring(catPos, catEnd - catPos);
                    catEnd += "[/i2category]".Length;
                    int csvEnd = JsonString.IndexOf("[/i2csv]", catEnd, StringComparison.Ordinal);
                    string csvPayload = JsonString.Substring(catEnd, csvEnd - catEnd);
                    catPos = JsonString.IndexOf("[i2category]", csvEnd, StringComparison.Ordinal);
                    Import_I2CSV(catName, csvPayload, UpdateMode);
                    if (UpdateMode == eSpreadsheetUpdateMode.Replace)
                    {
                        UpdateMode = eSpreadsheetUpdateMode.Merge;
                    }
                }
                GoogleLiveSyncIsUptoDate = true;
                if (I2Utils.IsPlaying())
                {
                    SaveLanguages(true, PersistentStorage.eFileType.Temporal);
                }
                if (!string.IsNullOrEmpty(err))
                {
                    Editor_SetDirty();
                }
                return err;
            }
            catch (Exception ex)
            {
                Debug.LogWarning(ex);
                return ex.ToString();
            }
        }

        // PORTED_RVA: 0x8c67c58
        public int GetLanguageIndex(string language, bool AllowDiscartingRegion = true, bool SkipDisabled = true)
        {
            int i = 0;
            for (int count = mLanguages.Count; i < count; i++)
            {
                if ((!SkipDisabled || mLanguages[i].IsEnabled()) && string.Compare(mLanguages[i].Name, language, StringComparison.OrdinalIgnoreCase) == 0)
                {
                    return i;
                }
            }
            if (AllowDiscartingRegion)
            {
                int bestIdx = -1;
                int bestScore = 0;
                int j = 0;
                for (int count = mLanguages.Count; j < count; j++)
                {
                    if (!SkipDisabled || mLanguages[j].IsEnabled())
                    {
                        int score = GetCommonWordInLanguageNames(mLanguages[j].Name, language);
                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestIdx = j;
                        }
                    }
                }
                if (bestIdx >= 0)
                {
                    return bestIdx;
                }
            }
            return -1;
        }

        // PORTED_RVA: 0x8c682d8
        public LanguageData GetLanguageData(string language, bool AllowDiscartingRegion = true)
        {
            int idx = GetLanguageIndex(language, AllowDiscartingRegion, false);
            if (idx >= 0)
            {
                return mLanguages[idx];
            }
            return null;
        }

        // PORTED_RVA: 0x8c80360
        public bool IsCurrentLanguage(int languageIndex)
        {
            return LocalizationManager.CurrentLanguage == mLanguages[languageIndex].Name;
        }

        // PORTED_RVA: 0x8c7e540
        public int GetLanguageIndexFromCode(string Code, bool exactMatch = true, bool ignoreDisabled = false)
        {
            int i = 0;
            for (int count = mLanguages.Count; i < count; i++)
            {
                if ((!ignoreDisabled || mLanguages[i].IsEnabled()) && string.Compare(mLanguages[i].Code, Code, StringComparison.OrdinalIgnoreCase) == 0)
                {
                    return i;
                }
            }
            if (!exactMatch)
            {
                int j = 0;
                for (int count = mLanguages.Count; j < count; j++)
                {
                    if ((!ignoreDisabled || mLanguages[j].IsEnabled()) && string.Compare(mLanguages[j].Code, 0, Code, 0, 2, StringComparison.OrdinalIgnoreCase) == 0)
                    {
                        return j;
                    }
                }
            }
            return -1;
        }

        // PORTED_RVA: 0x8c80194
        public static int GetCommonWordInLanguageNames(string Language1, string Language2)
        {
            if (string.IsNullOrEmpty(Language1) || string.IsNullOrEmpty(Language2))
            {
                return 0;
            }
            char[] sep = "( )-/\\".ToCharArray();
            string[] words1 = Language1.ToLower().Split(sep);
            string[] words2 = Language2.ToLower().Split(sep);
            int matches = 0;
            foreach (string w in words1)
            {
                if (!string.IsNullOrEmpty(w) && words2.Contains(w))
                {
                    matches++;
                }
            }
            foreach (string w in words2)
            {
                if (!string.IsNullOrEmpty(w) && words1.Contains(w))
                {
                    matches++;
                }
            }
            return matches;
        }

        // PORTED_RVA: 0x8c80408
        public static bool AreTheSameLanguage(string Language1, string Language2)
        {
            Language1 = GetLanguageWithoutRegion(Language1);
            Language2 = GetLanguageWithoutRegion(Language2);
            return string.Compare(Language1, Language2, StringComparison.OrdinalIgnoreCase) == 0;
        }

        // PORTED_RVA: 0x8c80494
        public static string GetLanguageWithoutRegion(string Language)
        {
            int idx = Language.IndexOfAny("(/\\[,{".ToCharArray());
            if (idx < 0)
            {
                return Language;
            }
            return Language.Substring(0, idx).Trim();
        }

        // PORTED_RVA: 0x8c8052c
        public void AddLanguage(string LanguageName)
        {
            AddLanguage(LanguageName, GoogleLanguages.GetLanguageCode(LanguageName, false));
        }

        // PORTED_RVA: 0x8c805a0
        public void AddLanguage(string LanguageName, string LanguageCode)
        {
            if (GetLanguageIndex(LanguageName, false, true) < 0)
            {
                LanguageData entry = new LanguageData();
                entry.Name = LanguageName;
                entry.Code = LanguageCode;
                mLanguages.Add(entry);
                int total = mLanguages.Count;
                int i = 0;
                for (int count = mTerms.Count; i < count; i++)
                {
                    Array.Resize(ref mTerms[i].Languages, total);
                    Array.Resize(ref mTerms[i].Flags, total);
                }
            }
        }

        // PORTED_RVA: 0x8c80798
        public void RemoveLanguage(string LanguageName)
        {
            int idx = GetLanguageIndex(LanguageName, false, false);
            if (idx < 0)
            {
                return;
            }
            int total = mLanguages.Count;
            int i = 0;
            for (int count = mTerms.Count; i < count; i++)
            {
                for (int j = idx + 1; j < total; j++)
                {
                    mTerms[i].Languages[j - 1] = mTerms[i].Languages[j];
                    mTerms[i].Flags[j - 1] = mTerms[i].Flags[j];
                }
                Array.Resize(ref mTerms[i].Languages, total - 1);
                Array.Resize(ref mTerms[i].Flags, total - 1);
            }
            mLanguages.RemoveAt(idx);
        }

        // PORTED_RVA: 0x8c80a4c
        public List<string> GetLanguages(bool skipDisabled = true)
        {
            List<string> result = new List<string>();
            int i = 0;
            for (int count = mLanguages.Count; i < count; i++)
            {
                if (!skipDisabled || mLanguages[i].IsEnabled())
                {
                    result.Add(mLanguages[i].Name);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x8c80bc0
        public List<string> GetLanguagesCode(bool allowRegions = true, bool skipDisabled = true)
        {
            List<string> result = new List<string>();
            int i = 0;
            for (int count = mLanguages.Count; i < count; i++)
            {
                if (!skipDisabled || mLanguages[i].IsEnabled())
                {
                    string code = mLanguages[i].Code;
                    if (!allowRegions && code != null && code.Length > 2)
                    {
                        code = code.Substring(0, 2);
                    }
                    if (!string.IsNullOrEmpty(code) && !result.Contains(code))
                    {
                        result.Add(code);
                    }
                }
            }
            return result;
        }

        // PORTED_RVA: 0x8c80db4
        public bool IsLanguageEnabled(string Language)
        {
            int idx = GetLanguageIndex(Language, false, true);
            if (idx >= 0)
            {
                return mLanguages[idx].IsEnabled();
            }
            return false;
        }

        // PORTED_RVA: 0x8c80e40
        public void EnableLanguage(string Language, bool bEnabled)
        {
            int idx = GetLanguageIndex(Language, false, false);
            if (idx >= 0)
            {
                mLanguages[idx].SetEnabled(bEnabled);
            }
        }

        // PORTED_RVA: 0x8c80ed4
        public bool AllowUnloadingLanguages()
        {
            return _AllowUnloadingLanguages != eAllowUnloadLanguages.Never;
        }

        // PORTED_RVA: 0x8c80ee4
        private string GetSavedLanguageFileName(int languageIndex)
        {
            if (languageIndex < 0)
            {
                return null;
            }
            return "LangSource_" + GetSourcePlayerPrefName() + "_" + mLanguages[languageIndex].Name + ".loc";
        }

        // PORTED_RVA: 0x8c68378
        public void LoadLanguage(int languageIndex, bool UnloadOtherLanguages, bool useFallback, bool onlyCurrentSpecialization, bool forceLoad)
        {
            if (!AllowUnloadingLanguages() || !PersistentStorage.CanAccessFiles())
            {
                return;
            }
            if (languageIndex >= 0 && (forceLoad || !mLanguages[languageIndex].IsLoaded()))
            {
                string fileName = GetSavedLanguageFileName(languageIndex);
                string cached = PersistentStorage.LoadFile(PersistentStorage.eFileType.Temporal, fileName, false);
                if (!string.IsNullOrEmpty(cached))
                {
                    Import_Language_from_Cache(languageIndex, cached, useFallback, onlyCurrentSpecialization);
                    mLanguages[languageIndex].SetLoaded(true);
                }
            }
            if (UnloadOtherLanguages && I2Utils.IsPlaying())
            {
                for (int i = 0; i < mLanguages.Count; i++)
                {
                    if (i != languageIndex)
                    {
                        UnloadLanguage(i);
                    }
                }
            }
        }

        // PORTED_RVA: 0x8c81280
        public void LoadAllLanguages(bool forceLoad = false)
        {
            for (int i = 0; i < mLanguages.Count; i++)
            {
                LoadLanguage(i, false, false, false, forceLoad);
            }
        }

        // PORTED_RVA: 0x8c81070
        public void UnloadLanguage(int languageIndex)
        {
            if (!AllowUnloadingLanguages() || !PersistentStorage.CanAccessFiles() || !I2Utils.IsPlaying() || !mLanguages[languageIndex].IsLoaded() || !mLanguages[languageIndex].CanBeUnloaded() || IsCurrentLanguage(languageIndex) || !PersistentStorage.HasFile(PersistentStorage.eFileType.Temporal, GetSavedLanguageFileName(languageIndex), true))
            {
                return;
            }
            foreach (TermData td in mTerms)
            {
                td.Languages[languageIndex] = null;
            }
            mLanguages[languageIndex].SetLoaded(false);
        }

        // PORTED_RVA: 0x8c7ea24
        public void SaveLanguages(bool unloadAll, PersistentStorage.eFileType fileLocation = PersistentStorage.eFileType.Temporal)
        {
            if (!AllowUnloadingLanguages() || !PersistentStorage.CanAccessFiles())
            {
                return;
            }
            for (int i = 0; i < mLanguages.Count; i++)
            {
                if (string.IsNullOrEmpty(mLanguages[i].Name))
                {
                    Debug.LogError(string.Format("Language {0} has no name, please assign a name to the language or it may not show on a build", i));
                    continue;
                }
                string payload = Export_Language_to_Cache(i, IsCurrentLanguage(i));
                if (!string.IsNullOrEmpty(payload))
                {
                    PersistentStorage.SaveFile(PersistentStorage.eFileType.Temporal, GetSavedLanguageFileName(i), payload, true);
                }
            }
            if (unloadAll)
            {
                for (int j = 0; j < mLanguages.Count; j++)
                {
                    if (!IsCurrentLanguage(j))
                    {
                        UnloadLanguage(j);
                    }
                }
            }
        }

        // PORTED_RVA: 0x8c7e988
        public bool HasUnloadedLanguages()
        {
            for (int i = 0; i < mLanguages.Count; i++)
            {
                if (!mLanguages[i].IsLoaded())
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x8c7d588
        public List<string> GetCategories(bool OnlyMainCategory = false, List<string> Categories = null)
        {
            if (Categories == null)
            {
                Categories = new List<string>();
            }
            foreach (TermData td in mTerms)
            {
                string cat = GetCategoryFromFullTerm(td.Term, OnlyMainCategory);
                if (!Categories.Contains(cat))
                {
                    Categories.Add(cat);
                }
            }
            Categories.Sort();
            return Categories;
        }

        // PORTED_RVA: 0x8c813e8
        public static string GetKeyFromFullTerm(string FullTerm, bool OnlyMainCategory = false)
        {
            int idx = OnlyMainCategory ? FullTerm.IndexOfAny(CategorySeparators) : FullTerm.LastIndexOfAny(CategorySeparators);
            if (idx >= 0)
            {
                return FullTerm.Substring(idx + 1);
            }
            return FullTerm;
        }

        // PORTED_RVA: 0x8c81300
        public static string GetCategoryFromFullTerm(string FullTerm, bool OnlyMainCategory = false)
        {
            int idx = OnlyMainCategory ? FullTerm.IndexOfAny(CategorySeparators) : FullTerm.LastIndexOfAny(CategorySeparators);
            if (idx >= 0)
            {
                return FullTerm.Substring(0, idx);
            }
            return EmptyCategory;
        }

        // PORTED_RVA: 0x8c814b4
        public static void DeserializeFullTerm(string FullTerm, out string Key, out string Category, bool OnlyMainCategory = false)
        {
            int idx = OnlyMainCategory ? FullTerm.IndexOfAny(CategorySeparators) : FullTerm.LastIndexOfAny(CategorySeparators);
            if (idx < 0)
            {
                Category = EmptyCategory;
                Key = FullTerm;
            }
            else
            {
                Category = FullTerm.Substring(0, idx);
                Key = FullTerm.Substring(idx + 1);
            }
        }

        // PORTED_RVA: 0x8c7a684
        public void UpdateDictionary(bool force = false)
        {
            if (!force && mDictionary != null && mDictionary.Count == mTerms.Count)
            {
                return;
            }
            StringComparer cmp = CaseInsensitiveTerms ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
            if (mDictionary.Comparer != cmp)
            {
                mDictionary = new Dictionary<string, TermData>(cmp);
            }
            else
            {
                mDictionary.Clear();
            }
            int i = 0;
            for (int count = mTerms.Count; i < count; i++)
            {
                TermData td = mTerms[i];
                ValidateFullTerm(ref td.Term);
                mDictionary[td.Term] = mTerms[i];
                mTerms[i].Validate();
            }
            if (I2Utils.IsPlaying())
            {
                SaveLanguages(true, PersistentStorage.eFileType.Temporal);
            }
        }

        // PORTED_RVA: 0x8c815ec
        public string GetTranslation(string term, string overrideLanguage = null, string overrideSpecialization = null, bool skipDisabled = false, bool allowCategoryMistmatch = false)
        {
            return LocalizationExtension.GetTranslation(this, term, overrideLanguage, overrideSpecialization, skipDisabled, allowCategoryMistmatch);
        }

        // PORTED_RVA: 0x8c6777c
        public bool TryGetTranslation(string term, out string Translation, string overrideLanguage = null, string overrideSpecialization = null, bool skipDisabled = false, bool allowCategoryMistmatch = false)
        {
            int langIdx = GetLanguageIndex((overrideLanguage == null) ? LocalizationManager.CurrentLanguage : overrideLanguage, true, false);
            if (langIdx >= 0 && (!skipDisabled || mLanguages[langIdx].IsEnabled()))
            {
                TermData td = GetTermData(term, allowCategoryMistmatch);
                if (td != null)
                {
                    Translation = td.GetTranslation(langIdx, overrideSpecialization, true);
                    if (Translation == "---")
                    {
                        Translation = string.Empty;
                        return true;
                    }
                    if (!string.IsNullOrEmpty(Translation))
                    {
                        return true;
                    }
                    Translation = null;
                }
                if (OnMissingTranslation == MissingTranslationAction.ShowWarning)
                {
                    Translation = "<!-Missing Translation [" + term + "]-!>";
                    Debug.LogWarning("Missing Translation for '" + term + "'", Localize.CurrentLocalizeComponent);
                    return false;
                }
                if (OnMissingTranslation == MissingTranslationAction.Fallback && td != null)
                {
                    return TryGetFallbackTranslation(td, out Translation, langIdx, overrideSpecialization, skipDisabled);
                }
                if (OnMissingTranslation == MissingTranslationAction.Empty)
                {
                    Translation = string.Empty;
                    return false;
                }
                if (OnMissingTranslation == MissingTranslationAction.ShowTerm)
                {
                    Translation = term;
                    return false;
                }
            }
            Translation = null;
            return false;
        }

        // PORTED_RVA: 0x8c7b7cc
        private bool TryGetFallbackTranslation(TermData termData, out string Translation, int langIndex, string overrideSpecialization = null, bool skipDisabled = false)
        {
            string baseCode = mLanguages[langIndex].Code;
            if (!string.IsNullOrEmpty(baseCode))
            {
                if (baseCode.Contains("-"))
                {
                    baseCode = baseCode.Substring(0, baseCode.IndexOf('-'));
                }
                for (int i = 0; i < mLanguages.Count; i++)
                {
                    if (i != langIndex && mLanguages[i].Code.StartsWith(baseCode, StringComparison.Ordinal) && (!skipDisabled || mLanguages[i].IsEnabled()))
                    {
                        Translation = termData.GetTranslation(i, overrideSpecialization, true);
                        if (!string.IsNullOrEmpty(Translation))
                        {
                            return true;
                        }
                    }
                }
            }
            for (int j = 0; j < mLanguages.Count; j++)
            {
                if (j != langIndex && (!skipDisabled || mLanguages[j].IsEnabled()) && (baseCode == null || !mLanguages[j].Code.StartsWith(baseCode, StringComparison.Ordinal)))
                {
                    Translation = termData.GetTranslation(j, overrideSpecialization, true);
                    if (!string.IsNullOrEmpty(Translation))
                    {
                        return true;
                    }
                }
            }
            Translation = null;
            return false;
        }

        // PORTED_RVA: 0x8c815f0
        public TermData AddTerm(string term)
        {
            return AddTerm(term, eTermType.Text, true);
        }

        // PORTED_RVA: 0x8c7aee4
        public TermData GetTermData(string term, bool allowCategoryMistmatch = false)
        {
            if (string.IsNullOrEmpty(term))
            {
                return null;
            }
            if (mDictionary.Count == 0)
            {
                UpdateDictionary(false);
            }
            TermData found;
            if (mDictionary.TryGetValue(term, out found))
            {
                return found;
            }
            TermData matched = null;
            if (allowCategoryMistmatch)
            {
                string keyOnly = GetKeyFromFullTerm(term, false);
                foreach (KeyValuePair<string, TermData> entry in mDictionary)
                {
                    if (entry.Value.IsTerm(keyOnly, true))
                    {
                        if (matched != null)
                        {
                            return null;
                        }
                        matched = entry.Value;
                    }
                }
            }
            return matched;
        }

        // PORTED_RVA: 0x8c81848
        public bool ContainsTerm(string term)
        {
            return GetTermData(term, false) != null;
        }

        // PORTED_RVA: 0x8c81864
        public List<string> GetTermsList(string Category = null)
        {
            if (mDictionary.Count != mTerms.Count)
            {
                UpdateDictionary(false);
            }
            if (string.IsNullOrEmpty(Category))
            {
                return new List<string>(mDictionary.Keys);
            }
            List<string> result = new List<string>();
            for (int i = 0; i < mTerms.Count; i++)
            {
                TermData td = mTerms[i];
                if (GetCategoryFromFullTerm(td.Term, false) == Category)
                {
                    result.Add(td.Term);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x8c815fc
        public TermData AddTerm(string NewTerm, eTermType termType, bool SaveSource = true)
        {
            ValidateFullTerm(ref NewTerm);
            NewTerm = NewTerm.Trim();
            if (mLanguages.Count == 0)
            {
                AddLanguage("English", "en");
            }
            TermData td = GetTermData(NewTerm, false);
            if (td == null)
            {
                td = new TermData();
                td.Term = NewTerm;
                td.TermType = termType;
                td.Languages = new string[mLanguages.Count];
                td.Flags = new byte[mLanguages.Count];
                mTerms.Add(td);
                mDictionary.Add(NewTerm, td);
            }
            return td;
        }

        // PORTED_RVA: 0x8c81ab0
        public void RemoveTerm(string term)
        {
            int i = 0;
            for (int count = mTerms.Count; i < count; i++)
            {
                if (mTerms[i].Term == term)
                {
                    mTerms.RemoveAt(i);
                    mDictionary.Remove(term);
                    break;
                }
            }
        }

        // PORTED_RVA: 0x8c7e6b4
        public static void ValidateFullTerm(ref string Term)
        {
            Term = Term.Replace('\\', '/');
            Term = Term.Trim();
            if (Term.StartsWith(EmptyCategory, StringComparison.Ordinal) && Term.Length > EmptyCategory.Length && Term[EmptyCategory.Length] == '/')
            {
                Term = Term.Substring(EmptyCategory.Length + 1);
            }
            Term = I2Utils.GetValidTermName(Term, true);
        }
    }
}
