// PORTED_CLASS: BzKovSoft.ObjectSlicer.BzMeshData
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace BzKovSoft.ObjectSlicer
{
    public class BzMeshData
    {
        public List<Vector3> WorldVertices;
        public List<Vector3> Vertices;
        public List<Vector3> Normals;
        public List<Color> Colors;
        public List<Color32> Colors32;
        public List<Vector2> UV;
        public List<Vector2> UV2;
        public List<Vector2> UV3;
        public List<Vector2> UV4;
        public List<Vector4> Tangents;
        public List<BoneWeight> BoneWeights;
        public readonly Matrix4x4[] Bindposes;
        public List<BzTriangle> Triangles;
        public int SubMeshCount;
        public List<BzMeshItemData> Meshes;
        public Material[] Materials;

        // PORTED_RVA: 0x95933e8
        public bool NormalsExists
        {
            get
            {
                return Normals != null;
            }
        }

        // PORTED_RVA: 0x95933f8
        public bool ColorsExists
        {
            get
            {
                return Colors != null;
            }
        }

        // PORTED_RVA: 0x9593408
        public bool Colors32Exists
        {
            get
            {
                return Colors32 != null;
            }
        }

        // PORTED_RVA: 0x9593418
        public bool UVExists
        {
            get
            {
                return UV != null;
            }
        }

        // PORTED_RVA: 0x9593428
        public bool UV2Exists
        {
            get
            {
                return UV2 != null;
            }
        }

        // PORTED_RVA: 0x9593438
        public bool UV3Exists
        {
            get
            {
                return UV3 != null;
            }
        }

        // PORTED_RVA: 0x9593448
        public bool UV4Exists
        {
            get
            {
                return UV4 != null;
            }
        }

        // PORTED_RVA: 0x9593458
        public bool TangentsExists
        {
            get
            {
                return Tangents != null;
            }
        }

        // PORTED_RVA: 0x9593468
        public bool BoneWeightsExists
        {
            get
            {
                return BoneWeights != null;
            }
        }

        // PORTED_RVA: 0x9593478
        public bool MaterialsExists
        {
            get
            {
                return Materials != null;
            }
        }

        // PORTED_RVA: 0x9593488
        public BzMeshData(Mesh initFrom, Material[] materials)
        {
            Materials = materials;
            int capacity = initFrom.vertexCount / 3;
            Bindposes = initFrom.bindposes;
            if (Bindposes.Length == 0)
            {
                Bindposes = null;
            }
            Vertices = new List<Vector3>(capacity);
            Normals = new List<Vector3>(capacity);
            Colors = new List<Color>();
            Colors32 = new List<Color32>();
            UV = new List<Vector2>(capacity);
            UV2 = new List<Vector2>();
            UV3 = new List<Vector2>();
            UV4 = new List<Vector2>();
            Tangents = new List<Vector4>();
            BoneWeights = new List<BoneWeight>(Bindposes == null ? 0 : capacity);
            Triangles = new List<BzTriangle>(capacity);
            SubMeshCount = initFrom.subMeshCount;
            initFrom.GetVertices(Vertices);
            initFrom.GetNormals(Normals);
            initFrom.GetColors(Colors);
            initFrom.GetColors(Colors32);
            initFrom.GetUVs(0, UV);
            initFrom.GetUVs(1, UV2);
            initFrom.GetUVs(2, UV3);
            initFrom.GetUVs(3, UV4);
            initFrom.GetTangents(Tangents);
            initFrom.GetBoneWeights(BoneWeights);
            if (Normals.Count == 0)
            {
                Normals = null;
            }
            if (Colors.Count == 0)
            {
                Colors = null;
            }
            if (Colors32.Count == 0)
            {
                Colors32 = null;
            }
            if (UV.Count == 0)
            {
                UV = null;
            }
            if (UV2.Count == 0)
            {
                UV2 = null;
            }
            if (UV3.Count == 0)
            {
                UV3 = null;
            }
            if (UV4.Count == 0)
            {
                UV4 = null;
            }
            if (Tangents.Count == 0)
            {
                Tangents = null;
            }
            if (BoneWeights.Count == 0)
            {
                BoneWeights = null;
            }
        }

        // PORTED_RVA: 0x9593acc
        // PORTED_RVA: 0x9594360
        // PORTED_RVA: 0x9594370
        public BzGeneratedMesh GenerateMeshes(BzMeshItemData meshItemData)
        {
            List<Material> materials = MaterialsExists ? new List<Material>() : null;
            List<int[]> subMeshes = new List<int[]>(SubMeshCount);
            bool[] useMap = new bool[Vertices.Count];
            for (int subMeshIndex = 0; subMeshIndex < SubMeshCount; subMeshIndex++)
            {
                int currentSubMesh = subMeshIndex;
                BzTriangle[] subTriangles = meshItemData.triangles.Where(t => t.subMeshIndex == currentSubMesh).ToArray();
                if (subTriangles.Length == 0)
                {
                    continue;
                }
                if (materials != null)
                {
                    materials.Add(Materials[currentSubMesh]);
                }
                int[] indices = new int[subTriangles.Length * 3];
                subMeshes.Add(indices);
                for (int i = 0; i < subTriangles.Length; i++)
                {
                    BzTriangle tr = subTriangles[i];
                    indices[i * 3] = tr.i1;
                    indices[i * 3 + 1] = tr.i2;
                    indices[i * 3 + 2] = tr.i3;
                    useMap[tr.i1] = true;
                    useMap[tr.i2] = true;
                    useMap[tr.i3] = true;
                }
            }
            int[] newIndices = new int[useMap.Length];
            int newSize = 0;
            for (int i = 0; i < useMap.Length; i++)
            {
                newIndices[i] = newSize;
                if (useMap[i])
                {
                    newSize++;
                }
            }
            for (int i = 0; i < subMeshes.Count; i++)
            {
                int[] indices = subMeshes[i];
                for (int j = 0; j < indices.Length; j++)
                {
                    indices[j] = newIndices[indices[j]];
                }
            }
            Mesh mesh = new Mesh();
            if (Vertices.Count >= 65536)
            {
                mesh.indexFormat = IndexFormat.UInt32;
            }
            mesh.SetVertices(ReduceSizeByUseMap(Vertices, useMap, newSize));
            if (NormalsExists)
            {
                mesh.SetNormals(ReduceSizeByUseMap(Normals, useMap, newSize));
            }
            if (ColorsExists)
            {
                mesh.SetColors(ReduceSizeByUseMap(Colors, useMap, newSize));
            }
            if (Colors32Exists)
            {
                mesh.SetColors(ReduceSizeByUseMap(Colors32, useMap, newSize));
            }
            if (UVExists)
            {
                mesh.SetUVs(0, ReduceSizeByUseMap(UV, useMap, newSize));
            }
            if (UV2Exists)
            {
                mesh.SetUVs(1, ReduceSizeByUseMap(UV2, useMap, newSize));
            }
            if (UV3Exists)
            {
                mesh.SetUVs(2, ReduceSizeByUseMap(UV3, useMap, newSize));
            }
            if (UV4Exists)
            {
                mesh.SetUVs(3, ReduceSizeByUseMap(UV4, useMap, newSize));
            }
            if (TangentsExists)
            {
                mesh.SetTangents(ReduceSizeByUseMap(Tangents, useMap, newSize));
            }
            if (BoneWeightsExists)
            {
                mesh.boneWeights = ReduceSizeByUseMap(BoneWeights, useMap, newSize);
                mesh.bindposes = Bindposes;
            }
            mesh.subMeshCount = subMeshes.Count;
            for (int i = 0; i < subMeshes.Count; i++)
            {
                mesh.SetTriangles(subMeshes[i], i);
            }
            return new BzGeneratedMesh
            {
                mesh = mesh,
                materials = materials != null ? materials.ToArray() : null
            };
        }

        // PORTED_RVA: 0x65c7c6c
        private T[] ReduceSizeByUseMap<T>(List<T> vertices, bool[] useMap, int newSize)
        {
            T[] result = new T[newSize];
            int counter = 0;
            for (int i = 0; i < useMap.Length; i++)
            {
                if (useMap[i])
                {
                    result[counter] = vertices[i];
                    counter++;
                }
            }
            if (counter != newSize)
            {
                throw new InvalidOperationException("Wrong counter and newSize");
            }
            return result;
        }
    }
}
