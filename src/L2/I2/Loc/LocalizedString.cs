// PORTED_CLASS: I2.Loc.LocalizedString
using System;

namespace I2.Loc
{
    [Serializable]
    public struct LocalizedString
    {
        public string mTerm;
        public bool mRTL_IgnoreArabicFix;
        public int mRTL_MaxLineLength;
        public bool mRTL_ConvertNumbers;
        public bool m_DontLocalizeParameters;

        // PORTED_RVA: 0x8c93078
        public static implicit operator string(LocalizedString s)
        {
            return s.ToString();
        }

        // PORTED_RVA: 0x8c9313c
        public static implicit operator LocalizedString(string term)
        {
            return new LocalizedString { mTerm = term };
        }

        // PORTED_RVA: 0x8c93178
        public LocalizedString(LocalizedString str)
        {
            mTerm = str.mTerm;
            mRTL_IgnoreArabicFix = str.mRTL_IgnoreArabicFix;
            mRTL_MaxLineLength = str.mRTL_MaxLineLength;
            mRTL_ConvertNumbers = str.mRTL_ConvertNumbers;
            m_DontLocalizeParameters = str.m_DontLocalizeParameters;
        }

        // PORTED_RVA: 0x8c9307c
        public override string ToString()
        {
            string translation = LocalizationManager.GetTranslation(mTerm, !mRTL_IgnoreArabicFix, mRTL_MaxLineLength, !mRTL_ConvertNumbers, true, null, null, true);
            LocalizationManager.ApplyLocalizationParams(ref translation, !m_DontLocalizeParameters);
            return translation;
        }
    }
}
