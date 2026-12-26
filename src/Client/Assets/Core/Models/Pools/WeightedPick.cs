// PORTED_CLASS: Assets.Core.Models.Pools.WeightedPick
using System;
using System.Collections.Generic;

namespace Assets.Core.Models.Pools
{
    public static class WeightedPick
    {
        // PORTED_RVA: 0x5c93ebc
        public static int Pick(List<float> weights, Random random)
        {
            if (weights == null || weights.Count == 0 || random == null)
            {
                return -1;
            }
            float total = 0f;
            for (int i = 0; i < weights.Count; i++)
            {
                total += Sanitized(weights[i]);
            }
            if (total > 0f && !float.IsInfinity(total))
            {
                double threshold = random.NextDouble() * total;
                float cumulative = 0f;
                for (int i = 0; i < weights.Count; i++)
                {
                    cumulative += Sanitized(weights[i]);
                    if (threshold < cumulative)
                    {
                        return i;
                    }
                }
                return weights.Count - 1;
            }
            return random.Next(weights.Count);
        }

        // PORTED_RVA: 0x5c9438c
        private static float Sanitized(float weight)
        {
            if (float.IsNaN(weight) || float.IsInfinity(weight))
            {
                return 0f;
            }
            return Math.Max(weight, 0f);
        }
    }
}
