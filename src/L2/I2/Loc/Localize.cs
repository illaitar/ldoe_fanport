// PORTED_CLASS: I2.Loc.Localize
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using Object = UnityEngine.Object;

namespace I2.Loc
{
    [AddComponentMenu("I2/Localization/I2 Localize")]
    public class Localize : MonoBehaviour
    {
        public enum TermModification
        {
            DontModify = 0,
            ToUpper = 1,
            ToLower = 2,
            ToUpperFirst = 3,
            ToTitle = 4,
        }

        public string mTerm = string.Empty;
        public string mTermSecondary = string.Empty;
        [NonSerialized]
        public string FinalTerm;
        [NonSerialized]
        public string FinalSecondaryTerm;
        public TermModification PrimaryTermModifier;
        public TermModification SecondaryTermModifier;
        public string TermPrefix;
        public string TermSuffix;
        public bool LocalizeOnAwake = true;
        private string LastLocalizedLanguage;
        public bool IgnoreRTL;
        public int MaxCharactersInRTL;
        public bool IgnoreNumbersInRTL = true;
        public bool CorrectAlignmentForRTL = true;
        public bool AddSpacesToJoinedLanguages;
        public bool AllowLocalizedParameters = true;
        public bool AllowParameters = true;
        public List<Object> TranslatedObjects = new List<Object>();
        [NonSerialized]
        public Dictionary<string, Object> mAssetDictionary = new Dictionary<string, Object>(StringComparer.Ordinal);
        public UnityEvent LocalizeEvent = new UnityEvent();
        public static string MainTranslation;
        public static string SecondaryTranslation;
        public static string CallBackTerm;
        public static string CallBackSecondaryTerm;
        public static Localize CurrentLocalizeComponent;
        public bool AlwaysForceLocalize;
        [SerializeField]
        public EventCallback LocalizeCallBack = new EventCallback();
        public bool mGUI_ShowReferences;
        public bool mGUI_ShowTems = true;
        public bool mGUI_ShowCallback;
        public ILocalizeTarget mLocalizeTarget;
        public string mLocalizeTargetName;

        public string Term
        {
            // PORTED_RVA: 0x8c83234
            get
            {
                return mTerm;
            }
            // PORTED_RVA: 0x8c8323c
            set
            {
                SetTerm(value);
            }
        }

        public string SecondaryTerm
        {
            // PORTED_RVA: 0x8c83294
            get
            {
                return mTermSecondary;
            }
            // PORTED_RVA: 0x8c8329c
            set
            {
                SetTerm(null, value);
            }
        }

        // PORTED_RVA: 0x8c83320
        private void Awake()
        {
            UpdateAssetDictionary();
            FindTarget();
            if (LocalizeOnAwake && LocalizationExtension.CheckLocalizeOnAwakeCorrectness(this, mLocalizeTarget, mTerm))
            {
                OnLocalize(false);
            }
        }

        // PORTED_RVA: 0x8c84448
        private void OnEnable()
        {
            OnLocalize(false);
        }

        // PORTED_RVA: 0x8c84450
        public bool HasCallback()
        {
            if (LocalizeCallBack.HasCallback())
            {
                return true;
            }
            return LocalizeEvent.GetPersistentEventCount() > 0;
        }

        // PORTED_RVA: 0x8c83b78
        public void OnLocalize(bool Force = false)
        {
            if (!Force && (!enabled || gameObject == null || !gameObject.activeInHierarchy))
            {
                return;
            }
            if (string.IsNullOrEmpty(LocalizationManager.CurrentLanguage))
            {
                return;
            }
            if (!AlwaysForceLocalize && !Force && !HasCallback() && LastLocalizedLanguage == LocalizationManager.CurrentLanguage)
            {
                return;
            }
            LastLocalizedLanguage = LocalizationManager.CurrentLanguage;
            if (string.IsNullOrEmpty(FinalTerm) || string.IsNullOrEmpty(FinalSecondaryTerm))
            {
                GetFinalTerms(out FinalTerm, out FinalSecondaryTerm);
            }
            bool bNoCallback = !I2Utils.IsPlaying() || !HasCallback();
            if (bNoCallback && string.IsNullOrEmpty(FinalTerm) && string.IsNullOrEmpty(FinalSecondaryTerm))
            {
                return;
            }
            CurrentLocalizeComponent = this;
            CallBackTerm = FinalTerm;
            CallBackSecondaryTerm = FinalSecondaryTerm;
            MainTranslation = (string.IsNullOrEmpty(FinalTerm) || FinalTerm == "-") ? null : LocalizationManager.GetTranslation(FinalTerm, false, 0, true, false, null, null, true);
            SecondaryTranslation = LocalizationExtension.Localize_InitSecondaryTranslation();
            if (bNoCallback && string.IsNullOrEmpty(FinalTerm) && string.IsNullOrEmpty(SecondaryTranslation))
            {
                return;
            }
            LocalizeCallBack.Execute(this);
            LocalizeEvent.Invoke();
            if (AllowParameters)
            {
                LocalizationManager.ApplyLocalizationParams(ref MainTranslation, gameObject, AllowLocalizedParameters);
            }
            if (!FindTarget())
            {
                return;
            }
            bool bApplyRTL = LocalizationManager.IsRight2Left && !IgnoreRTL;
            if (MainTranslation != null)
            {
                switch (PrimaryTermModifier)
                {
                    case TermModification.ToUpper:
                        MainTranslation = MainTranslation.ToUpper();
                        break;
                    case TermModification.ToLower:
                        MainTranslation = MainTranslation.ToLower();
                        break;
                    case TermModification.ToUpperFirst:
                        MainTranslation = GoogleTranslation.UppercaseFirst(MainTranslation);
                        break;
                    case TermModification.ToTitle:
                        MainTranslation = GoogleTranslation.TitleCase(MainTranslation);
                        break;
                }
                if (!string.IsNullOrEmpty(TermPrefix))
                {
                    MainTranslation = bApplyRTL ? (MainTranslation + TermPrefix) : (TermPrefix + MainTranslation);
                }
                if (!string.IsNullOrEmpty(TermSuffix))
                {
                    MainTranslation = bApplyRTL ? (TermSuffix + MainTranslation) : (MainTranslation + TermSuffix);
                }
                if (AddSpacesToJoinedLanguages && LocalizationManager.HasJoinedWords && !string.IsNullOrEmpty(MainTranslation))
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append(MainTranslation[0]);
                    for (int i = 1, imax = MainTranslation.Length; i < imax; ++i)
                    {
                        sb.Append(' ');
                        sb.Append(MainTranslation[i]);
                    }
                    MainTranslation = sb.ToString();
                }
                if (bApplyRTL && mLocalizeTarget.AllowMainTermToBeRTL() && !string.IsNullOrEmpty(MainTranslation))
                {
                    MainTranslation = LocalizationManager.ApplyRTLfix(MainTranslation, MaxCharactersInRTL, IgnoreNumbersInRTL);
                }
            }
            if (SecondaryTranslation != null)
            {
                switch (SecondaryTermModifier)
                {
                    case TermModification.ToUpper:
                        SecondaryTranslation = SecondaryTranslation.ToUpper();
                        break;
                    case TermModification.ToLower:
                        SecondaryTranslation = SecondaryTranslation.ToLower();
                        break;
                    case TermModification.ToUpperFirst:
                        SecondaryTranslation = GoogleTranslation.UppercaseFirst(SecondaryTranslation);
                        break;
                    case TermModification.ToTitle:
                        SecondaryTranslation = GoogleTranslation.TitleCase(SecondaryTranslation);
                        break;
                }
                if (bApplyRTL && mLocalizeTarget.AllowSecondTermToBeRTL() && !string.IsNullOrEmpty(SecondaryTranslation))
                {
                    SecondaryTranslation = LocalizationManager.ApplyRTLfix(SecondaryTranslation);
                }
            }
            if (LocalizationManager.HighlightLocalizedTargets)
            {
                MainTranslation = "LOC:" + FinalTerm;
            }
            mLocalizeTarget.DoLocalize(this, MainTranslation, SecondaryTranslation);
            CurrentLocalizeComponent = null;
        }

        // PORTED_RVA: 0x8c836c4
        public bool FindTarget()
        {
            if (mLocalizeTarget != null && mLocalizeTarget.IsValid(this))
            {
                return true;
            }
            if (mLocalizeTarget != null)
            {
                Object.DestroyImmediate(mLocalizeTarget);
                mLocalizeTarget = null;
                mLocalizeTargetName = null;
            }
            if (!string.IsNullOrEmpty(mLocalizeTargetName))
            {
                foreach (ILocalizeTargetDescriptor desc in LocalizationManager.mLocalizeTargets)
                {
                    if (mLocalizeTargetName == desc.GetTargetType().ToString())
                    {
                        if (desc.CanLocalize(this))
                        {
                            mLocalizeTarget = desc.CreateTarget(this);
                        }
                        if (mLocalizeTarget != null)
                        {
                            return true;
                        }
                    }
                }
            }
            foreach (ILocalizeTargetDescriptor desc in LocalizationManager.mLocalizeTargets)
            {
                if (desc.CanLocalize(this))
                {
                    mLocalizeTarget = desc.CreateTarget(this);
                    mLocalizeTargetName = desc.GetTargetType().ToString();
                    if (mLocalizeTarget != null)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x8c844f4
        public void GetFinalTerms(out string primaryTerm, out string secondaryTerm)
        {
            primaryTerm = string.Empty;
            secondaryTerm = string.Empty;
            if (!FindTarget())
            {
                return;
            }
            if (mLocalizeTarget != null)
            {
                mLocalizeTarget.GetFinalTerms(this, mTerm, mTermSecondary, out primaryTerm, out secondaryTerm);
                primaryTerm = I2Utils.GetValidTermName(primaryTerm, false);
            }
            if (!string.IsNullOrEmpty(mTerm))
            {
                primaryTerm = mTerm;
            }
            if (!string.IsNullOrEmpty(mTermSecondary))
            {
                secondaryTerm = mTermSecondary;
            }
            if (primaryTerm != null)
            {
                primaryTerm = primaryTerm.Trim();
            }
            if (secondaryTerm != null)
            {
                secondaryTerm = secondaryTerm.Trim();
            }
        }

        // PORTED_RVA: 0x8c84e70
        public string GetMainTargetsText()
        {
            string primary = null;
            string secondary = null;
            if (mLocalizeTarget != null)
            {
                mLocalizeTarget.GetFinalTerms(this, null, null, out primary, out secondary);
            }
            return !string.IsNullOrEmpty(primary) ? primary : mTerm;
        }

        // PORTED_RVA: 0x8c84f38
        public void SetFinalTerms(string Main, string Secondary, out string primaryTerm, out string secondaryTerm, bool RemoveNonASCII)
        {
            primaryTerm = RemoveNonASCII ? I2Utils.GetValidTermName(Main, false) : Main;
            secondaryTerm = Secondary;
        }

        // PORTED_RVA: 0x8c83240
        public void SetTerm(string primary)
        {
            if (!string.IsNullOrEmpty(primary))
            {
                FinalTerm = (mTerm = primary);
            }
            OnLocalize(true);
        }

        // PORTED_RVA: 0x8c832a8
        public void SetTerm(string primary, string secondary)
        {
            if (!string.IsNullOrEmpty(primary))
            {
                FinalTerm = (mTerm = primary);
            }
            FinalSecondaryTerm = (mTermSecondary = secondary);
            OnLocalize(true);
        }

        // PORTED_RVA: 0x672d6d0
        public T GetSecondaryTranslatedObj<T>(ref string mainTranslation, ref string secondaryTranslation) where T : Object
        {
            DeserializeTranslation(mainTranslation, out string value, out string secondary);
            T obj = null;
            if (!string.IsNullOrEmpty(secondary))
            {
                obj = GetObject<T>(secondary);
                if (obj != null)
                {
                    mainTranslation = value;
                    secondaryTranslation = secondary;
                }
            }
            if (obj == null)
            {
                obj = GetObject<T>(secondaryTranslation);
            }
            return obj;
        }

        // PORTED_RVA: 0x8c8336c
        public void UpdateAssetDictionary()
        {
            TranslatedObjects.RemoveAll(x => x == null);
            mAssetDictionary = TranslatedObjects.Distinct().GroupBy(o => o.name).ToDictionary(g => g.Key, g => g.First());
        }

        // PORTED_RVA: 0x672d670
        internal T GetObject<T>(string Translation) where T : Object
        {
            if (string.IsNullOrEmpty(Translation))
            {
                return null;
            }
            return GetTranslatedObject<T>(Translation);
        }

        // PORTED_RVA: 0x672d80c
        private T GetTranslatedObject<T>(string Translation) where T : Object
        {
            return FindTranslatedObject<T>(Translation);
        }

        // PORTED_RVA: 0x8c84f84
        private void DeserializeTranslation(string translation, out string value, out string secondary)
        {
            if (!string.IsNullOrEmpty(translation) && translation.Length > 1 && translation[0] == '[')
            {
                int idx = translation.IndexOf(']');
                if (idx > 0)
                {
                    secondary = translation.Substring(1, idx - 1);
                    value = translation.Substring(idx + 1);
                    return;
                }
            }
            value = translation;
            secondary = string.Empty;
        }

        // PORTED_RVA: 0x672d318
        public T FindTranslatedObject<T>(string value) where T : Object
        {
            if (string.IsNullOrEmpty(value))
            {
                return null;
            }
            if (mAssetDictionary == null || mAssetDictionary.Count != TranslatedObjects.Count)
            {
                UpdateAssetDictionary();
            }
            foreach (KeyValuePair<string, Object> kvp in mAssetDictionary)
            {
                if (kvp.Value is T && value.EndsWith(kvp.Key, StringComparison.OrdinalIgnoreCase) && string.Compare(value, kvp.Key, StringComparison.OrdinalIgnoreCase) == 0)
                {
                    return (T)kvp.Value;
                }
            }
            T obj = LocalizationManager.FindAsset(value) as T;
            if ((bool)obj)
            {
                return obj;
            }
            return ResourceManager.pInstance.GetAsset<T>(value);
        }

        // PORTED_RVA: 0x8c85074
        public bool HasTranslatedObject(Object Obj)
        {
            if (TranslatedObjects.Contains(Obj))
            {
                return true;
            }
            return ResourceManager.pInstance.HasAsset(Obj);
        }

        // PORTED_RVA: 0x8c85540
        public void AddTranslatedObject(Object Obj)
        {
            if (!TranslatedObjects.Contains(Obj))
            {
                TranslatedObjects.Add(Obj);
                UpdateAssetDictionary();
            }
        }

        // PORTED_RVA: 0x8c85628
        public void SetGlobalLanguage(string Language)
        {
            LocalizationManager.CurrentLanguage = Language;
        }

        // PORTED_RVA: 0x8c8574c
        public Localize()
        {
        }
    }
}
