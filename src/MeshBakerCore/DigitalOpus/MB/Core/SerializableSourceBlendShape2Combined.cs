// PORTED_CLASS: DigitalOpus.MB.Core.SerializableSourceBlendShape2Combined
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    [Serializable]
    public class SerializableSourceBlendShape2Combined
    {
        public GameObject[] srcGameObject;
        public int[] srcBlendShapeIdx;
        public GameObject[] combinedMeshTargetGameObject;
        public int[] blendShapeIdx;

        // PORTED_RVA: 0x8d1a290
        public void SetBuffers(GameObject[] srcGameObjs, int[] srcBlendShapeIdxs, GameObject[] targGameObjs, int[] targBlendShapeIdx)
        {
            srcGameObject = srcGameObjs;
            srcBlendShapeIdx = srcBlendShapeIdxs;
            combinedMeshTargetGameObject = targGameObjs;
            blendShapeIdx = targBlendShapeIdx;
        }

        // PORTED_RVA: 0x8d199e4
        public SerializableSourceBlendShape2Combined()
        {
        }
    }
}
