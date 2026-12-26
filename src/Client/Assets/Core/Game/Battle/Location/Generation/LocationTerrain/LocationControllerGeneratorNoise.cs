// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorNoise
using System.Collections.Generic;
using LibNoise.Unity;
using LibNoise.Unity.Generator;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class LocationControllerGeneratorNoise
    {
        private enum NoiseType
        {
            Billow = 0,
            Checker = 1,
            Perlin = 2,
            RiggedMultifractal = 3,
            Voronoi = 4,
        }

        private static global::System.Collections.Generic.Dictionary<global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorNoise.NoiseType, global::LibNoise.Unity.ModuleBase> _noiseDictionary = new Dictionary<NoiseType, ModuleBase>();

        // PORTED_RVA: 0x4b4fa5c
        static LocationControllerGeneratorNoise()
        {
            ResetStatics();
        }

        // PORTED_RVA: 0x4b4faf8
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _noiseDictionary = new Dictionary<NoiseType, ModuleBase>
            {
                { NoiseType.Billow, GetNoise(NoiseType.Billow) },
                { NoiseType.Checker, GetNoise(NoiseType.Checker) },
                { NoiseType.Perlin, GetNoise(NoiseType.Perlin) },
                { NoiseType.RiggedMultifractal, GetNoise(NoiseType.RiggedMultifractal) },
                { NoiseType.Voronoi, GetNoise(NoiseType.Voronoi) },
            };
        }

        // PORTED_RVA: 0x4b4fc48
        private static global::LibNoise.Unity.ModuleBase GetNoise(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorNoise.NoiseType type)
        {
            switch (type)
            {
                case NoiseType.Billow:
                    return new Billow();
                case NoiseType.Checker:
                    return new Checker();
                case NoiseType.Perlin:
                    return new Perlin();
                case NoiseType.Voronoi:
                    return new Voronoi();
                default:
                    return new RiggedMultifractal();
            }
        }

        // PORTED_RVA: 0x4b4fd7c
        public static global::UnityEngine.Vector2 GetRiggedBillowValue(global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 shiftA, float scaleA, global::UnityEngine.Vector3 shiftB, float scaleB)
        {
            float a = ((float)_noiseDictionary[NoiseType.RiggedMultifractal].GetValue(shiftA + position * scaleA) + 1f) * 0.5f;
            float b = ((float)_noiseDictionary[NoiseType.Billow].GetValue(shiftB + position * scaleB) + 1f) * 0.5f;
            return new Vector2(a, (1f - a) * b);
        }

        // PORTED_RVA: 0x4b4fed8
        public static global::UnityEngine.Vector3 GetRiggedBillowValue(global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 shiftA, float scaleA, global::UnityEngine.Vector3 shiftB, float scaleB, global::UnityEngine.Vector3 shiftC, float scaleC)
        {
            float a = ((float)_noiseDictionary[NoiseType.RiggedMultifractal].GetValue(shiftA + position * scaleA) + 1f) * 0.5f;
            float b = ((float)_noiseDictionary[NoiseType.Billow].GetValue(shiftB + position * scaleB) + 1f) * 0.5f;
            float c = (float)_noiseDictionary[NoiseType.Perlin].GetValue(shiftC + position * scaleC);
            return new Vector3(a, (1f - a) * b, c * 4f + 4f);
        }

        // PORTED_RVA: 0x4b50098
        public static global::UnityEngine.Vector3 GetRiggedBillowValue(global::UnityEngine.Vector3 noiseRgbIntensity, global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 shiftA, float scaleA, global::UnityEngine.Vector3 shiftB, float scaleB, global::UnityEngine.Vector3 shiftC, float scaleC)
        {
            float a = ((float)_noiseDictionary[NoiseType.RiggedMultifractal].GetValue(shiftA + position * scaleA) + 1f) * 0.5f;
            float b = ((float)_noiseDictionary[NoiseType.Billow].GetValue(shiftB + position * scaleB) + 1f) * 0.5f;
            float c = (float)_noiseDictionary[NoiseType.Perlin].GetValue(shiftC + position * scaleC);
            return new Vector3(
                EvaluateIntensity(a, noiseRgbIntensity.x),
                EvaluateIntensity((1f - a) * b, noiseRgbIntensity.y),
                EvaluateIntensity(c, noiseRgbIntensity.z) * 4f + 4f);
        }

        // PORTED_RVA: 0x4b502c4
        public static global::UnityEngine.Vector3 GetRiggedBillowValueSwamp(global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 shiftA, float scaleA, global::UnityEngine.Vector3 shiftB, float scaleB, global::UnityEngine.Vector3 shiftC, float scaleC)
        {
            float a = ((float)_noiseDictionary[NoiseType.RiggedMultifractal].GetValue(shiftA + position * scaleA) + 1f) * 0.5f;
            float b = ((float)_noiseDictionary[NoiseType.Billow].GetValue(shiftB + position * scaleB) + 1f) * 0.5f;
            float c = (float)_noiseDictionary[NoiseType.Perlin].GetValue(shiftC + position * scaleC);
            return new Vector3(a, (1f - a) * b, c * 4f);
        }

        // PORTED_RVA: 0x4b50480
        public static global::UnityEngine.Vector3 GetRiggedBillowValueRoads(global::UnityEngine.Vector3 position, float scaleA, float scaleB, float scaleC)
        {
            float a = ((float)_noiseDictionary[NoiseType.RiggedMultifractal].GetValue(position * scaleA + Vector3.zero) + 1f) * 0.5f;
            float b = ((float)_noiseDictionary[NoiseType.Billow].GetValue(position * scaleB + Vector3.zero) + 1f) * 0.5f;
            float c = ((float)_noiseDictionary[NoiseType.Perlin].GetValue(position * scaleC + Vector3.zero) + 1f) * 0.5f;
            return new Vector3(a, b, c);
        }

        // PORTED_RVA: 0x4b506b8
        private static float EvaluateIntensity(float value, float intensity)
        {
            if (intensity > 0f)
            {
                return value + (1f - value) * intensity;
            }
            return (intensity + 1f) * value;
        }

        // PORTED_RVA: 0x4b506e0
        public LocationControllerGeneratorNoise()
        {
        }
    }
}
