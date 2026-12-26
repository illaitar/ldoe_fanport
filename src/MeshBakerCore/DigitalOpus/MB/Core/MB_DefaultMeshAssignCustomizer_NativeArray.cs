// PORTED_CLASS: DigitalOpus.MB.Core.MB_DefaultMeshAssignCustomizer_NativeArray
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Unity.Collections;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB_DefaultMeshAssignCustomizer_NativeArray : ScriptableObject, IAssignToMeshCustomizer_NativeArrays, IAssignToMeshCustomizer
    {
        // PORTED_RVA: 0x8d1ba54
        public virtual int UVchannelWithExtraParameter()
        {
            return -1;
        }

        // PORTED_RVA: 0x8d1ba5c
        public virtual void meshAssign_UV(int channel, MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, NativeSlice<Vector3> outUVsInMesh, NativeSlice<float> sliceIndexes)
        {
        }

        // PORTED_RVA: 0x8d1ba60
        public virtual void meshAssign_colors(MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, NativeSlice<Color> outUVsInMesh, NativeSlice<float> sliceIndexes)
        {
        }

        // PORTED_RVA: 0x8d1ba64
        public MB_DefaultMeshAssignCustomizer_NativeArray()
        {
        }
    }
}
