// PORTED_CLASS: I2.Loc.SpecializationManager
using System;
using System.Collections.Generic;

namespace I2.Loc
{
    public class SpecializationManager : BaseSpecializationManager
    {
        public static SpecializationManager Singleton = new SpecializationManager();

        // PORTED_RVA: 0x8c6ac18
        static SpecializationManager()
        {
        }

        // PORTED_RVA: 0x8c6a11c
        private SpecializationManager()
        {
            InitializeSpecializations();
        }

        // PORTED_RVA: 0x8c6a140
        public static string GetSpecializedText(string text, string specialization = null)
        {
            int num = text.IndexOf("[i2s_", StringComparison.Ordinal);
            if (num < 0)
            {
                return text;
            }
            if (string.IsNullOrEmpty(specialization))
            {
                specialization = Singleton.GetCurrentSpecialization();
            }
            while (!string.IsNullOrEmpty(specialization) && specialization != "Any")
            {
                string text2 = "[i2s_" + specialization + "]";
                int num2 = text.IndexOf(text2, StringComparison.Ordinal);
                if (num2 >= 0)
                {
                    num2 += text2.Length;
                    int num3 = text.IndexOf("[i2s_", num2, StringComparison.Ordinal);
                    if (num3 < 0)
                    {
                        num3 = text.Length;
                    }
                    return text.Substring(num2, num3 - num2);
                }
                specialization = Singleton.GetFallbackSpecialization(specialization);
            }
            return text.Substring(0, num);
        }

        // PORTED_RVA: 0x8c6a340
        public static string SetSpecializedText(string text, string newText, string specialization)
        {
            if (string.IsNullOrEmpty(specialization))
            {
                specialization = "Any";
            }
            if ((text == null || !text.Contains("[i2s_")) && specialization == "Any")
            {
                return newText;
            }
            Dictionary<string, string> specializations = GetSpecializations(text);
            specializations[specialization] = newText;
            return SetSpecializedText(specializations);
        }

        // PORTED_RVA: 0x8c6a6c8
        public static string SetSpecializedText(Dictionary<string, string> specializations)
        {
            if (!specializations.TryGetValue("Any", out string value))
            {
                value = string.Empty;
            }
            foreach (KeyValuePair<string, string> specialization in specializations)
            {
                if (specialization.Key != "Any" && !string.IsNullOrEmpty(specialization.Value))
                {
                    value = value + "[i2s_" + specialization.Key + "]" + specialization.Value;
                }
            }
            return value;
        }

        // PORTED_RVA: 0x8c6a460
        public static Dictionary<string, string> GetSpecializations(string text, Dictionary<string, string> buffer = null)
        {
            if (buffer == null)
            {
                buffer = new Dictionary<string, string>(StringComparer.Ordinal);
            }
            else
            {
                buffer.Clear();
            }
            if (text == null)
            {
                buffer["Any"] = "";
                return buffer;
            }
            int num = 0;
            int num2 = text.IndexOf("[i2s_", StringComparison.Ordinal);
            if (num2 < 0)
            {
                num2 = text.Length;
            }
            buffer["Any"] = text.Substring(0, num2);
            num = num2;
            while (num < text.Length)
            {
                num += "[i2s_".Length;
                int num3 = text.IndexOf(']', num);
                if (num3 < 0)
                {
                    break;
                }
                string key = text.Substring(num, num3 - num);
                num = num3 + 1;
                int num4 = text.IndexOf("[i2s_", num, StringComparison.Ordinal);
                if (num4 < 0)
                {
                    num4 = text.Length;
                }
                string value = text.Substring(num, num4 - num);
                buffer[key] = value;
                num = num4;
            }
            return buffer;
        }

        // PORTED_RVA: 0x8c6a9e0
        public static void AppendSpecializations(string text, List<string> list = null)
        {
            if (text == null)
            {
                return;
            }
            if (list == null)
            {
                list = new List<string>();
            }
            if (!list.Contains("Any"))
            {
                list.Add("Any");
            }
            int num = 0;
            while (num < text.Length)
            {
                num = text.IndexOf("[i2s_", num, StringComparison.Ordinal);
                if (num < 0)
                {
                    break;
                }
                num += "[i2s_".Length;
                int num2 = text.IndexOf(']', num);
                if (num2 < 0)
                {
                    break;
                }
                string item = text.Substring(num, num2 - num);
                if (!list.Contains(item))
                {
                    list.Add(item);
                }
            }
        }
    }
}
