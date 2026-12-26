// PORTED_CLASS: DigitalOpus.MB.Core.MB3_CopyBoneWeights
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB3_CopyBoneWeights
    {
        // PORTED_RVA: 0x8ce1d9c
        public static void CopyBoneWeightsFromSeamMeshToOtherMeshes(float radius, Mesh seamMesh, Mesh[] targetMeshes, Transform[][] newBonesForSMRs, Transform[] seamMeshBones, Transform[][] targMeshBones)
        {
            List<int> seamVerts = new List<int>();
            if (seamMesh == null)
            {
                Debug.LogError(string.Format("The SeamMesh cannot be null", string.Empty));
                return;
            }
            if (seamMesh.vertexCount == 0)
            {
                Debug.LogError("The seam mesh has no vertices. Check that the Asset Importer for the seam mesh does not have 'Optimize Mesh' checked.");
                return;
            }
            Vector3[] seamVertices = seamMesh.vertices;
            BoneWeight[] seamBoneWeights = seamMesh.boneWeights;
            Vector3[] seamNormals = seamMesh.normals;
            Vector4[] seamTangents = seamMesh.tangents;
            Vector2[] seamUVs = seamMesh.uv;
            if (seamUVs.Length != seamVertices.Length)
            {
                Debug.LogError("The seam mesh needs uvs to identify which vertices are part of the seam. Vertices with UV > .5 are part of the seam. Vertices with UV < .5 are not part of the seam.");
                return;
            }
            for (int i = 0; i < seamUVs.Length; i++)
            {
                if (seamUVs[i].x > 0.5f && seamUVs[i].y > 0.5f)
                {
                    seamVerts.Add(i);
                }
            }
            Debug.Log(string.Format("The seam mesh has {0} vertices of which {1} are seam vertices.", seamMesh.vertices.Length, seamVerts.Count));
            if (seamVerts.Count == 0)
            {
                Debug.LogError("None of the vertices in the Seam Mesh were marked as seam vertices. To mark a vertex as a seam vertex the UV must be greater than (.5,.5). Vertices with UV less than (.5,.5) are excluded.");
                return;
            }
            if (radius <= 0f)
            {
                Debug.LogError("radius must be greater than zero.");
            }
            bool anyNull = false;
            for (int i = 0; i < targetMeshes.Length; i++)
            {
                if (targetMeshes[i] == null)
                {
                    Debug.LogError(string.Format("Mesh {0} was null", i));
                    anyNull = true;
                }
            }
            if (anyNull)
            {
                return;
            }
            Dictionary<Transform, int> seamBone2Idx = new Dictionary<Transform, int>();
            int[] map_seamMeshIdx2targMeshIdx = new int[seamMeshBones.Length];
            for (int i = 0; i < seamMeshBones.Length; i++)
            {
                seamBone2Idx[seamMeshBones[i]] = i;
            }
            Dictionary<int, int> extraBones = new Dictionary<int, int>();
            for (int m = 0; m < targetMeshes.Length; m++)
            {
                Mesh targMesh = targetMeshes[m];
                if (targMesh == seamMesh)
                {
                    continue;
                }
                Vector3[] targVertices = targMesh.vertices;
                BoneWeight[] targBoneWeights = targMesh.boneWeights;
                Vector3[] targNormals = targMesh.normals;
                Vector4[] targTangents = targMesh.tangents;
                extraBones.Clear();
                for (int i = 0; i < map_seamMeshIdx2targMeshIdx.Length; i++)
                {
                    map_seamMeshIdx2targMeshIdx[i] = -1;
                }
                Transform[] targBones = targMeshBones[m];
                for (int i = 0; i < targBones.Length; i++)
                {
                    if (seamBone2Idx.ContainsKey(targBones[i]))
                    {
                        map_seamMeshIdx2targMeshIdx[seamBone2Idx[targBones[i]]] = i;
                    }
                }
                int numCopied = 0;
                for (int i = 0; i < targVertices.Length; i++)
                {
                    for (int j = 0; j < seamVerts.Count; j++)
                    {
                        int seamIdx = seamVerts[j];
                        if (Vector3.Distance(targVertices[i], seamVertices[seamIdx]) <= radius)
                        {
                            if (seamMesh == targetMeshes[m] && i != seamIdx)
                            {
                                Debug.LogError("Same mesh but different verts overlapped. radius too big " + i + "  " + seamIdx);
                            }
                            BoneWeight bw = seamBoneWeights[seamIdx];
                            RemapBoneWeightIndexes(targetMeshes[m].name, ref bw, map_seamMeshIdx2targMeshIdx, targMeshBones[m], extraBones, seamMeshBones);
                            targBoneWeights[i] = bw;
                            targVertices[i] = seamVertices[seamIdx];
                            if (targNormals.Length == targVertices.Length)
                            {
                                targNormals[i] = seamNormals[seamIdx];
                            }
                            if (targTangents.Length == targVertices.Length && seamTangents.Length == seamVertices.Length)
                            {
                                targTangents[i] = seamTangents[seamIdx];
                            }
                            numCopied++;
                        }
                    }
                }
                if (extraBones.Count > 0)
                {
                    Transform[] newBones = new Transform[targMeshBones[m].Length + extraBones.Count];
                    Matrix4x4[] newBindposes = new Matrix4x4[targMeshBones[m].Length + extraBones.Count];
                    Matrix4x4[] targBindposes = targetMeshes[m].bindposes;
                    for (int i = 0; i < targMeshBones[m].Length; i++)
                    {
                        newBindposes[i] = targBindposes[i];
                        newBones[i] = targMeshBones[m][i];
                    }
                    Matrix4x4[] seamBindposes = seamMesh.bindposes;
                    foreach (KeyValuePair<int, int> kv in extraBones)
                    {
                        newBones[kv.Value] = seamMeshBones[kv.Key];
                        newBindposes[kv.Value] = seamBindposes[kv.Key];
                    }
                    for (int i = 0; i < extraBones.Count; i++)
                    {
                        if (newBones[i] == null)
                        {
                            Debug.LogError("Should never happend. Not all target indexes were covered.");
                        }
                    }
                    newBonesForSMRs[m] = newBones;
                    targetMeshes[m].bindposes = newBindposes;
                }
                if (numCopied > 0)
                {
                    targetMeshes[m].vertices = targVertices;
                    targetMeshes[m].boneWeights = targBoneWeights;
                    targetMeshes[m].normals = targNormals;
                    targetMeshes[m].tangents = targTangents;
                }
                Debug.Log(string.Format("Copied boneweights for {1} vertices in mesh {0} that matched positions in the seam mesh.", targetMeshes[m].name, numCopied));
            }
        }

        // PORTED_RVA: 0x8ce3028
        private static void RemapBoneWeightIndexes(string nm, ref BoneWeight seamMeshBw, int[] map_seamMeshIdx2targMeshIdx, Transform[] targBones, Dictionary<int, int> extraBones, Transform[] seamBones)
        {
            int b0 = map_seamMeshIdx2targMeshIdx[seamMeshBw.boneIndex0];
            int b1 = map_seamMeshIdx2targMeshIdx[seamMeshBw.boneIndex1];
            int b2 = map_seamMeshIdx2targMeshIdx[seamMeshBw.boneIndex2];
            int b3 = map_seamMeshIdx2targMeshIdx[seamMeshBw.boneIndex3];
            if (b0 == -1)
            {
                b0 = targBones.Length + extraBones.Count;
                extraBones.Add(seamMeshBw.boneIndex0, b0);
                map_seamMeshIdx2targMeshIdx[seamMeshBw.boneIndex0] = b0;
            }
            if (b1 == -1)
            {
                b1 = targBones.Length + extraBones.Count;
                extraBones.Add(seamMeshBw.boneIndex1, b1);
                map_seamMeshIdx2targMeshIdx[seamMeshBw.boneIndex1] = b1;
            }
            if (b2 == -1)
            {
                b2 = targBones.Length + extraBones.Count;
                extraBones.Add(seamMeshBw.boneIndex2, b2);
                map_seamMeshIdx2targMeshIdx[seamMeshBw.boneIndex2] = b2;
            }
            if (b3 == -1)
            {
                b3 = targBones.Length + extraBones.Count;
                extraBones.Add(seamMeshBw.boneIndex3, b3);
                map_seamMeshIdx2targMeshIdx[seamMeshBw.boneIndex3] = b3;
            }
            seamMeshBw.boneIndex0 = b0;
            seamMeshBw.boneIndex1 = b1;
            seamMeshBw.boneIndex2 = b2;
            seamMeshBw.boneIndex3 = b3;
        }

        // PORTED_RVA: 0x8ce3328
        public MB3_CopyBoneWeights()
        {
        }
    }
}
