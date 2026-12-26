// PORTED_CLASS: I2.Loc.LocalizationReader
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace I2.Loc
{
    public class LocalizationReader
    {
        // PORTED_RVA: 0x8c821e4
        public static Dictionary<string, string> ReadTextAsset(TextAsset asset)
        {
            string text = Encoding.UTF8.GetString(asset.bytes, 0, asset.bytes.Length);
            text = text.Replace("\r\n", "\n");
            text = text.Replace("\r", "\n");
            StringReader reader = new StringReader(text);
            Dictionary<string, string> dict = new Dictionary<string, string>(StringComparer.Ordinal);
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                if (TextAsset_ReadLine(line, out string key, out string val, out _, out _, out _) &&
                    !string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(val))
                {
                    dict[key] = val;
                }
            }
            return dict;
        }

        // PORTED_RVA: 0x8c8245c
        public static bool TextAsset_ReadLine(string line, out string key, out string value, out string category, out string comment, out string termType)
        {
            key = string.Empty;
            category = string.Empty;
            comment = string.Empty;
            termType = string.Empty;
            value = string.Empty;

            int iComment = line.LastIndexOf("//", StringComparison.Ordinal);
            if (iComment >= 0)
            {
                comment = line.Substring(iComment + 2).Trim();
                comment = DecodeString(comment);
                line = line.Substring(0, iComment);
            }

            int iEquals = line.IndexOf("=", StringComparison.Ordinal);
            if (iEquals < 0)
            {
                return false;
            }

            key = line.Substring(0, iEquals).Trim();
            value = line.Substring(iEquals + 1).Trim();
            value = value.Replace("\r\n", "\n").Replace("\n", "\\n");
            value = DecodeString(value);

            if (key.Length > 2 && key[0] == '[')
            {
                int iEnd = key.IndexOf(']');
                if (iEnd >= 0)
                {
                    termType = key.Substring(1, iEnd - 1);
                    key = key.Substring(iEnd + 1);
                }
            }

            ValidateFullTerm(ref key);
            return true;
        }

        // PORTED_RVA: 0x8c828c8
        public static string ReadCSVfile(string Path, Encoding encoding)
        {
            string text = string.Empty;
            using (StreamReader reader = new StreamReader(Path, encoding))
            {
                text = reader.ReadToEnd();
            }
            text = text.Replace("\r\n", "\n");
            text = text.Replace("\r", "\n");
            return text;
        }

        // PORTED_RVA: 0x8c82ab4
        public static List<string[]> ReadCSV(string Text, char Separator = ',')
        {
            int iStart = 0;
            List<string[]> csv = new List<string[]>();
            while (iStart < Text.Length)
            {
                string[] line = ParseCSVline(Text, ref iStart, Separator);
                if (line == null)
                {
                    break;
                }
                csv.Add(line);
            }
            return csv;
        }

        // PORTED_RVA: 0x8c82be4
        private static string[] ParseCSVline(string Line, ref int iStart, char Separator)
        {
            List<string> list = new List<string>();
            int textLength = Line.Length;
            int iWordStart = iStart;
            bool insideQuotes = false;

            while (iStart < textLength)
            {
                char c = Line[iStart];
                if (insideQuotes)
                {
                    if (c == '"')
                    {
                        if (iStart + 1 >= textLength || Line[iStart + 1] != '"')
                        {
                            insideQuotes = false;
                        }
                        else if (iStart + 2 < textLength && Line[iStart + 2] == '"')
                        {
                            insideQuotes = false;
                            iStart += 2;
                        }
                        else
                        {
                            iStart++;
                        }
                    }
                }
                else if (c == '\n' || c == Separator)
                {
                    AddCSVtoken(ref list, ref Line, iStart, ref iWordStart);
                    if (c == '\n')
                    {
                        iStart++;
                        break;
                    }
                }
                else if (c == '"')
                {
                    insideQuotes = true;
                }
                iStart++;
            }

            if (iStart > iWordStart)
            {
                AddCSVtoken(ref list, ref Line, iStart, ref iWordStart);
            }
            return list.ToArray();
        }

        // PORTED_RVA: 0x8c82dd4
        private static void AddCSVtoken(ref List<string> list, ref string Line, int iEnd, ref int iWordStart)
        {
            string text = Line.Substring(iWordStart, iEnd - iWordStart);
            iWordStart = iEnd + 1;
            text = text.Replace("\"\"", "\"");
            if (text.Length > 1 && text[0] == '"' && text[text.Length - 1] == '"')
            {
                text = text.Substring(1, text.Length - 2);
            }
            list.Add(text);
        }

        // PORTED_RVA: 0x8c82f5c
        public static List<string[]> ReadI2CSV(string Text)
        {
            string[] lineSeparators = new string[] { "[ln]" };
            string[] colSeparators = new string[] { "[*]" };
            List<string[]> csv = new List<string[]>();
            foreach (string line in Text.Split(lineSeparators, StringSplitOptions.None))
            {
                csv.Add(line.Split(colSeparators, StringSplitOptions.None));
            }
            return csv;
        }

        // PORTED_RVA: 0x8c82820
        public static void ValidateFullTerm(ref string Term)
        {
            Term = Term.Replace('\\', '/');
            int first = Term.IndexOf('/');
            if (first < 0)
            {
                return;
            }
            int last;
            while ((last = Term.LastIndexOf('/')) != first)
            {
                Term = Term.Remove(last, 1);
            }
        }

        // PORTED_RVA: 0x8c83140
        public static string EncodeString(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }
            return str.Replace("\r\n", "<\\n>").Replace("\r", "<\\n>").Replace("\n", "<\\n>");
        }

        // PORTED_RVA: 0x8c82784
        public static string DecodeString(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }
            return str.Replace("<\\n>", "\r\n");
        }

        // PORTED_RVA: 0x8c8322c
        public LocalizationReader()
        {
        }
    }
}
