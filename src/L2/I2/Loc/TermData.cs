// PORTED_CLASS: I2.Loc.TermData
using System;
using System.Collections.Generic;
using UnityEngine;

namespace I2.Loc
{
    [Serializable]
    public class TermData
    {
        public string Term = string.Empty;
        public eTermType TermType;
        [NonSerialized]
        public string Description;
        public string[] Languages = Array.Empty<string>();
        public byte[] Flags = Array.Empty<byte>();
        [SerializeField]
        private string[] Languages_Touch;

        // PORTED_RVA: 0x8c899b4
        public string GetTranslation(int idx, string specialization = null, bool editMode = false)
        {
            string text = Languages[idx];
            if (text != null)
            {
                text = SpecializationManager.GetSpecializedText(text, specialization);
                if (!editMode)
                {
                    text = text.Replace("[i2nt]", "").Replace("[/i2nt]", "");
                }
            }
            return text;
        }

        // PORTED_RVA: 0x8c9118c
        public void SetTranslation(int idx, string translation, string specialization = null)
        {
            Languages[idx] = SpecializationManager.SetSpecializedText(Languages[idx], translation, specialization);
        }

        // PORTED_RVA: 0x8c91250
        public void RemoveSpecialization(string specialization)
        {
            for (int i = 0; i < Languages.Length; ++i)
            {
                RemoveSpecialization(i, specialization);
            }
        }

        // PORTED_RVA: 0x8c912a4
        public void RemoveSpecialization(int idx, string specialization)
        {
            string text = Languages[idx];
            if (specialization == "Any" || !text.Contains("[i2s_" + specialization + "]"))
            {
                return;
            }
            Dictionary<string, string> dict = SpecializationManager.GetSpecializations(text, null);
            dict.Remove(specialization);
            Languages[idx] = SpecializationManager.SetSpecializedText(dict);
        }

        // PORTED_RVA: 0x8c9141c
        public bool IsAutoTranslated(int idx, bool IsTouch)
        {
            return (Flags[idx] & (byte)TranslationFlag.AutoTranslated) > 0;
        }

        // PORTED_RVA: 0x8c91450
        public void Validate()
        {
            int nLanguages = Mathf.Max(Languages.Length, Flags.Length);
            if (Languages.Length != nLanguages)
            {
                Array.Resize(ref Languages, nLanguages);
            }
            if (Flags.Length != nLanguages)
            {
                Array.Resize(ref Flags, nLanguages);
            }
            if (Languages_Touch != null)
            {
                for (int i = 0; i < Mathf.Min(Languages_Touch.Length, nLanguages); ++i)
                {
                    if (string.IsNullOrEmpty(Languages[i]) && !string.IsNullOrEmpty(Languages_Touch[i]))
                    {
                        Languages[i] = Languages_Touch[i];
                        Languages_Touch[i] = null;
                    }
                }
                Languages_Touch = null;
            }
        }

        // PORTED_RVA: 0x8c9160c
        public bool IsTerm(string name, bool allowCategoryMistmatch)
        {
            if (!allowCategoryMistmatch)
            {
                return name == Term;
            }
            return name == LanguageSourceData.GetKeyFromFullTerm(Term, false);
        }

        // PORTED_RVA: 0x8c91694
        public bool HasSpecializations()
        {
            for (int i = 0; i < Languages.Length; ++i)
            {
                if (!string.IsNullOrEmpty(Languages[i]) && Languages[i].Contains("[i2s_"))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x8c9175c
        public List<string> GetAllSpecializations()
        {
            List<string> list = new List<string>();
            for (int i = 0; i < Languages.Length; ++i)
            {
                SpecializationManager.AppendSpecializations(Languages[i], list);
            }
            return list;
        }

        // PORTED_RVA: 0x8c91840
        public TermData()
        {
        }
    }
}
