// PORTED_CLASS: Utils.LdoeDevelop.EditorTimeJsonPreprocessor
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using Framework.Legacy.Core.Value;

namespace Utils.LdoeDevelop
{
    public static class EditorTimeJsonPreprocessor
    {
        // PORTED_RVA: 0x9e7a5d4
        [Conditional("UNITY_EDITOR")]
        public static void Process(IValue root)
        {
            RecursiveProcess(root, DateTimeOffset.UtcNow);
        }

        // PORTED_RVA: 0x9e7ac8c
        [Conditional("UNITY_EDITOR")]
        public static void Process(IValue root, DateTimeOffset nowUtc)
        {
            RecursiveProcess(root, nowUtc);
        }

        // PORTED_RVA: 0x9e7a640
        private static void RecursiveProcess(IValue container, DateTimeOffset now)
        {
            if (container == null || container.IsNull)
            {
                return;
            }

            if (container.TryAsDictionary() is IDictionary<string, IValue> dictionary)
            {
                foreach (string key in new List<string>(dictionary.Keys))
                {
                    IValue value = dictionary[key];
                    if (IsMagicString(value, out string magicContent))
                    {
                        long result = ParseExpression(magicContent, now);
                        dictionary[key] = new LongValue(result);
                    }
                    else
                    {
                        RecursiveProcess(value, now);
                    }
                }
            }
            else if (container.TryAsList() is IList<IValue> list)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    IValue value = list[i];
                    if (IsMagicString(value, out string magicContent))
                    {
                        long result = ParseExpression(magicContent, now);
                        list[i] = new LongValue(result);
                    }
                    else
                    {
                        RecursiveProcess(value, now);
                    }
                }
            }
        }

        // PORTED_RVA: 0x9e7ac90
        private static bool IsMagicString(IValue value, out string magicContent)
        {
            magicContent = null;
            string str = value.AsString(string.Empty);
            if (string.IsNullOrEmpty(str))
            {
                return false;
            }

            if (!str.StartsWith("~", StringComparison.Ordinal))
            {
                return false;
            }

            magicContent = str.Substring(1).Trim();
            return true;
        }

        // PORTED_RVA: 0x9e7b428
        [Conditional("UNITY_EDITOR")]
        [Conditional("REFERENCES_PACKER")]
        public static void Process(IDictionary<string, object> root, DateTimeOffset nowUtc)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            RecursiveProcess(root, nowUtc);
            stopwatch.Stop();
        }

        // PORTED_RVA: 0x9e7b4b4
        private static void RecursiveProcess(object container, DateTimeOffset now)
        {
            if (container is IDictionary<string, object> dictionary)
            {
                foreach (string key in new List<string>(dictionary.Keys))
                {
                    object value = dictionary[key];
                    if (IsMagicString(value, out string magicContent))
                    {
                        dictionary[key] = ParseExpression(magicContent, now);
                    }
                    else
                    {
                        RecursiveProcess(value, now);
                    }
                }
            }
            else if (container is IList<object> list)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    object value = list[i];
                    if (IsMagicString(value, out string magicContent))
                    {
                        list[i] = ParseExpression(magicContent, now);
                    }
                    else
                    {
                        RecursiveProcess(value, now);
                    }
                }
            }
        }

        // PORTED_RVA: 0x9e7b9bc
        private static bool IsMagicString(object value, out string magicContent)
        {
            magicContent = null;
            if (value is string str && str.StartsWith("~", StringComparison.Ordinal))
            {
                magicContent = str.Substring(1).Trim();
                return true;
            }

            return false;
        }

        // PORTED_RVA: 0x9e7add8
        private static long ParseExpression(string expression, DateTimeOffset now)
        {
            if (expression.Equals("ts_now", StringComparison.OrdinalIgnoreCase)
                || expression.Equals("ts_now_seconds", StringComparison.OrdinalIgnoreCase))
            {
                return now.ToUnixTimeSeconds();
            }

            if (expression.Equals("ts_now_milliseconds", StringComparison.OrdinalIgnoreCase))
            {
                return now.ToUnixTimeMilliseconds();
            }

            Match match = Regex.Match(
                expression,
                @"ts_now(?:_(seconds|milliseconds))?\s*([+-])\s*(\d+)([smhd])",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            if (match.Success)
            {
                string unitType = match.Groups[1].Value.ToLowerInvariant();
                string op = match.Groups[2].Value;
                int amount = int.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
                string timeUnit = match.Groups[4].Value.ToLowerInvariant();
                int offsetSeconds = timeUnit switch
                {
                    "s" => amount,
                    "m" => amount * 60,
                    "h" => amount * 3600,
                    "d" => amount * 86400,
                    _ => 0,
                };
                long offset = unitType == "milliseconds" ? (long)offsetSeconds * 1000L : offsetSeconds;
                long baseTime = unitType == "milliseconds" ? now.ToUnixTimeMilliseconds() : now.ToUnixTimeSeconds();
                if (op == "+")
                {
                    return baseTime + offset;
                }

                if (op == "-")
                {
                    return baseTime - offset;
                }
            }

            Match durationMatch = Regex.Match(
                expression,
                @"^(\d+)([smhd])(?:_(seconds|milliseconds))?$",
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            if (durationMatch.Success)
            {
                int amount = int.Parse(durationMatch.Groups[1].Value, CultureInfo.InvariantCulture);
                string timeUnit = durationMatch.Groups[2].Value.ToLowerInvariant();
                string unitType = durationMatch.Groups[3].Value.ToLowerInvariant();
                int seconds = timeUnit switch
                {
                    "s" => amount,
                    "m" => amount * 60,
                    "h" => amount * 3600,
                    "d" => amount * 86400,
                    _ => 0,
                };
                return unitType == "milliseconds" ? (long)seconds * 1000L : seconds;
            }

            return 0L;
        }
    }
}
