// PORTED_CLASS: I2.Loc.GoogleTranslation
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine.Networking;

namespace I2.Loc
{
    public static class GoogleTranslation
    {
        public delegate void fnOnTranslated(string Translation, string Error);

        public delegate void fnOnTranslationReady(Dictionary<string, TranslationQuery> dict, string error);

        private static List<UnityWebRequest> mCurrentTranslations;
        private static List<TranslationJob> mTranslationJobs;

        // PORTED_RVA: 0x8c777c0
        static GoogleTranslation()
        {
            mCurrentTranslations = new List<UnityWebRequest>();
            mTranslationJobs = new List<TranslationJob>();
        }

        // PORTED_RVA: 0x8c744a4
        public static bool CanTranslate()
        {
            return LocalizationManager.Sources.Count > 0 && !string.IsNullOrEmpty(LocalizationManager.GetWebServiceURL());
        }

        // PORTED_RVA: 0x8c7454c
        public static void Translate(string text, string LanguageCodeFrom, string LanguageCodeTo, fnOnTranslated OnTranslationReady)
        {
            LocalizationManager.InitializeIfNeeded();
            if (!CanTranslate())
            {
                OnTranslationReady(null, "WebService is not set correctly or needs to be reinstalled");
                return;
            }
            if (LanguageCodeTo == LanguageCodeFrom)
            {
                OnTranslationReady(text, null);
                return;
            }
            Dictionary<string, TranslationQuery> queries = new Dictionary<string, TranslationQuery>(StringComparer.Ordinal);
            if (string.IsNullOrEmpty(LanguageCodeTo))
            {
                OnTranslationReady(string.Empty, null);
                return;
            }
            CreateQueries(text, LanguageCodeFrom, LanguageCodeTo, queries);
            Translate(queries, delegate(Dictionary<string, TranslationQuery> results, string error)
            {
                if (!string.IsNullOrEmpty(error) || results.Count == 0)
                {
                    OnTranslationReady(null, error);
                    return;
                }
                string result = RebuildTranslation(text, queries, LanguageCodeTo);
                OnTranslationReady(result, null);
            }, false);
        }

        // PORTED_RVA: 0x8c74c04
        public static string ForceTranslate(string text, string LanguageCodeFrom, string LanguageCodeTo)
        {
            Dictionary<string, TranslationQuery> dict = new Dictionary<string, TranslationQuery>(StringComparer.Ordinal);
            AddQuery(text, LanguageCodeFrom, LanguageCodeTo, dict);
            TranslationJob_Main job = new TranslationJob_Main(dict, null);
            while (true)
            {
                TranslationJob.eJobState state = job.GetState();
                if (state == TranslationJob.eJobState.Running)
                {
                    continue;
                }
                if (state == TranslationJob.eJobState.Failed)
                {
                    return null;
                }
                break;
            }
            return GetQueryResult(text, "", dict);
        }

        // PORTED_RVA: 0x8c74b78
        public static void Translate(Dictionary<string, TranslationQuery> requests, fnOnTranslationReady OnTranslationReady, bool usePOST = true)
        {
            AddTranslationJob(new TranslationJob_Main(requests, OnTranslationReady));
        }

        // PORTED_RVA: 0x8c75370
        public static bool ForceTranslate(Dictionary<string, TranslationQuery> requests, bool usePOST = true)
        {
            TranslationJob_Main job = new TranslationJob_Main(requests, null);
            while (true)
            {
                TranslationJob.eJobState state = job.GetState();
                if (state == TranslationJob.eJobState.Running)
                {
                    continue;
                }
                if (state == TranslationJob.eJobState.Failed)
                {
                    return false;
                }
                return true;
            }
        }

        // PORTED_RVA: 0x8c753ec
        public static List<string> ConvertTranslationRequest(Dictionary<string, TranslationQuery> requests, bool encodeGET)
        {
            List<string> list = new List<string>();
            StringBuilder sb = new StringBuilder();
            foreach (KeyValuePair<string, TranslationQuery> kvp in requests)
            {
                TranslationQuery query = kvp.Value;
                if (sb.Length > 0)
                {
                    sb.Append("<I2Loc>");
                }
                sb.Append(GoogleLanguages.GetGoogleLanguageCode(query.LanguageCode));
                sb.Append(":");
                for (int i = 0; i < query.TargetLanguagesCode.Length; ++i)
                {
                    if (i != 0)
                    {
                        sb.Append(",");
                    }
                    sb.Append(GoogleLanguages.GetGoogleLanguageCode(query.TargetLanguagesCode[i]));
                }
                sb.Append("=");
                string text = TitleCase(query.Text) == query.Text ? query.Text.ToLowerInvariant() : query.Text;
                if (!encodeGET)
                {
                    sb.Append(text);
                }
                else
                {
                    sb.Append(Uri.EscapeDataString(text));
                    if (sb.Length > 4000)
                    {
                        list.Add(sb.ToString());
                        sb.Length = 0;
                    }
                }
            }
            list.Add(sb.ToString());
            return list;
        }

        // PORTED_RVA: 0x8c75254
        private static void AddTranslationJob(TranslationJob job)
        {
            mTranslationJobs.Add(job);
            if (mTranslationJobs.Count == 1)
            {
                CoroutineManager.Start(WaitForTranslations());
            }
        }

        // PORTED_RVA: 0x8c759f8
        private static IEnumerator WaitForTranslations()
        {
            while (mTranslationJobs.Count > 0)
            {
                TranslationJob[] jobs = mTranslationJobs.ToArray();
                foreach (TranslationJob job in jobs)
                {
                    if (job.GetState() != TranslationJob.eJobState.Running)
                    {
                        mTranslationJobs.Remove(job);
                    }
                }
                yield return null;
            }
        }

        // PORTED_RVA: 0x8c75a78
        public static string ParseTranslationResult(string html, Dictionary<string, TranslationQuery> requests)
        {
            if (html.StartsWith("<!DOCTYPE html>") || html.StartsWith("<HTML>"))
            {
                if (html.Contains("The script completed but did not return anything"))
                {
                    return "The current Google WebService is not supported.\nPlease, delete the WebService from the Google Drive and Install the latest version.";
                }
                if (html.Contains("Service invoked too many times in a short time"))
                {
                    return "";
                }
                return "There was a problem contacting the WebService. Please try again later\n" + html;
            }

            string[] array = html.Split(new string[] { "<I2Loc>" }, StringSplitOptions.None);
            string[] sep = new string[] { "<i2>" };
            int i = 0;
            foreach (string key in requests.Keys.ToArray())
            {
                TranslationQuery query = FindQueryFromOrigText(key, requests);
                string text = array[i++];
                if (query.Tags != null)
                {
                    for (int j = query.Tags.Length - 1; j >= 0; --j)
                    {
                        text = text.Replace(GetGoogleNoTranslateTag(j), query.Tags[j]);
                    }
                }
                query.Results = text.Split(sep, StringSplitOptions.None);
                if (TitleCase(key) == key)
                {
                    for (int j = 0; j < query.Results.Length; ++j)
                    {
                        query.Results[j] = TitleCase(query.Results[j]);
                    }
                }
                requests[query.OrigText] = query;
            }
            return null;
        }

        // PORTED_RVA: 0x8c76148
        public static bool IsTranslating()
        {
            return mCurrentTranslations.Count > 0 || mTranslationJobs.Count > 0;
        }

        // PORTED_RVA: 0x8c761fc
        public static void CancelCurrentGoogleTranslations()
        {
            mCurrentTranslations.Clear();
            foreach (TranslationJob job in mTranslationJobs)
            {
                job.Dispose();
            }
            mTranslationJobs.Clear();
        }

        // PORTED_RVA: 0x8c7484c
        public static void CreateQueries(string text, string LanguageCodeFrom, string LanguageCodeTo, Dictionary<string, TranslationQuery> dict)
        {
            if (!text.Contains("[i2s_"))
            {
                CreateQueries_Plurals(text, LanguageCodeFrom, LanguageCodeTo, dict);
                return;
            }
            Dictionary<string, string> specializations = SpecializationManager.GetSpecializations(text, null);
            foreach (KeyValuePair<string, string> kvp in specializations)
            {
                CreateQueries_Plurals(kvp.Value, LanguageCodeFrom, LanguageCodeTo, dict);
            }
        }

        // PORTED_RVA: 0x8c763f0
        private static void CreateQueries_Plurals(string text, string LanguageCodeFrom, string LanguageCodeTo, Dictionary<string, TranslationQuery> dict)
        {
            bool forceTag = text.Contains("{[#");
            bool hasPlural = text.Contains("[i2p_");
            if (!HasParameters(text) || (!forceTag && !hasPlural))
            {
                AddQuery(text, LanguageCodeFrom, LanguageCodeTo, dict);
                return;
            }
            for (ePluralType pluralType = ePluralType.Zero; pluralType <= ePluralType.Plural; ++pluralType)
            {
                string pluralName = pluralType.ToString();
                if (GoogleLanguages.LanguageHasPluralType(LanguageCodeTo, pluralName))
                {
                    string pluralText = GetPluralText(text, pluralName);
                    int testNum = GoogleLanguages.GetPluralTestNumber(LanguageCodeTo, pluralType);
                    string pluralParam = GetPluralParameter(pluralText, forceTag);
                    if (!string.IsNullOrEmpty(pluralParam))
                    {
                        pluralText = pluralText.Replace(pluralParam, testNum.ToString());
                    }
                    AddQuery(pluralText, LanguageCodeFrom, LanguageCodeTo, dict);
                }
            }
        }

        // PORTED_RVA: 0x8c74dc4
        public static void AddQuery(string text, string LanguageCodeFrom, string LanguageCodeTo, Dictionary<string, TranslationQuery> dict)
        {
            if (string.IsNullOrEmpty(text))
            {
                return;
            }
            if (!dict.ContainsKey(text))
            {
                TranslationQuery query = new TranslationQuery
                {
                    OrigText = text,
                    LanguageCode = LanguageCodeFrom,
                    TargetLanguagesCode = new string[] { LanguageCodeTo }
                };
                query.Text = text;
                ParseNonTranslatableElements(ref query);
                dict[text] = query;
                return;
            }
            TranslationQuery existing = dict[text];
            if (Array.IndexOf(existing.TargetLanguagesCode, LanguageCodeTo) < 0)
            {
                existing.TargetLanguagesCode = existing.TargetLanguagesCode.Concat(new string[] { LanguageCodeTo }).Distinct().ToArray();
            }
            dict[text] = existing;
        }

        // PORTED_RVA: 0x8c76ea4
        private static string GetTranslation(string text, string LanguageCodeTo, Dictionary<string, TranslationQuery> dict)
        {
            if (!dict.ContainsKey(text))
            {
                return null;
            }
            TranslationQuery query = dict[text];
            int idx = Array.IndexOf(query.TargetLanguagesCode, LanguageCodeTo);
            if (idx < 0)
            {
                return "";
            }
            if (query.Results == null)
            {
                return "";
            }
            return query.Results[idx];
        }

        // PORTED_RVA: 0x8c75ef4
        private static TranslationQuery FindQueryFromOrigText(string origText, Dictionary<string, TranslationQuery> dict)
        {
            foreach (KeyValuePair<string, TranslationQuery> kvp in dict)
            {
                if (kvp.Value.OrigText == origText)
                {
                    return kvp.Value;
                }
            }
            return default(TranslationQuery);
        }

        // PORTED_RVA: 0x8c76650
        public static bool HasParameters(string text)
        {
            int idx = text.IndexOf("{[", StringComparison.Ordinal);
            if (idx < 0)
            {
                return false;
            }
            return text.IndexOf("]}", idx, StringComparison.Ordinal) > 0;
        }

        // PORTED_RVA: 0x8c76824
        public static string GetPluralParameter(string text, bool forceTag)
        {
            int idx = text.IndexOf("{[#", StringComparison.Ordinal);
            if (idx < 0)
            {
                if (forceTag)
                {
                    return null;
                }
                idx = text.IndexOf("{[", StringComparison.Ordinal);
            }
            if (idx < 0)
            {
                return null;
            }
            int endIdx = text.IndexOf("]}", idx + 2, StringComparison.Ordinal);
            if (endIdx < 0)
            {
                return null;
            }
            return text.Substring(idx, endIdx - idx + 2);
        }

        // PORTED_RVA: 0x8c766ec
        public static string GetPluralText(string text, string pluralType)
        {
            pluralType = "[i2p_" + pluralType + "]";
            int idx = text.IndexOf(pluralType, StringComparison.Ordinal);
            if (idx >= 0)
            {
                idx += pluralType.Length;
                int endIdx = text.IndexOf("[i2p_", idx, StringComparison.Ordinal);
                if (endIdx < 0)
                {
                    endIdx = text.Length;
                }
                return text.Substring(idx, endIdx - idx);
            }
            idx = text.IndexOf("[i2p_", StringComparison.Ordinal);
            if (idx < 0)
            {
                return text;
            }
            if (idx > 0)
            {
                return text.Substring(0, idx);
            }
            idx = text.IndexOf("]", StringComparison.Ordinal);
            if (idx < 0)
            {
                return text;
            }
            idx++;
            int nextIdx = text.IndexOf("[i2p_", idx, StringComparison.Ordinal);
            if (nextIdx < 0)
            {
                nextIdx = text.Length;
            }
            return text.Substring(idx, nextIdx - idx);
        }

        // PORTED_RVA: 0x8c76fa4
        private static int FindClosingTag(string tag, MatchCollection matches, int startIndex)
        {
            int i = startIndex;
            int count = matches.Count;
            while (i < count)
            {
                string match = I2Utils.GetCaptureMatch(matches[i]);
                if (match[0] == '/' && tag.StartsWith(match.Substring(1), StringComparison.Ordinal))
                {
                    return i;
                }
                i++;
            }
            return -1;
        }

        // PORTED_RVA: 0x8c76098
        private static string GetGoogleNoTranslateTag(int tagNumber)
        {
            if (tagNumber < 70)
            {
                return "++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++".Substring(0, tagNumber + 1);
            }
            string s = "";
            for (int i = -1; i < tagNumber; ++i)
            {
                s += "+";
            }
            return s;
        }

        // PORTED_RVA: 0x8c76914
        private static void ParseNonTranslatableElements(ref TranslationQuery query)
        {
            MatchCollection matches = Regex.Matches(query.Text, "\\{\\[(.*?)]}|\\[(.*?)]|\\<(.*?)>");
            if (matches == null || matches.Count == 0)
            {
                return;
            }
            string text = query.Text;
            List<string> tags = new List<string>();
            for (int i = 0, imax = matches.Count; i < imax; ++i)
            {
                string tag = I2Utils.GetCaptureMatch(matches[i]);
                int closingIdx = FindClosingTag(tag, matches, i);
                if (closingIdx < 0)
                {
                    string fullMatch = matches[i].ToString();
                    if (fullMatch.StartsWith("{[", StringComparison.Ordinal) && fullMatch.EndsWith("]}", StringComparison.Ordinal))
                    {
                        text = text.Replace(fullMatch, GetGoogleNoTranslateTag(tags.Count) + " ");
                        tags.Add(fullMatch);
                    }
                }
                else if (tag == "i2nt")
                {
                    string sub = query.Text.Substring(matches[i].Index, matches[closingIdx].Index - matches[i].Index + matches[closingIdx].Length);
                    text = text.Replace(sub, GetGoogleNoTranslateTag(tags.Count) + " ");
                    tags.Add(sub);
                }
                else
                {
                    string openTag = matches[i].ToString();
                    text = text.Replace(openTag, GetGoogleNoTranslateTag(tags.Count) + " ");
                    tags.Add(openTag);
                    string closeTag = matches[closingIdx].ToString();
                    text = text.Replace(closeTag, GetGoogleNoTranslateTag(tags.Count) + " ");
                    tags.Add(closeTag);
                }
            }
            query.Text = text;
            query.Tags = tags.ToArray();
        }

        // PORTED_RVA: 0x8c75138
        public static string GetQueryResult(string text, string LanguageCodeTo, Dictionary<string, TranslationQuery> dict)
        {
            if (!dict.ContainsKey(text))
            {
                return null;
            }
            TranslationQuery query = dict[text];
            if (query.Results == null || query.Results.Length < 0)
            {
                return null;
            }
            if (string.IsNullOrEmpty(LanguageCodeTo))
            {
                return query.Results[0];
            }
            int idx = Array.IndexOf(query.TargetLanguagesCode, LanguageCodeTo);
            if (idx < 0)
            {
                return null;
            }
            return query.Results[idx];
        }

        // PORTED_RVA: 0x8c7706c
        public static string RebuildTranslation(string text, Dictionary<string, TranslationQuery> dict, string LanguageCodeTo)
        {
            if (!text.Contains("[i2s_"))
            {
                return RebuildTranslation_Plural(text, dict, LanguageCodeTo);
            }
            Dictionary<string, string> specializations = SpecializationManager.GetSpecializations(text, null);
            Dictionary<string, string> translated = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, string> kvp in specializations)
            {
                translated[kvp.Key] = RebuildTranslation_Plural(kvp.Value, dict, LanguageCodeTo);
            }
            return SpecializationManager.SetSpecializedText(translated);
        }

        // PORTED_RVA: 0x8c77394
        private static string RebuildTranslation_Plural(string text, Dictionary<string, TranslationQuery> dict, string LanguageCodeTo)
        {
            bool forceTag = text.Contains("{[#");
            bool hasPlural = text.Contains("[i2p_");
            if (!HasParameters(text) || (!forceTag && !hasPlural))
            {
                return GetTranslation(text, LanguageCodeTo, dict);
            }
            StringBuilder sb = new StringBuilder();
            string pluralBase = null;
            for (ePluralType pluralType = ePluralType.Plural; pluralType >= ePluralType.Zero; --pluralType)
            {
                string pluralName = pluralType.ToString();
                if (!GoogleLanguages.LanguageHasPluralType(LanguageCodeTo, pluralName))
                {
                    continue;
                }
                string pluralText = GetPluralText(text, pluralName);
                int testNum = GoogleLanguages.GetPluralTestNumber(LanguageCodeTo, pluralType);
                string pluralParam = GetPluralParameter(pluralText, forceTag);
                if (!string.IsNullOrEmpty(pluralParam))
                {
                    pluralText = pluralText.Replace(pluralParam, testNum.ToString());
                }
                string translated = GetTranslation(pluralText, LanguageCodeTo, dict);
                if (!string.IsNullOrEmpty(pluralParam))
                {
                    translated = translated.Replace(testNum.ToString(), pluralParam);
                }
                if (pluralType == ePluralType.Plural)
                {
                    pluralBase = translated;
                }
                else
                {
                    if (translated == pluralBase)
                    {
                        continue;
                    }
                    sb.AppendFormat("[i2p_{0}]", pluralName);
                }
                sb.Append(translated);
            }
            return sb.ToString();
        }

        // PORTED_RVA: 0x8c77704
        public static string UppercaseFirst(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }
            char[] chars = s.ToLower().ToCharArray();
            chars[0] = char.ToUpper(chars[0]);
            return new string(chars);
        }

        // PORTED_RVA: 0x8c75950
        public static string TitleCase(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }
            return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(s);
        }
    }
}
