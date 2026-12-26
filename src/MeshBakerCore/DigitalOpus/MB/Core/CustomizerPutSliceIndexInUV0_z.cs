// PORTED_CLASS: DigitalOpus.MB.Core.CustomizerPutSliceIndexInUV0_z
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    [CreateAssetMenu(fileName = "MeshAssignCustomizerSimpleAPIPutSliceIdxInUV0_z", menuName = "Mesh Baker/Assign To Mesh Customizer/Simple API Put Slice Index In UV0.z", order = 1)]
    public class CustomizerPutSliceIndexInUV0_z : MB_DefaultMeshAssignCustomizer
    {
        // PORTED_RVA: 0x8cd7ea4
        public override void meshAssign_UV0(int channel, MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, Mesh mesh, Vector2[] uvs, float[] sliceIndexes)
        {
            if (textureBakeResults.resultType == MB2_TextureBakeResults.ResultType.atlas)
            {
                mesh.uv = uvs;
                return;
            }
            if (uvs.Length != sliceIndexes.Length)
            {
                Debug.LogError("UV slice buffer was not the same size as the uv buffer");
                return;
            }
            List<Vector3> uvs3 = new List<Vector3>();
            for (int i = 0; i < uvs.Length; i++)
            {
                uvs3.Add(new Vector3(uvs[i].x, uvs[i].y, sliceIndexes[i]));
            }
            mesh.SetUVs(0, uvs3);
        }

        // PORTED_RVA: 0x8cd80ac
        public CustomizerPutSliceIndexInUV0_z()
        {
        }
    }
}
