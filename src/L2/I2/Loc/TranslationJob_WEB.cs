// PORTED_CLASS: I2.Loc.TranslationJob_WEB

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;

namespace I2.Loc
{
    public class TranslationJob_WEB : TranslationJob_WWW
    {
        private Dictionary<string, TranslationQuery> _requests;
        private GoogleTranslation.fnOnTranslationReady _OnTranslationReady;
        public string mErrorMessage;
        private string mCurrentBatch_ToLanguageCode;
        private string mCurrentBatch_FromLanguageCode;
        private List<string> mCurrentBatch_Text;
        private List<KeyValuePair<string, string>> mQueries;

        // PORTED_RVA: 0x8c78654
        public TranslationJob_WEB(Dictionary<string, TranslationQuery> requests, GoogleTranslation.fnOnTranslationReady OnTranslationReady)
        {
            _requests = requests;
            _OnTranslationReady = OnTranslationReady;
            FindAllQueries();
            ExecuteNextBatch();
        }

        // PORTED_RVA: 0x8c786a8
        private void FindAllQueries()
        {
            mQueries = new List<KeyValuePair<string, string>>();
            foreach (KeyValuePair<string, TranslationQuery> kvp in _requests)
            {
                foreach (string langCode in kvp.Value.TargetLanguagesCode)
                {
                    mQueries.Add(new KeyValuePair<string, string>(kvp.Value.OrigText, kvp.Value.LanguageCode + ":" + langCode));
                }
            }
            mQueries.Sort((a, b) => a.Value.CompareTo(b.Value));
        }

        // PORTED_RVA: 0x8c78a58
        private void ExecuteNextBatch()
        {
            if (mQueries.Count == 0)
            {
                mJobState = eJobState.Succeeded;
                return;
            }
            mCurrentBatch_Text = new List<string>();
            string lastLangs = null;
            int maxLength = 200;
            StringBuilder sb = new StringBuilder();
            int i;
            for (i = 0; i < mQueries.Count; ++i)
            {
                string text = mQueries[i].Key;
                string langs = mQueries[i].Value;
                if (lastLangs == null || langs == lastLangs)
                {
                    if (i != 0)
                    {
                        sb.Append("|||");
                    }
                    sb.Append(text);
                    mCurrentBatch_Text.Add(text);
                    lastLangs = langs;
                }
                if (sb.Length > maxLength)
                {
                    break;
                }
            }
            mQueries.RemoveRange(0, i);
            string[] langsArr = lastLangs.Split(':');
            mCurrentBatch_FromLanguageCode = langsArr[0];
            mCurrentBatch_ToLanguageCode = langsArr[1];
            string url = string.Format("http://www.google.com/translate_t?hl=en&vi=c&ie=UTF8&oe=UTF8&submit=Translate&langpair={0}|{1}&text={2}", mCurrentBatch_FromLanguageCode, mCurrentBatch_ToLanguageCode, Uri.EscapeUriString(sb.ToString()));
            Debug.Log(url);
            www = UnityWebRequest.Get(url);
            I2Utils.SendWebRequest(www);
        }

        // PORTED_RVA: 0x8c78e38
        public override eJobState GetState()
        {
            if (www != null && www.isDone)
            {
                ProcessResult(www.downloadHandler.data, www.error);
                www.Dispose();
                www = null;
            }
            if (www == null)
            {
                ExecuteNextBatch();
            }
            return mJobState;
        }

        // PORTED_RVA: 0x8c78ee4
        public void ProcessResult(byte[] bytes, string errorMsg)
        {
            if (string.IsNullOrEmpty(errorMsg))
            {
                string wwwText = Encoding.UTF8.GetString(bytes, 0, bytes.Length);
                Debug.Log(ParseTranslationResult(wwwText, "aab"));
                if (string.IsNullOrEmpty(errorMsg))
                {
                    if (_OnTranslationReady != null)
                    {
                        _OnTranslationReady(_requests, null);
                    }
                    return;
                }
            }
            mJobState = eJobState.Failed;
            mErrorMessage = errorMsg;
        }

        // PORTED_RVA: 0x8c79018
        private string ParseTranslationResult(string html, string OriginalText)
        {
            try
            {
                int iStart = html.IndexOf("TRANSLATED_TEXT='", StringComparison.Ordinal) + "TRANSLATED_TEXT='".Length;
                int iEnd = html.IndexOf("';var", iStart, StringComparison.Ordinal);
                string str = html.Substring(iStart, iEnd - iStart);
                str = Regex.Replace(str, @"\\x([a-fA-F0-9]{2})", match => char.ConvertFromUtf32(int.Parse(match.Groups[1].Value, NumberStyles.HexNumber)));
                str = Regex.Replace(str, @"&#(\d+);", match => char.ConvertFromUtf32(int.Parse(match.Groups[1].Value)));
                str = str.Replace("<br>", "\n");
                if (OriginalText.ToUpper() == OriginalText)
                {
                    return str.ToUpper();
                }
                if (GoogleTranslation.UppercaseFirst(OriginalText) == OriginalText)
                {
                    return GoogleTranslation.UppercaseFirst(str);
                }
                if (GoogleTranslation.TitleCase(OriginalText) == OriginalText)
                {
                    return GoogleTranslation.TitleCase(str);
                }
                return str;
            }
            catch (Exception ex)
            {
                Debug.LogError(ex.Message);
                return string.Empty;
            }
        }
    }
}
