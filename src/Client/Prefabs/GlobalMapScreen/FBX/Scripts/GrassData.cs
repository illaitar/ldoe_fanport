// PORTED_CLASS: Prefabs.GlobalMapScreen.FBX.Scripts.GrassData
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Prefabs.GlobalMapScreen.FBX.Scripts
{
    [Serializable]
    public class GrassData
    {
        public int Amount = 1000;
        public NoiseParam GrassGrowthNoise;
        public Vector4 UVPos = Vector4.zero;
        public Vector2 Size = Vector2.one;
        public Vector2 ScaleMinMax = Vector2.one;
        public Material Material;

        // PORTED_RVA: 0x543e018
        public GrassData()
        {
        }
    }
}
