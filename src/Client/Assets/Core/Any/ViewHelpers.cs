// PORTED_CLASS: Assets.Core.Any.ViewHelpers
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Randoms;
using UnityEngine;

namespace Assets.Core.Any
{
    public static class ViewHelpers
    {
        // PORTED_RVA: 0x532ecb4
        public static float CalculateLocationMusicVolumeAdjustment(Vector3 sourcePosition, Vector3 playerPosition, float zeroVolumeDistance, float maxVolumeDistance)
        {
            float distance = System.Math.Max(zeroVolumeDistance, Vector3.Distance(sourcePosition, playerPosition));
            if (System.Math.Abs(distance - zeroVolumeDistance) < 0.0001f)
            {
                return 0f;
            }

            if (distance >= maxVolumeDistance)
            {
                return 1f;
            }

            return Mathf.Clamp01((distance - zeroVolumeDistance) / (maxVolumeDistance - zeroVolumeDistance));
        }

        // PORTED_RVA: 0x690c088
        public static List<T> ShuffleList<T>(IEnumerable<T> data)
        {
            return data.OrderBy(a => Guid.NewGuid()).ToList();
        }

        // PORTED_RVA: 0x690b310
        public static T CalculateRandomItemByWeight<T>(IList<T> data, Func<T, float> GetWeight, IRandomModel randomModel = null)
        {
            if (data.Count == 0)
            {
                return default;
            }

            float totalWeight = 0f;
            for (int i = 0; i < data.Count; i++)
            {
                totalWeight += GetWeight(data[i]);
            }

            float random = randomModel == null
                ? UnityEngine.Random.Range(0f, 1f)
                : randomModel.FromRange(0f, 1f);

            int count = data.Count;
            float currentWeight = 0f;
            for (int i = 0; i < count; i++)
            {
                T item = data[i];
                float weight = GetWeight(item);
                if (i == count - 1)
                {
                    return item;
                }

                currentWeight += weight;
                if (random <= currentWeight / totalWeight)
                {
                    return item;
                }
            }

            return default;
        }
    }
}
