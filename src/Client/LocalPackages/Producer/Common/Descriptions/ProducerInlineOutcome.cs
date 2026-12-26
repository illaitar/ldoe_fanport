// PORTED_CLASS: LocalPackages.Producer.Common.Descriptions.ProducerInlineOutcome
using System;

namespace LocalPackages.Producer.Common.Descriptions
{
    public static class ProducerInlineOutcome
    {
        public const string Prefix = "@";

        // PORTED_RVA: 0x44ceff4
        public static string FormatTarget(string outcome)
        {
            return Prefix + outcome;
        }

        // PORTED_RVA: 0x44cf040
        public static bool TryParseTarget(string target, out string outcome)
        {
            outcome = null;
            if (string.IsNullOrEmpty(target) || !target.StartsWith(Prefix, StringComparison.Ordinal))
            {
                return false;
            }

            outcome = target.Substring(Prefix.Length);
            return true;
        }

        // PORTED_RVA: 0x44cf0f8
        public static string FormatNodeId(string sourceId, string port)
        {
            return sourceId + Prefix + port;
        }

        // PORTED_RVA: 0x44cf154
        public static bool TryParseNodeId(string nodeId, out string sourceId, out string port)
        {
            sourceId = null;
            port = null;
            if (string.IsNullOrEmpty(nodeId))
            {
                return false;
            }

            int index = nodeId.IndexOf(Prefix, StringComparison.Ordinal);
            if (index < 1 || index >= nodeId.Length - Prefix.Length)
            {
                return false;
            }

            sourceId = nodeId.Substring(0, index);
            port = nodeId.Substring(index + Prefix.Length);
            return true;
        }
    }
}
