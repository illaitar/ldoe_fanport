// PORTED_CLASS: DigitalOpus.MB.Core.CustomizerNativeArrayPutSliceIndexInUV0_z
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Unity.Collections;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    [CreateAssetMenu(fileName = "MeshAssignCustomizerNativeArrayPutSliceIdxInUV0_z", menuName = "Mesh Baker/Assign To Mesh Customizer/NativeArray API Put Slice Index In UV0.z", order = 1)]
    public class CustomizerNativeArrayPutSliceIndexInUV0_z : MB_DefaultMeshAssignCustomizer_NativeArray
    {
        // PORTED_RVA: 0x8cd7ce4
        public override int UVchannelWithExtraParameter()
        {
            return 0;
        }

        // PORTED_RVA: 0x8cd7cec
        public override void meshAssign_UV(int channel, MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, NativeSlice<Vector3> outUVsInMesh, NativeSlice<float> sliceIndexes)
        {
            if (textureBakeResults.resultType == MB2_TextureBakeResults.ResultType.atlas)
            {
                return;
            }
            if (outUVsInMesh.Length != sliceIndexes.Length)
            {
                Debug.LogError("UV slice buffer was not the same size as the uv buffer");
                return;
            }
            for (int i = 0; i < outUVsInMesh.Length; i++)
            {
                outUVsInMesh[i] = new Vector3(outUVsInMesh[i].x, outUVsInMesh[i].y, sliceIndexes[i]);
            }
        }

        // PORTED_RVA: 0x8cd7e9c
        public CustomizerNativeArrayPutSliceIndexInUV0_z()
        {
        }
    }
}
