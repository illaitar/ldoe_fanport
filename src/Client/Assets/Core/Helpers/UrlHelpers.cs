// PORTED_CLASS: Assets.Core.Helpers.UrlHelpers
namespace Assets.Core.Helpers
{
    public static class UrlHelpers
    {
        // PORTED_RVA: 0x5b51b84
        public static global::System.Collections.Generic.Dictionary<string, string> ParseUrlParams(string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return new global::System.Collections.Generic.Dictionary<string, string>();
            }

            int startIndex = url.IndexOf('?') + 1;
            if (startIndex <= 0)
            {
                return new global::System.Collections.Generic.Dictionary<string, string>();
            }

            string[] parts = url.Substring(startIndex).Split('&');
            global::System.Collections.Generic.Dictionary<string, string> result = new global::System.Collections.Generic.Dictionary<string, string>(parts.Length);
            for (int i = 0; i < parts.Length; i++)
            {
                string part = parts[i];
                int equalsIndex = part.IndexOf('=');
                string key = part.Substring(0, equalsIndex);
                string value = part.Substring(equalsIndex + 1, part.Length - (equalsIndex + 1));
                result[key] = value;
            }

            return result;
        }

        // PORTED_RVA: 0x5b51d40
        public static string AppendUrlParams(string input, global::System.Collections.Generic.IDictionary<string, string> urlParams)
        {
            global::System.Text.StringBuilder sb = new global::System.Text.StringBuilder(input);
            sb.Append('?');
            int index = 0;
            foreach (global::System.Collections.Generic.KeyValuePair<string, string> kv in urlParams)
            {
                sb.Append(kv.Key + "=" + kv.Value);
                index++;
                if (index < urlParams.Count)
                {
                    sb.Append("&");
                }
            }

            return sb.ToString();
        }
    }
}
