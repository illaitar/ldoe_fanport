// PORTED_CLASS: I2.Loc.I2Utils
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

namespace I2.Loc
{
    public static class I2Utils
    {
        public const string ValidChars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789_";
        public const string NumberChars = "0123456789";
        public const string ValidNameSymbols = ".-_$#@*()[]{}+:?!&',^=<>~`";

        // PORTED_RVA: 0x8c8a560
        public static string ReverseText(string source)
        {
            int len = source.Length;
            char[] output = new char[len];
            char[] separators = new char[] { '\r', '\n' };
            int i = 0;
            while (i < len)
            {
                int idx = source.IndexOfAny(separators, i);
                int end = idx >= 0 ? idx : len;
                Reverse(i, end - 1);
                i = end;
                while (i < len && (source[i] == '\r' || source[i] == '\n'))
                {
                    output[i] = source[i];
                    i++;
                }
            }
            return new string(output);

            // PORTED_RVA: 0x8c92288
            void Reverse(int start, int end)
            {
                for (int j = 0; j <= end - start; j++)
                {
                    output[end - j] = source[start + j];
                }
            }
        }

        // PORTED_RVA: 0x8c84bac
        public static string GetValidTermName(string text, bool allowCategory = false)
        {
            if (text == null)
            {
                return null;
            }
            StringBuilder sb = new StringBuilder();
            bool insideTag = false;
            char tagOpen = '\0';
            bool lastWasSpace = false;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if ((c == '<' || c == '[' || c == '{') && !insideTag)
                {
                    if (c != '{' || i + 1 >= text.Length || text[i + 1] == '[')
                    {
                        insideTag = true;
                        tagOpen = c;
                        continue;
                    }
                }
                else if (insideTag)
                {
                    if (c == '}' && tagOpen == '{')
                    {
                        insideTag = false;
                    }
                    else if (c == ']' && tagOpen == '[')
                    {
                        insideTag = false;
                    }
                    else if (c == '>' && tagOpen == '<')
                    {
                        insideTag = false;
                    }
                    continue;
                }

                char validChar;
                if ((allowCategory && (c == '\\' || c == '"' || c == '/')) ||
                    char.IsLetterOrDigit(c) ||
                    ValidNameSymbols.IndexOf(c) >= 0)
                {
                    validChar = c;
                }
                else
                {
                    validChar = ' ';
                }

                if (!char.IsWhiteSpace(c))
                {
                    sb.Append(validChar);
                    lastWasSpace = false;
                }
                else
                {
                    if (!lastWasSpace && sb.Length > 0)
                    {
                        sb.Append(' ');
                    }
                    lastWasSpace = true;
                }
            }
            return sb.ToString();
        }

        // PORTED_RVA: 0x8c8a078
        public static string SplitLine(string line, int maxCharacters)
        {
            if (maxCharacters <= 0 || line.Length < maxCharacters)
            {
                return line;
            }
            char[] chars = line.ToCharArray();
            bool bAdding = true;
            bool bNewLine = false;
            int nChars = 0;
            for (int i = 0, imax = chars.Length; i < imax; ++i)
            {
                if (bAdding)
                {
                    nChars++;
                    if (chars[i] == '\n')
                    {
                        nChars = 0;
                    }
                    if (nChars >= maxCharacters && char.IsWhiteSpace(chars[i]))
                    {
                        chars[i] = '\n';
                        bAdding = false;
                        bNewLine = false;
                    }
                }
                else if (!char.IsWhiteSpace(chars[i]))
                {
                    bAdding = true;
                    nChars = 0;
                }
                else
                {
                    if (chars[i] != '\n')
                    {
                        chars[i] = '\0';
                    }
                    else
                    {
                        if (!bNewLine)
                        {
                            chars[i] = '\0';
                        }
                        bNewLine = true;
                    }
                }
            }
            return new string(chars.Where(c => c != '\0').ToArray());
        }

        // PORTED_RVA: 0x8c89f00
        public static bool FindNextTag(string line, int iStart, out int tagStart, out int tagEnd)
        {
            tagStart = -1;
            tagEnd = -1;
            int len = line.Length;
            for (tagStart = iStart; tagStart < len; ++tagStart)
            {
                if (line[tagStart] == '[' || line[tagStart] == '(' || line[tagStart] == '{' || line[tagStart] == '<')
                {
                    break;
                }
            }
            if (tagStart == len)
            {
                return false;
            }
            bool bNonASCII = false;
            for (tagEnd = tagStart + 1; tagEnd < len; ++tagEnd)
            {
                char c = line[tagEnd];
                if (c == ']' || c == ')' || c == '}' || c == '>')
                {
                    if (bNonASCII)
                    {
                        return FindNextTag(line, tagEnd + 1, out tagStart, out tagEnd);
                    }
                    return true;
                }
                if (c > '\u00ff')
                {
                    bNonASCII = true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x8c9230c
        public static string RemoveTags(string text)
        {
            return Regex.Replace(text, "\\{\\[(.*?)]}|\\[(.*?)]|\\<(.*?)>", "");
        }

        // PORTED_RVA: 0x8c92394
        public static bool RemoveResourcesPath(ref string sPath)
        {
            int idx1 = sPath.IndexOf("\\Resources\\", StringComparison.Ordinal);
            int idx2 = sPath.IndexOf("\\Resources/", StringComparison.Ordinal);
            int idx3 = sPath.IndexOf("/Resources\\", StringComparison.Ordinal);
            int idx4 = sPath.IndexOf("/Resources/", StringComparison.Ordinal);
            int idx = Mathf.Max(new int[] { idx1, idx2, idx3, idx4 });
            bool result = false;
            if (idx >= 0)
            {
                sPath = sPath.Substring(idx + 11);
                result = true;
            }
            else
            {
                idx = sPath.LastIndexOfAny(LanguageSourceData.CategorySeparators);
                if (idx > 0)
                {
                    sPath = sPath.Substring(idx + 1);
                }
            }
            string ext = Path.GetExtension(sPath);
            if (!string.IsNullOrEmpty(ext))
            {
                sPath = sPath.Substring(0, sPath.Length - ext.Length);
            }
            return result;
        }

        // PORTED_RVA: 0x8c84680
        public static bool IsPlaying()
        {
            return Application.isPlaying;
        }

        // PORTED_RVA: 0x8c92624
        public static string GetPath(this Transform tr)
        {
            Transform parent = tr.parent;
            if (tr == null)
            {
                return tr.name;
            }
            return parent.GetPath() + "/" + tr.name;
        }

        // PORTED_RVA: 0x8c926f4
        public static Transform FindObject(string objectPath)
        {
            return FindObject(SceneManager.GetActiveScene(), objectPath);
        }

        // PORTED_RVA: 0x8c92754
        public static Transform FindObject(Scene scene, string objectPath)
        {
            GameObject[] rootGameObjects = scene.GetRootGameObjects();
            for (int i = 0; i < rootGameObjects.Length; ++i)
            {
                Transform tr = rootGameObjects[i].transform;
                if (tr.name == objectPath)
                {
                    return tr;
                }
                if (objectPath.StartsWith(tr.name + "/", StringComparison.Ordinal))
                {
                    return FindObject(tr, objectPath.Substring(tr.name.Length + 1));
                }
            }
            return null;
        }

        // PORTED_RVA: 0x8c92894
        public static Transform FindObject(Transform root, string objectPath)
        {
            for (int i = 0; i < root.childCount; ++i)
            {
                Transform child = root.GetChild(i);
                if (child.name == objectPath)
                {
                    return child;
                }
                if (objectPath.StartsWith(child.name + "/", StringComparison.Ordinal))
                {
                    return FindObject(child, objectPath.Substring(child.name.Length + 1));
                }
            }
            return null;
        }

        // PORTED_RVA: 0x66e0008
        public static H FindInParents<H>(Transform tr) where H : Component
        {
            if (!tr)
            {
                return null;
            }
            H comp = tr.GetComponent<H>();
            while (!comp && (bool)tr)
            {
                comp = tr.GetComponent<H>();
                tr = tr.parent;
            }
            return comp;
        }

        // PORTED_RVA: 0x8c929bc
        public static string GetCaptureMatch(Match match)
        {
            for (int i = match.Groups.Count - 1; i >= 0; --i)
            {
                if (match.Groups[i].Success)
                {
                    return match.Groups[i].ToString();
                }
            }
            return match.ToString();
        }

        // PORTED_RVA: 0x8c92a64
        public static void SendWebRequest(UnityWebRequest www)
        {
            www.SendWebRequest();
        }
    }
}
