// PORTED_CLASS: Assets.Core.Extensions.StringExtension
namespace Assets.Core.Extensions
{
    public static class StringExtension
    {
        private static string _zeroString = "0";

        // PORTED_RVA: 0x5b607a0
        public static bool IsZero(this string item)
        {
            return item == _zeroString;
        }

        // PORTED_RVA: 0x5b5cf44
        public static bool ContainsCaseInsensitive(this string source, string target)
        {
            if (source == null)
            {
                return false;
            }
            return source.IndexOf(target, global::System.StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // PORTED_RVA: 0x5b60804
        public static global::Assets.Core.Game.Battle.Gui.BuilderUI.Tabs.SupplyViewState GetSupplyViewState(this string item)
        {
            if (item == "food")
            {
                return global::Assets.Core.Game.Battle.Gui.BuilderUI.Tabs.SupplyViewState.Food;
            }
            if (item == "sewerage")
            {
                return global::Assets.Core.Game.Battle.Gui.BuilderUI.Tabs.SupplyViewState.Sewerage;
            }
            if (item == "electricity")
            {
                return global::Assets.Core.Game.Battle.Gui.BuilderUI.Tabs.SupplyViewState.Electricity;
            }
            return global::Assets.Core.Game.Battle.Gui.BuilderUI.Tabs.SupplyViewState.None;
        }

        // PORTED_RVA: 0x5b608c0
        public static string NullIfEmpty(this string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return null;
            }
            return s;
        }

        // PORTED_RVA: 0x5b608e0
        public static string RemoveExtraWhitespaces(this string s)
        {
            return global::System.Text.RegularExpressions.Regex.Replace(s, "\\s+", " ");
        }

        // PORTED_RVA: 0x5b60968
        public static int CountOccurrences(this string text, string searchString)
        {
            return global::System.Text.RegularExpressions.Regex.Matches(text, global::System.Text.RegularExpressions.Regex.Escape(searchString)).Count;
        }

        // PORTED_RVA: 0x6868650
        public static string ToBeautifiedString<TKey, TValue>(this global::System.Collections.Generic.IDictionary<TKey, TValue> dict)
        {
            global::System.Text.StringBuilder sb = new global::System.Text.StringBuilder();
            sb.Append("{{ ");
            int count = 0;
            foreach (global::System.Collections.Generic.KeyValuePair<TKey, TValue> pair in dict)
            {
                sb.Append(string.Format("{{ {0}: {1} }}", pair.Key, pair.Value));
                count++;
                if (count < dict.Count)
                {
                    sb.Append(", ");
                }
            }
            sb.Append(" }}");
            return sb.ToString();
        }

        // PORTED_RVA: 0x6867c90
        public static string ToBeautifiedString<T>(this global::System.Collections.Generic.IEnumerable<T> enumerable)
        {
            global::System.Text.StringBuilder sb = new global::System.Text.StringBuilder();
            sb.Append('[');
            using (global::System.Collections.Generic.IEnumerator<T> enumerator = enumerable.GetEnumerator())
            {
                if (enumerator.MoveNext())
                {
                    sb.Append(enumerator.Current);
                    while (enumerator.MoveNext())
                    {
                        sb.Append(", ");
                        sb.Append(enumerator.Current);
                    }
                }
            }
            sb.Append(']');
            return sb.ToString();
        }

        // PORTED_RVA: 0x5b609ec
        public static string SafeGetFirstCharactersSubstring(this string s, int charactersLength)
        {
            return s.Substring(0, global::System.Math.Min(s.Length, charactersLength));
        }

        // PORTED_RVA: 0x6867b58
        public static string AsColored<T>(this T value)
        {
            return "<color=yellow>" + value.ToString() + "</color>";
        }

        // PORTED_RVA: 0x5b60a6c
        public static string Truncate(this string value, int maxLength)
        {
            if (value == null || value.Length <= maxLength)
            {
                return value;
            }
            return value.Substring(0, maxLength);
        }
    }
}
