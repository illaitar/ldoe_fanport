// PORTED_CLASS: Assets.Core.Models.PcSettings.Descriptions.DefaultGraphicsQualitySettings
using System;
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.PcSettings.Descriptions
{
    public sealed class DefaultGraphicsQualitySettings
    {
        private static readonly (string, int)[] Levels = new (string, int)[]
        {
            ("ultra", 2),
            ("high", 1),
            ("low", 0)
        };

        private readonly IDictionary<string, object> _levels;

        // PORTED_RVA: 0x5cbd9fc
        public bool IsConfigured => _levels.Count > 0;

        // PORTED_RVA: 0x5cbdaa8
        public DefaultGraphicsQualitySettings(IDictionary<string, object> levels)
        {
            _levels = levels;
        }

        // PORTED_RVA: 0x5cbdad8
        public int SelectLevel(string gpu, int memoryMb, string deviceModel, string cpu = null)
        {
            for (int i = 0; i < Levels.Length; i++)
            {
                (string level, int value) = Levels[i];
                if (Matches(level, gpu, memoryMb, deviceModel, cpu))
                {
                    return value;
                }
            }
            return -1;
        }

        // PORTED_RVA: 0x5cbdbc4
        private bool Matches(string level, string gpu, int memoryMb, string deviceModel, string cpu)
        {
            IDictionary<string, object> node = _levels.TryGetNode(level);
            int minMemory = node.GetInt("min_system_memory_mb", 0);
            if (node.Count <= 0 || (minMemory > 0 && memoryMb < minMemory))
            {
                return false;
            }
            if (node.ContainsKey("gpu_masks") && !MatchesAny(gpu, node.GetStringList("gpu_masks")))
            {
                return false;
            }
            if (node.ContainsKey("device_model_masks") && !MatchesAny(deviceModel, node.GetStringList("device_model_masks")))
            {
                return false;
            }
            if (MatchesAny(cpu, node.GetStringList("excluded_cpu_masks")))
            {
                return false;
            }
            if (MatchesAny(gpu, node.GetStringList("excluded_gpu_masks")))
            {
                return false;
            }
            if (MatchesAny(deviceModel, node.GetStringList("excluded_device_model_masks")))
            {
                return false;
            }
            return MatchesPlatform(node.TryGetNode("platform_rules"), memoryMb);
        }

        // PORTED_RVA: 0x5cbe174
        private static bool MatchesPlatform(IDictionary<string, object> rules, int memoryMb)
        {
            IDictionary<string, object> androidRules = rules.TryGetNode("android");
            int minMemory = androidRules.GetInt("min_system_memory_mb", 0);
            return minMemory < 1 || memoryMb >= minMemory;
        }

        // PORTED_RVA: 0x5cbdfc8
        private static bool MatchesAny(string value, List<string> masks)
        {
            foreach (string mask in masks)
            {
                if (!string.IsNullOrEmpty(mask) && MatchesMask(value ?? string.Empty, mask))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5cbe200
        private static bool MatchesMask(string value, string mask)
        {
            int valueIndex = 0;
            int maskIndex = 0;
            int starIndex = -1;
            int matchIndex = 0;
            while (valueIndex < value.Length)
            {
                if (maskIndex < mask.Length && (mask[maskIndex] == '?' || char.ToUpperInvariant(mask[maskIndex]) == char.ToUpperInvariant(value[valueIndex])))
                {
                    valueIndex++;
                    maskIndex++;
                }
                else if (maskIndex < mask.Length && mask[maskIndex] == '*')
                {
                    starIndex = maskIndex;
                    matchIndex = valueIndex;
                    maskIndex++;
                }
                else if (starIndex >= 0)
                {
                    maskIndex = starIndex + 1;
                    matchIndex++;
                    valueIndex = matchIndex;
                }
                else
                {
                    return false;
                }
            }
            while (maskIndex < mask.Length && mask[maskIndex] == '*')
            {
                maskIndex++;
            }
            return maskIndex == mask.Length;
        }
    }
}
