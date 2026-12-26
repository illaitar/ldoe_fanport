#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB_DefaultMeshAssignCustomizer : ScriptableObject, IAssignToMeshCustomizer_SimpleAPI, IAssignToMeshCustomizer
    {
        // PORTED_RVA: 0x8d199f4
        public virtual void meshAssign_UV0(int channel, MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, Mesh mesh, Vector2[] uvs, float[] sliceIndexes)
        {
            mesh.uv = uvs;
        }

        // PORTED_RVA: 0x8d19a10
        public virtual void meshAssign_UV2(int channel, MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, Mesh mesh, Vector2[] uvs, float[] sliceIndexes)
        {
            mesh.uv2 = uvs;
        }

        // PORTED_RVA: 0x8d19a2c
        public virtual void meshAssign_UV3(int channel, MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, Mesh mesh, Vector2[] uvs, float[] sliceIndexes)
        {
            mesh.uv3 = uvs;
        }

        // PORTED_RVA: 0x8d19a48
        public virtual void meshAssign_UV4(int channel, MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, Mesh mesh, Vector2[] uvs, float[] sliceIndexes)
        {
            mesh.uv4 = uvs;
        }

        // PORTED_RVA: 0x8d19a64
        public virtual void meshAssign_UV5(int channel, MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, Mesh mesh, Vector2[] uvs, float[] sliceIndexes)
        {
            mesh.uv5 = uvs;
        }

        // PORTED_RVA: 0x8d19a80
        public virtual void meshAssign_UV6(int channel, MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, Mesh mesh, Vector2[] uvs, float[] sliceIndexes)
        {
            mesh.uv6 = uvs;
        }

        // PORTED_RVA: 0x8d19a9c
        public virtual void meshAssign_UV7(int channel, MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, Mesh mesh, Vector2[] uvs, float[] sliceIndexes)
        {
            mesh.uv7 = uvs;
        }

        // PORTED_RVA: 0x8d19ab8
        public virtual void meshAssign_UV8(int channel, MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, Mesh mesh, Vector2[] uvs, float[] sliceIndexes)
        {
            mesh.uv8 = uvs;
        }

        // PORTED_RVA: 0x8d19ad4
        public virtual void meshAssign_colors(MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, Mesh mesh, Color[] colors, float[] sliceIndexes)
        {
            mesh.colors = colors;
        }

        // PORTED_RVA: 0x8d19af0
        public MB_DefaultMeshAssignCustomizer()
        {
        }
    }
}
