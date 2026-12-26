// PORTED_CLASS: Assets.Core.Manager.Payments.LdoeIapMessage
using System;

namespace Assets.Core.Manager.Payments
{
    public static class LdoeIapMessage
    {
        public const string Prefix = "[ldoe_message]";
        private const char DetailSeparator = '\u007c';

        // PORTED_RVA: 0x5800048
        public static string Encode(string label, string detail = default)
        {
            if (string.IsNullOrEmpty(detail))
            {
                return Prefix + label;
            }
            return string.Format("{0}{1}{2}{3}", Prefix, label, DetailSeparator, detail);
        }

        // PORTED_RVA: 0x580020c
        public static bool TryDecode(string raw, out string label, out string detail)
        {
            label = null;
            detail = null;
            if (string.IsNullOrEmpty(raw))
            {
                return false;
            }
            int prefixIndex = raw.IndexOf(Prefix, StringComparison.Ordinal);
            if (prefixIndex < 0)
            {
                return false;
            }
            string body = raw.Substring(prefixIndex + Prefix.Length);
            int separatorIndex = body.IndexOf(DetailSeparator);
            if (separatorIndex < 0)
            {
                label = body;
            }
            else
            {
                label = body.Substring(0, separatorIndex);
                detail = body.Substring(separatorIndex + 1);
            }
            return true;
        }
    }
}
