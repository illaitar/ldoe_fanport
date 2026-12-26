// PORTED_CLASS: ConcomitantObjects.WeightedConcomitantObject
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace ConcomitantObjects
{
    [Serializable]
    public class WeightedConcomitantObject
    {
        public int Weight;
        public GameObject[] ConcomitantObjects;
        public bool IsBent;

        // PORTED_RVA: 0x5702b14
        public bool TryGetRandomIndex(out int index)
        {
            int count = ConcomitantObjects.Length;
            index = count != 0 ? UnityEngine.Random.Range(0, count) : -1;
            return count != 0;
        }

        // PORTED_RVA: 0x5702b68
        public WeightedConcomitantObject()
        {
        }
    }
}
