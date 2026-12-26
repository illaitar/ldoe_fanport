// PORTED_CLASS: DigitalOpus.MB.Core.MB3_MeshCombinerSingle
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Scripting;
using Debug = UnityEngine.Debug;

namespace DigitalOpus.MB.Core
{
    [Serializable]
    public class MB3_MeshCombinerSingle : MB3_MeshCombiner
    {
        internal class MB_MeshCombinerSingle_BlendShapeProcessor
        {
            private MB3_MeshCombinerSingle combiner;
            private MBBlendShape[] nblendShapes;
            private bool _disposed;

            // PORTED_RVA: 0x8cee354
            protected void Dispose(bool disposing)
            {
                if (_disposed)
                {
                    return;
                }
                if (disposing)
                {
                    combiner = null;
                    nblendShapes = null;
                }
                _disposed = true;
            }

            // PORTED_RVA: 0x8ce4774
            public void Dispose()
            {
                Dispose(true);
            }

            // PORTED_RVA: 0x8ce7874
            public MB_MeshCombinerSingle_BlendShapeProcessor(MB3_MeshCombinerSingle cm)
            {
                combiner = cm;
            }

            // PORTED_RVA: 0x8cee39c
            internal void ApplyBlendShapeFramesToMeshAndBuildMap(int newVertCount)
            {
                Renderer targetRenderer = combiner._targetRenderer;
                Mesh mesh = combiner._mesh;
                if (MBVersion.GetMajorVersion() < 6)
                {
                    if (MBVersion.GetMajorVersion() != 5 || MBVersion.GetMinorVersion() < 3)
                    {
                        return;
                    }
                }
                if (combiner.blendShapes.Length != nblendShapes.Length)
                {
                    combiner.blendShapes = new MBBlendShape[nblendShapes.Length];
                }
                Vector3[] deltaVertices = new Vector3[newVertCount];
                Vector3[] deltaNormals = new Vector3[newVertCount];
                Vector3[] deltaTangents = new Vector3[newVertCount];
                ((SkinnedMeshRenderer)targetRenderer).sharedMesh = null;
                MBVersion.ClearBlendShapes(mesh);
                for (int i = 0; i < nblendShapes.Length; i++)
                {
                    MBBlendShape bs = nblendShapes[i];
                    MB_DynamicGameObject dgo = combiner.instance2Combined_MapGet(bs.gameObject);
                    if (dgo != null)
                    {
                        for (int j = 0; j < bs.frames.Length; j++)
                        {
                            MBBlendShapeFrame frame = bs.frames[j];
                            int destVertIdx = dgo.vertIdx;
                            Array.Copy(frame.vertices, 0, deltaVertices, destVertIdx, frame.vertices.Length);
                            Array.Copy(frame.normals, 0, deltaNormals, destVertIdx, frame.normals.Length);
                            Array.Copy(frame.tangents, 0, deltaTangents, destVertIdx, frame.tangents.Length);
                            MBVersion.AddBlendShapeFrame(mesh, _ConvertBlendShapeNameToOutputName(bs.name) + bs.gameObjectID.ToString(), frame.frameWeight, deltaVertices, deltaNormals, deltaTangents);
                            _ZeroArray(deltaVertices, destVertIdx, frame.vertices.Length);
                            _ZeroArray(deltaNormals, destVertIdx, frame.normals.Length);
                            _ZeroArray(deltaTangents, destVertIdx, frame.tangents.Length);
                        }
                    }
                    else
                    {
                        Debug.LogError("InstanceID in blend shape that was not in instance2combinedMap");
                    }
                    combiner.blendShapes[i] = bs;
                }
                ((SkinnedMeshRenderer)targetRenderer).sharedMesh = null;
                ((SkinnedMeshRenderer)targetRenderer).sharedMesh = mesh;
                if (combiner.settings.doBlendShapes)
                {
                    MB_BlendShape2CombinedMap mapComp = targetRenderer.GetComponent<MB_BlendShape2CombinedMap>();
                    if (mapComp == null)
                    {
                        mapComp = targetRenderer.gameObject.AddComponent<MB_BlendShape2CombinedMap>();
                    }
                    SerializableSourceBlendShape2Combined map = mapComp.GetMap();
                    _BuildSrcShape2CombinedMap(combiner, map, nblendShapes);
                }
            }

            // PORTED_RVA: 0x8ceecac
            public void AllocateBlendShapeArrayIfNecessary(int nBlendShapeSize)
            {
                if (combiner.settings.doBlendShapes)
                {
                    nblendShapes = new MBBlendShape[nBlendShapeSize];
                }
            }

            // PORTED_RVA: 0x8ceed9c
            public void AssignNewBlendShapesToCombinerIfNecessary()
            {
                if (combiner.settings.doBlendShapes)
                {
                    combiner.blendShapes = nblendShapes;
                }
            }

            // PORTED_RVA: 0x8ceee70
            public void CopyBlendShapesInCurrentMeshIfNecessary(ref int targBlendShapeIdx, MB_DynamicGameObject dgo)
            {
                if (combiner.settings.doBlendShapes)
                {
                    Array.Copy(combiner.blendShapes, dgo.blendShapeIdx, nblendShapes, targBlendShapeIdx, dgo.numBlendShapes);
                    dgo.blendShapeIdx = targBlendShapeIdx;
                    targBlendShapeIdx += dgo.numBlendShapes;
                }
            }

            // PORTED_RVA: 0x8ceef70
            public void CopyBlendShapesForNewMeshIfNecessary(ref int targBlendShapeIdx, MB_DynamicGameObject dgo, Mesh mesh, IMeshChannelsCacheTaggingInterface meshChannelCache)
            {
                if (combiner.settings.doBlendShapes)
                {
                    MBBlendShape[] shapes = meshChannelCache.GetBlendShapes(mesh, dgo.instanceID, dgo.gameObject);
                    shapes.CopyTo(nblendShapes, targBlendShapeIdx);
                    dgo.blendShapeIdx = targBlendShapeIdx;
                    targBlendShapeIdx += shapes.Length;
                }
            }

            // PORTED_RVA: 0x8cee924
            private static string _ConvertBlendShapeNameToOutputName(string bs)
            {
                string[] parts = bs.Split('.');
                return parts[parts.Length - 1];
            }

            // PORTED_RVA: 0x8cef108
            internal void ApplyBlendShapeFramesToMeshAndBuildMap_MergeBlendShapesWithTheSameName(int newVertCount)
            {
                Renderer targetRenderer = combiner._targetRenderer;
                Mesh mesh = combiner._mesh;
                if (MBVersion.GetMajorVersion() < 6)
                {
                    if (MBVersion.GetMajorVersion() != 5 || MBVersion.GetMinorVersion() < 3)
                    {
                        return;
                    }
                }
                Vector3[] deltaVertices = new Vector3[newVertCount];
                Vector3[] deltaNormals = new Vector3[newVertCount];
                Vector3[] deltaTangents = new Vector3[newVertCount];
                MBVersion.ClearBlendShapes(mesh);
                Dictionary<string, List<MBBlendShape>> bsName2List = new Dictionary<string, List<MBBlendShape>>();
                bool failed = false;
                for (int i = 0; i < nblendShapes.Length; i++)
                {
                    MBBlendShape bs = nblendShapes[i];
                    string outName = _ConvertBlendShapeNameToOutputName(bs.name);
                    List<MBBlendShape> list;
                    if (!bsName2List.TryGetValue(outName, out list))
                    {
                        list = new List<MBBlendShape>();
                        bsName2List.Add(outName, list);
                    }
                    list.Add(bs);
                    if (list.Count > 1 && list[0].frames.Length != bs.frames.Length)
                    {
                        Debug.LogError("BlendShapes with the same name must have the same number of frames.");
                        failed = true;
                    }
                }
                if (failed)
                {
                    return;
                }
                if (combiner.blendShapes.Length != nblendShapes.Length)
                {
                    combiner.blendShapes = new MBBlendShape[bsName2List.Keys.Count];
                }
                int shapeIdx = 0;
                foreach (string key in bsName2List.Keys)
                {
                    List<MBBlendShape> list = bsName2List[key];
                    MBBlendShape first = list[0];
                    int numFrames = first.frames.Length;
                    string s = "";
                    for (int frameIdx = 0; frameIdx < numFrames; frameIdx++)
                    {
                        float frameWeight = first.frames[frameIdx].frameWeight;
                        for (int j = 0; j < list.Count; j++)
                        {
                            MBBlendShape bs = list[j];
                            MB_DynamicGameObject dgo = combiner.instance2Combined_MapGet(bs.gameObject);
                            int destVertIdx = dgo.vertIdx;
                            MBBlendShapeFrame frame = bs.frames[frameIdx];
                            Array.Copy(frame.vertices, 0, deltaVertices, destVertIdx, frame.vertices.Length);
                            Array.Copy(frame.normals, 0, deltaNormals, destVertIdx, frame.normals.Length);
                            Array.Copy(frame.tangents, 0, deltaTangents, destVertIdx, frame.tangents.Length);
                            if (frameIdx == 0)
                            {
                                s = s + bs.gameObject.name + " " + destVertIdx + ":" + (destVertIdx + frame.vertices.Length) + ", ";
                            }
                        }
                        MBVersion.AddBlendShapeFrame(mesh, key, frameWeight, deltaVertices, deltaNormals, deltaTangents);
                        _ZeroArray(deltaVertices, 0, deltaVertices.Length);
                        _ZeroArray(deltaNormals, 0, deltaNormals.Length);
                        _ZeroArray(deltaTangents, 0, deltaTangents.Length);
                    }
                    combiner.blendShapes[shapeIdx] = first;
                    shapeIdx++;
                }
                ((SkinnedMeshRenderer)targetRenderer).sharedMesh = null;
                ((SkinnedMeshRenderer)targetRenderer).sharedMesh = mesh;
                if (combiner.settings.doBlendShapes)
                {
                    MB_BlendShape2CombinedMap mapComp = targetRenderer.GetComponent<MB_BlendShape2CombinedMap>();
                    if (mapComp == null)
                    {
                        mapComp = targetRenderer.gameObject.AddComponent<MB_BlendShape2CombinedMap>();
                    }
                    SerializableSourceBlendShape2Combined map = mapComp.GetMap();
                    _BuildSrcShape2CombinedMap(combiner, map, combiner.blendShapes);
                }
            }

            // PORTED_RVA: 0x8ceea14
            private static void _BuildSrcShape2CombinedMap(MB3_MeshCombinerSingle combiner, SerializableSourceBlendShape2Combined map, MBBlendShape[] bs)
            {
                MBBlendShape[] blendShapes = combiner.blendShapes;
                Renderer targetRenderer = combiner._targetRenderer;
                if (combiner._mesh != null && combiner._mesh.blendShapeCount != combiner.blendShapes.Length)
                {
                    Debug.LogError("Blend shapes in combiner did not match blend shapes in mesh. Map will probably be invalid.");
                }
                GameObject[] srcGameObjs = new GameObject[bs.Length];
                int[] srcBlendShapeIdxs = new int[bs.Length];
                GameObject[] targGameObjs = new GameObject[bs.Length];
                int[] targBlendShapeIdxs = new int[bs.Length];
                for (int i = 0; i < blendShapes.Length; i++)
                {
                    srcGameObjs[i] = blendShapes[i].gameObject;
                    srcBlendShapeIdxs[i] = blendShapes[i].indexInSource;
                    targGameObjs[i] = targetRenderer.gameObject;
                    targBlendShapeIdxs[i] = i;
                }
                map.SetBuffers(srcGameObjs, srcBlendShapeIdxs, targGameObjs, targBlendShapeIdxs);
            }

            // PORTED_RVA: 0x8cee968
            private static void _ZeroArray(Vector3[] arr, int idx, int length)
            {
                int end = idx + length;
                for (int i = idx; i < end; i++)
                {
                    arr[i] = Vector3.zero;
                }
            }
        }

        public class MB_MeshCombinerSingle_BoneProcessor : MB_IMeshCombinerSingle_BoneProcessor, IDisposable
        {
            private MB3_MeshCombinerSingle combiner;
            private List<MB_DynamicGameObject>[] boneIdx2dgoMap;
            private HashSet<int> boneIdxsToDelete = new HashSet<int>();
            private HashSet<BoneAndBindpose> bonesToAdd = new HashSet<BoneAndBindpose>();
            private Dictionary<BoneAndBindpose, int> boneAndBindPose2idx = new Dictionary<BoneAndBindpose, int>();
            private Transform[] oldBonesPreviousBake;
            private Matrix4x4[] oldBindPosesPreviousBake;
            private Transform[] nbones;
            private Matrix4x4[] nbindPoses;
            private BoneWeight[] nboneWeights;
            private BoneWeight[] boneWeights = new BoneWeight[0];
            private int _newBonesStartAtIdx;
            private bool _disposed;
            private bool _didSetup;

            // PORTED_RVA: 0x8cefd0c
            protected void Dispose(bool disposing)
            {
                if (_disposed)
                {
                    return;
                }
                if (disposing)
                {
                    combiner = null;
                    boneIdx2dgoMap = null;
                    boneIdxsToDelete = null;
                    bonesToAdd = null;
                    boneAndBindPose2idx = null;
                    boneWeights = null;
                }
                _disposed = true;
            }

            // PORTED_RVA: 0x8cefd94
            public void Dispose()
            {
                Dispose(true);
            }

            // PORTED_RVA: 0x8cefd9c
            public int GetNewBonesSize()
            {
                if (nbones == null)
                {
                    return 0;
                }
                return nbones.Length;
            }

            // PORTED_RVA: 0x8ced348
            public MB_MeshCombinerSingle_BoneProcessor(MB3_MeshCombinerSingle cm)
            {
                combiner = cm;
                oldBonesPreviousBake = combiner.bones;
                oldBindPosesPreviousBake = combiner.bindPoses;
            }

            // PORTED_RVA: 0x8cefdb4
            public HashSet<BoneAndBindpose> GetBonesToAdd()
            {
                return bonesToAdd;
            }

            // PORTED_RVA: 0x8cefdbc
            public int GetNumBonesToDelete()
            {
                return boneIdxsToDelete.Count;
            }

            // PORTED_RVA: 0x8cefe04
            public void BuildBoneIdx2DGOMapIfNecessary(int[] _goToDelete)
            {
                _didSetup = false;
                if (combiner.settings.renderType != MB_RenderType.skinnedMeshRenderer)
                {
                    return;
                }
                if (_goToDelete != null && _goToDelete.Length != 0)
                {
                    boneIdx2dgoMap = _buildBoneIdx2dgoMap();
                }
                for (int i = 0; i < oldBonesPreviousBake.Length; i++)
                {
                    boneAndBindPose2idx.Add(new BoneAndBindpose(oldBonesPreviousBake[i], oldBindPosesPreviousBake[i]), i);
                }
                _didSetup = true;
            }

            // PORTED_RVA: 0x8cf0218
            public void RemoveBonesForDgosWeAreDeleting(MB_DynamicGameObject dgo)
            {
                for (int i = 0; i < dgo.indexesOfBonesUsed.Length; i++)
                {
                    int boneIdx = dgo.indexesOfBonesUsed[i];
                    List<MB_DynamicGameObject> dgosUsingBone = boneIdx2dgoMap[boneIdx];
                    if (dgosUsingBone.Contains(dgo))
                    {
                        dgosUsingBone.Remove(dgo);
                        if (dgosUsingBone.Count == 0)
                        {
                            boneIdxsToDelete.Add(boneIdx);
                        }
                    }
                }
            }

            // PORTED_RVA: 0x8cf0344
            public void AllocateAndSetupSMRDataStructures(List<MB_DynamicGameObject> toAddDGOs, List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, int newVertSize, IVertexAndTriangleProcessor vertexAndTriangleProcessor)
            {
                if (combiner.settings.renderType != MB_RenderType.skinnedMeshRenderer)
                {
                    return;
                }
                _CollectSkinningDataForDGOsInCombinedMesh(toAddDGOs);
                int newBonesLength = GetNewBonesLength();
                nbones = new Transform[newBonesLength];
                nbindPoses = new Matrix4x4[newBonesLength];
                nboneWeights = new BoneWeight[newVertSize];
                _newBonesStartAtIdx = oldBindPosesPreviousBake.Length - GetNumBonesToDelete();
                boneWeights = combiner._mesh.boneWeights;
            }

            // PORTED_RVA: 0x8cf076c
            public void UpdateGameObjects_ReadBoneWeightInfoFromCombinedMesh()
            {
                if (combiner.settings.renderType != MB_RenderType.skinnedMeshRenderer)
                {
                    return;
                }
                boneWeights = combiner._mesh.boneWeights;
                if (combiner.mbDynamicObjectsInCombinedMesh.Count <= 0)
                {
                    return;
                }
                if (combiner.mbDynamicObjectsInCombinedMesh[0].indexesOfBonesUsed.Length != 0)
                {
                    return;
                }
                if (combiner.settings.renderType != MB_RenderType.skinnedMeshRenderer)
                {
                    return;
                }
                if (boneWeights == null || boneWeights.Length == 0)
                {
                    return;
                }
                for (int i = 0; i < combiner.mbDynamicObjectsInCombinedMesh.Count; i++)
                {
                    MB_DynamicGameObject dgo = combiner.mbDynamicObjectsInCombinedMesh[i];
                    HashSet<int> usedBones = new HashSet<int>();
                    for (int j = dgo.vertIdx; j < dgo.vertIdx + dgo.numVerts; j++)
                    {
                        if (boneWeights[j].weight0 > 0f)
                        {
                            usedBones.Add(boneWeights[j].boneIndex0);
                        }
                        if (boneWeights[j].weight1 > 0f)
                        {
                            usedBones.Add(boneWeights[j].boneIndex1);
                        }
                        if (boneWeights[j].weight2 > 0f)
                        {
                            usedBones.Add(boneWeights[j].boneIndex2);
                        }
                        if (boneWeights[j].weight3 > 0f)
                        {
                            usedBones.Add(boneWeights[j].boneIndex3);
                        }
                    }
                    dgo.indexesOfBonesUsed = new int[usedBones.Count];
                    usedBones.CopyTo(dgo.indexesOfBonesUsed);
                }
                if (combiner.LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    Debug.Log("Baker used old systems that duplicated bones. Upgrading to new system by building indexesOfBonesUsed");
                }
            }

            // PORTED_RVA: 0x8cf0664
            public int GetNewBonesLength()
            {
                if (combiner.settings.renderType == MB_RenderType.skinnedMeshRenderer)
                {
                    return oldBindPosesPreviousBake.Length + bonesToAdd.Count - boneIdxsToDelete.Count;
                }
                return 0;
            }

            // PORTED_RVA: 0x8cf0510
            internal void _CollectSkinningDataForDGOsInCombinedMesh(List<MB_DynamicGameObject> objsToAdd)
            {
                for (int i = 0; i < objsToAdd.Count; i++)
                {
                    MB_DynamicGameObject dgo = objsToAdd[i];
                    Renderer r = MB_Utility.GetRenderer(dgo.gameObject);
                    CollectBonesToAddForDGO(dgo, r, combiner.settings.smrNoExtraBonesWhenCombiningMeshRenderers);
                }
            }

            // PORTED_RVA: 0x8cf0c74
            public bool CollectBonesToAddForDGO(MB_DynamicGameObject dgo, Renderer r, bool noExtraBonesForMeshRenderers)
            {
                MeshChannelsCache meshChannelsCache = (MeshChannelsCache)combiner._meshChannelsCache;
                List<Matrix4x4> dgoBindPoses = dgo._tmpSMR_CachedBindposes = meshChannelsCache.GetBindposes(r, out dgo.isSkinnedMeshWithBones);
                dgo._tmpSMR_CachedBoneWeights = meshChannelsCache.GetBoneWeights(r, dgo.numVerts, dgo.isSkinnedMeshWithBones);
                Transform[] dgoBones = dgo._tmpSMR_CachedBones = combiner._getBones(r, dgo.isSkinnedMeshWithBones);
                bool noNullBones = true;
                for (int i = 0; i < dgoBones.Length; i++)
                {
                    if (dgoBones[i] == null)
                    {
                        Debug.LogError("Source mesh r had a 'null' bone. Bones must not be null: " + r);
                        noNullBones = false;
                    }
                }
                if (!noNullBones)
                {
                    return false;
                }
                if (noExtraBonesForMeshRenderers && MB_Utility.GetRenderer(dgo.gameObject) is MeshRenderer)
                {
                    bool found = false;
                    Transform parentBone = null;
                    Matrix4x4 parentBindPose = default(Matrix4x4);
                    Transform parent = dgo.gameObject.transform.parent;
                    while (parent != null)
                    {
                        foreach (BoneAndBindpose bb in boneAndBindPose2idx.Keys)
                        {
                            if (bb.bone == parent)
                            {
                                parentBone = bb.bone;
                                parentBindPose = bb.bindPose;
                                found = true;
                                break;
                            }
                        }
                        foreach (BoneAndBindpose bb in bonesToAdd)
                        {
                            if (bb.bone == parent)
                            {
                                parentBone = bb.bone;
                                parentBindPose = bb.bindPose;
                                found = true;
                                break;
                            }
                        }
                        if (found)
                        {
                            dgoBones[0] = parentBone;
                            dgoBindPoses[0] = parentBindPose;
                            break;
                        }
                        parent = parent.parent;
                    }
                }
                int[] dgoBoneIdxs = new int[dgoBones.Length];
                for (int j = 0; j < dgoBoneIdxs.Length; j++)
                {
                    dgoBoneIdxs[j] = j;
                }
                for (int k = 0; k < dgoBones.Length; k++)
                {
                    bool boneAlreadyExists = false;
                    BoneAndBindpose bb = new BoneAndBindpose(dgoBones[dgoBoneIdxs[k]], dgoBindPoses[dgoBoneIdxs[k]]);
                    int boneIdx;
                    if (boneAndBindPose2idx.TryGetValue(bb, out boneIdx) && dgoBones[dgoBoneIdxs[k]] == oldBonesPreviousBake[boneIdx] && !boneIdxsToDelete.Contains(boneIdx) && dgoBindPoses[dgoBoneIdxs[k]] == oldBindPosesPreviousBake[boneIdx])
                    {
                        boneAlreadyExists = true;
                    }
                    if (!boneAlreadyExists && !bonesToAdd.Contains(bb))
                    {
                        bonesToAdd.Add(bb);
                    }
                }
                dgo._tmpSMR_srcMeshBoneIdx2masterListBoneIdx = dgoBoneIdxs;
                return true;
            }

            // PORTED_RVA: 0x8ceffd4
            private List<MB_DynamicGameObject>[] _buildBoneIdx2dgoMap()
            {
                List<MB_DynamicGameObject>[] map = new List<MB_DynamicGameObject>[oldBonesPreviousBake.Length];
                for (int i = 0; i < map.Length; i++)
                {
                    map[i] = new List<MB_DynamicGameObject>();
                }
                for (int j = 0; j < combiner.mbDynamicObjectsInCombinedMesh.Count; j++)
                {
                    MB_DynamicGameObject dgo = combiner.mbDynamicObjectsInCombinedMesh[j];
                    for (int k = 0; k < dgo.indexesOfBonesUsed.Length; k++)
                    {
                        map[dgo.indexesOfBonesUsed[k]].Add(dgo);
                    }
                }
                return map;
            }

            // PORTED_RVA: 0x8cf1688
            public void CopyBonesWeAreKeepingToNewBonesArrayAndAdjustBWIndexes(int totalDeleteVerts)
            {
                if (boneIdxsToDelete.Count > 0)
                {
                    int[] boneIdxsToDel = new int[boneIdxsToDelete.Count];
                    boneIdxsToDelete.CopyTo(boneIdxsToDel);
                    Array.Sort(boneIdxsToDel);
                    int[] oldBones2newBonesMap = new int[oldBonesPreviousBake.Length];
                    int newIdx = 0;
                    int delIdx = 0;
                    for (int i = 0; i < oldBonesPreviousBake.Length; i++)
                    {
                        if (delIdx < boneIdxsToDel.Length && boneIdxsToDel[delIdx] == i)
                        {
                            delIdx++;
                            oldBones2newBonesMap[i] = -1;
                        }
                        else
                        {
                            oldBones2newBonesMap[i] = newIdx;
                            nbones[newIdx] = oldBonesPreviousBake[i];
                            nbindPoses[newIdx] = oldBindPosesPreviousBake[i];
                            newIdx++;
                        }
                    }
                    int numVertsToKeep = boneWeights.Length - totalDeleteVerts;
                    for (int j = 0; j < numVertsToKeep; j++)
                    {
                        BoneWeight bw = nboneWeights[j];
                        bw.boneIndex0 = oldBones2newBonesMap[bw.boneIndex0];
                        bw.boneIndex1 = oldBones2newBonesMap[bw.boneIndex1];
                        bw.boneIndex2 = oldBones2newBonesMap[bw.boneIndex2];
                        bw.boneIndex3 = oldBones2newBonesMap[bw.boneIndex3];
                        nboneWeights[j] = bw;
                    }
                    for (int k = 0; k < combiner.mbDynamicObjectsInCombinedMesh.Count; k++)
                    {
                        MB_DynamicGameObject dgo = combiner.mbDynamicObjectsInCombinedMesh[k];
                        for (int m = 0; m < dgo.indexesOfBonesUsed.Length; m++)
                        {
                            dgo.indexesOfBonesUsed[m] = oldBones2newBonesMap[dgo.indexesOfBonesUsed[m]];
                        }
                    }
                }
                else
                {
                    Array.Copy(oldBonesPreviousBake, nbones, oldBonesPreviousBake.Length);
                    Array.Copy(oldBindPosesPreviousBake, nbindPoses, oldBindPosesPreviousBake.Length);
                }
            }

            // PORTED_RVA: 0x8cf1af0
            public void InsertNewBonesIntoBonesArray()
            {
                if (combiner.settings.renderType != MB_RenderType.skinnedMeshRenderer)
                {
                    return;
                }
                boneWeights = nboneWeights;
                combiner.bindPoses = nbindPoses;
                combiner.bones = nbones;
                int idx = 0;
                foreach (BoneAndBindpose bb in bonesToAdd)
                {
                    nbones[_newBonesStartAtIdx + idx] = bb.bone;
                    nbindPoses[_newBonesStartAtIdx + idx] = bb.bindPose;
                    idx++;
                }
            }

            // PORTED_RVA: 0x8cf1de8
            public void AddBonesToNewBonesArrayAndAdjustBWIndexes1(MB_DynamicGameObject dgo, int vertsIdx)
            {
                Transform[] dgoBones = dgo._tmpSMR_CachedBones;
                List<Matrix4x4> dgoBindPoses = dgo._tmpSMR_CachedBindposes;
                BoneWeight[] dgoBoneWeights = dgo._tmpSMR_CachedBoneWeights;
                int[] src2master = new int[dgoBones.Length];
                for (int i = 0; i < dgo._tmpSMR_srcMeshBoneIdx2masterListBoneIdx.Length; i++)
                {
                    for (int j = 0; j < nbones.Length; j++)
                    {
                        if (dgoBones[i] == nbones[j] && dgoBindPoses[i] == nbindPoses[j])
                        {
                            src2master[i] = j;
                            break;
                        }
                    }
                }
                for (int k = 0; k < dgoBoneWeights.Length; k++)
                {
                    int destIdx = vertsIdx + k;
                    nboneWeights[destIdx].boneIndex0 = src2master[dgoBoneWeights[k].boneIndex0];
                    nboneWeights[destIdx].boneIndex1 = src2master[dgoBoneWeights[k].boneIndex1];
                    nboneWeights[destIdx].boneIndex2 = src2master[dgoBoneWeights[k].boneIndex2];
                    nboneWeights[destIdx].boneIndex3 = src2master[dgoBoneWeights[k].boneIndex3];
                    nboneWeights[destIdx].weight0 = dgoBoneWeights[k].weight0;
                    nboneWeights[destIdx].weight1 = dgoBoneWeights[k].weight1;
                    nboneWeights[destIdx].weight2 = dgoBoneWeights[k].weight2;
                    nboneWeights[destIdx].weight3 = dgoBoneWeights[k].weight3;
                }
                for (int m = 0; m < dgo._tmpSMR_srcMeshBoneIdx2masterListBoneIdx.Length; m++)
                {
                    dgo._tmpSMR_srcMeshBoneIdx2masterListBoneIdx[m] = src2master[dgo._tmpSMR_srcMeshBoneIdx2masterListBoneIdx[m]];
                }
                dgo.indexesOfBonesUsed = dgo._tmpSMR_srcMeshBoneIdx2masterListBoneIdx;
                dgo._tmpSMR_srcMeshBoneIdx2masterListBoneIdx = null;
                dgo._tmpSMR_CachedBones = null;
                dgo._tmpSMR_CachedBindposes = null;
                dgo._tmpSMR_CachedBoneWeights = null;
            }

            // PORTED_RVA: 0x8cf23c0
            public void UpdateGameObjects_UpdateBWIndexes(MB_DynamicGameObject dgo)
            {
                Transform[] dgoBones = MBVersion.GetBones(dgo._renderer, dgo.isSkinnedMeshWithBones);
                BoneWeight[] dgoBoneWeights = ((MeshChannelsCache)combiner._meshChannelsCache).GetBoneWeights(dgo._renderer, dgo.numVerts, dgo.isSkinnedMeshWithBones);
                int startVertIdx = dgo.vertIdx;
                for (int i = 0; i < dgoBoneWeights.Length; i++)
                {
                    if (dgoBones[dgoBoneWeights[i].boneIndex0] != oldBonesPreviousBake[boneWeights[startVertIdx + i].boneIndex0])
                    {
                        Debug.LogError("Detected that some of the boneweights reference different bones than when initial added. Boneweights must reference the same bones " + dgo.name);
                        return;
                    }
                    boneWeights[startVertIdx + i].weight0 = dgoBoneWeights[i].weight0;
                    boneWeights[startVertIdx + i].weight1 = dgoBoneWeights[i].weight1;
                    boneWeights[startVertIdx + i].weight2 = dgoBoneWeights[i].weight2;
                    boneWeights[startVertIdx + i].weight3 = dgoBoneWeights[i].weight3;
                }
            }

            // PORTED_RVA: 0x8cf26e8
            public void CopyVertsNormsTansToBuffers(MB_DynamicGameObject dgo, MB_IMeshBakerSettings settings, int vertsIdx, NativeSlice<Vector3> nnorms, NativeSlice<Vector4> ntangs, NativeSlice<Vector3> nverts, NativeSlice<Vector3> normals, NativeSlice<Vector4> tangents, NativeSlice<Vector3> verts)
            {
                Debug.LogError("The simple bone processor doesn't use this.");
            }

            // PORTED_RVA: 0x8cf2750
            public void CopyVertsNormsTansToBuffers(MB_DynamicGameObject dgo, MB_IMeshBakerSettings settings, int vertsIdx, Vector3[] nnorms, Vector4[] ntangs, Vector3[] nverts, Vector3[] normals, Vector4[] tangents, Vector3[] verts)
            {
                if (dgo._renderer is MeshRenderer && settings.smrNoExtraBonesWhenCombiningMeshRenderers && dgo._tmpSMR_CachedBones[0] != dgo.gameObject.transform)
                {
                    Matrix4x4 l2w = dgo._tmpSMR_CachedBindposes[0].inverse * dgo._tmpSMR_CachedBones[0].worldToLocalMatrix * dgo.gameObject.transform.localToWorldMatrix;
                    Matrix4x4 l2wNoTrans = l2w;
                    l2wNoTrans[0, 3] = 0f;
                    l2wNoTrans[1, 3] = 0f;
                    l2wNoTrans[2, 3] = 0f;
                    Matrix4x4 normMat = l2wNoTrans.inverse.transpose;
                    for (int i = 0; i < dgo._mesh.vertexCount; i++)
                    {
                        int destIdx = vertsIdx + i;
                        if (verts != null)
                        {
                            verts[destIdx] = l2w.MultiplyPoint3x4(nverts[i]);
                        }
                        if (nnorms != null && settings.doNorm)
                        {
                            normals[destIdx] = normMat.MultiplyPoint3x4(nnorms[i]).normalized;
                        }
                        if (ntangs != null && settings.doTan)
                        {
                            float w = ntangs[i].w;
                            tangents[destIdx] = normMat.MultiplyPoint3x4(ntangs[i]).normalized;
                            tangents[destIdx].w = w;
                        }
                    }
                    return;
                }
                if (nnorms != null && settings.doNorm)
                {
                    nnorms.CopyTo(normals, vertsIdx);
                }
                if (ntangs != null && settings.doTan)
                {
                    ntangs.CopyTo(tangents, vertsIdx);
                }
                if (verts != null)
                {
                    nverts.CopyTo(verts, vertsIdx);
                }
            }

            // PORTED_RVA: 0x8cf3070
            public void DisposeOfTemporarySMRData()
            {
                if (boneIdxsToDelete != null)
                {
                    boneIdxsToDelete.Clear();
                }
                if (boneAndBindPose2idx != null)
                {
                    boneAndBindPose2idx.Clear();
                }
                boneIdxsToDelete = null;
                boneAndBindPose2idx = null;
                boneIdx2dgoMap = null;
            }

            // PORTED_RVA: 0x8cf3118
            public void CopyBoneWeightsFromMeshForDGOsInCombined(MB_DynamicGameObject dgo, int targVidx)
            {
                Array.Copy(boneWeights, dgo.vertIdx, nboneWeights, targVidx, dgo.numVerts);
            }

            // PORTED_RVA: 0x8cf3144
            public void ApplySMRdataToMeshToBuffer()
            {
            }

            // PORTED_RVA: 0x8cf3148
            public void ApplySMRdataToMesh(MB3_MeshCombinerSingle combiner, Mesh mesh)
            {
                mesh.bindposes = combiner.bindPoses;
                mesh.boneWeights = boneWeights;
            }

            // PORTED_RVA: 0x8cf318c
            public bool GetCachedSMRMeshData(MB_DynamicGameObject dgo)
            {
                return true;
            }

            // PORTED_RVA: 0x8cf3194
            public bool DB_CheckIntegrity()
            {
                if (combiner.settings.renderType != MB_RenderType.skinnedMeshRenderer)
                {
                    return true;
                }
                for (int i = 0; i < combiner.mbDynamicObjectsInCombinedMesh.Count; i++)
                {
                    MB_DynamicGameObject dgo = combiner.mbDynamicObjectsInCombinedMesh[i];
                    HashSet<int> bwBoneIdxs = new HashSet<int>();
                    HashSet<int> dgoBoneIdxs = new HashSet<int>();
                    for (int j = dgo.vertIdx; j < dgo.vertIdx + dgo.numVerts; j++)
                    {
                        bwBoneIdxs.Add(boneWeights[j].boneIndex0);
                        bwBoneIdxs.Add(boneWeights[j].boneIndex1);
                        bwBoneIdxs.Add(boneWeights[j].boneIndex2);
                        bwBoneIdxs.Add(boneWeights[j].boneIndex3);
                    }
                    for (int j = 0; j < dgo.indexesOfBonesUsed.Length; j++)
                    {
                        dgoBoneIdxs.Add(dgo.indexesOfBonesUsed[j]);
                    }
                    dgoBoneIdxs.ExceptWith(bwBoneIdxs);
                    if (dgoBoneIdxs.Count > 0)
                    {
                        Debug.LogError("The bone indexes were not the same. " + bwBoneIdxs.Count + " " + dgoBoneIdxs.Count);
                    }
                    for (int j = 0; j < dgo.indexesOfBonesUsed.Length; j++)
                    {
                        if (j > oldBonesPreviousBake.Length)
                        {
                            Debug.LogError("Bone index was out of bounds.");
                        }
                    }
                    if (dgo.indexesOfBonesUsed.Length < 1)
                    {
                        Debug.Log("DGO had no bones");
                    }
                }
                return true;
            }
        }

        public class MB_MeshCombinerSingle_BoneProcessorNewAPI : MB_IMeshCombinerSingle_BoneProcessor, IDisposable
        {
            private MB2_LogLevel LOG_LEVEL;
            private bool _initialized;
            private bool _disposed;
            private MB3_MeshCombinerSingle combiner;
            private HashSet<BoneAndBindpose> bonesToAddAndInCombined = new HashSet<BoneAndBindpose>();
            private List<BoneAndBindpose> masterList = new List<BoneAndBindpose>();
            private Matrix4x4[] nBindPoses;
            private Transform[] nbones;
            private int boneWeightSize;
            private int targBoneWeightIdx;
            private Dictionary<MB_DynamicGameObject, int> dgo2firstIdxInBoneWeightsArray = new Dictionary<MB_DynamicGameObject, int>();
            private NativeArray<byte> bonesPerVertex_nvarr;
            private NativeArray<BoneWeight1> boneWeight1s_nvarr;

            // PORTED_RVA: 0x8ced1dc
            public MB_MeshCombinerSingle_BoneProcessorNewAPI(MB3_MeshCombinerSingle cm)
            {
                combiner = cm;
                boneWeightSize = 0;
                targBoneWeightIdx = 0;
                LOG_LEVEL = combiner.LOG_LEVEL;
            }

            // PORTED_RVA: 0x8cf3620
            public int GetNewBonesSize()
            {
                return masterList.Count;
            }

            // PORTED_RVA: 0x8cf3668
            public void BuildBoneIdx2DGOMapIfNecessary(int[] _goToDelete)
            {
                _initialized = false;
                masterList.Clear();
                if (combiner.settings.renderType != MB_RenderType.skinnedMeshRenderer)
                {
                    return;
                }
                _initialized = true;
            }

            // PORTED_RVA: 0x8cf3768
            public void RemoveBonesForDgosWeAreDeleting(MB_DynamicGameObject dgo)
            {
            }

            // PORTED_RVA: 0x8cf376c
            public bool GetCachedSMRMeshData(MB_DynamicGameObject dgo)
            {
                MeshChannelsCache_NativeArray meshChannelsCache = (MeshChannelsCache_NativeArray)combiner._meshChannelsCache;
                Renderer r = dgo._renderer;
                dgo._tmpSMR_CachedBindposes = meshChannelsCache.GetBindposes(r, out dgo.isSkinnedMeshWithBones);
                int numBindPoses = dgo._tmpSMR_CachedBindposes.Count;
                dgo._tmpSMR_CachedBoneWeightData = meshChannelsCache.GetBoneWeightData(r, numBindPoses, dgo.isSkinnedMeshWithBones);
                dgo.numBoneWeights = dgo._tmpSMR_CachedBoneWeightData.boneWeights.Length;
                Transform[] dgoBones = dgo._tmpSMR_CachedBones = combiner._getBones(r, dgo.isSkinnedMeshWithBones);
                if (dgoBones.Length > numBindPoses)
                {
                    Array.Resize(ref dgo._tmpSMR_CachedBones, numBindPoses);
                    dgoBones = dgo._tmpSMR_CachedBones;
                }
                if (dgoBones.Length < numBindPoses)
                {
                    Debug.LogWarning(dgo.name + " SkinnedMeshRenderer had fewer bones than mesh had bindposes. Mesh may not deform properly: " + dgoBones.Length + "  " + numBindPoses);
                }
                dgo._tmpSMR_CachedBoneAndBindPose = new BoneAndBindpose[dgoBones.Length];
                bool noNullBones = true;
                for (int i = 0; i < dgoBones.Length; i++)
                {
                    if (dgoBones[i] == null)
                    {
                        Debug.LogError("Source mesh r had a 'null' bone. Bones must not be null: " + r);
                        noNullBones = false;
                    }
                }
                if (combiner.settings.smrNoExtraBonesWhenCombiningMeshRenderers)
                {
                    for (int j = 0; j < dgoBones.Length; j++)
                    {
                        BoneAndBindpose bb = new BoneAndBindpose(dgoBones[j], dgo._tmpSMR_CachedBindposes[j]);
                        bonesToAddAndInCombined.Add(bb);
                    }
                }
                if (LOG_LEVEL >= MB2_LogLevel.trace)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.AppendLine("GetCachedSMRMeshData for : " + dgo.name);
                    sb.AppendLine("   _tmpSMR_CachedBindposes: " + dgo._tmpSMR_CachedBindposes.Count);
                    sb.AppendLine("   _tmpSMR_CachedBoneAndBindPose: " + dgo._tmpSMR_CachedBoneAndBindPose.Length);
                    sb.AppendLine("   _tmpSMR_CachedBones: " + dgo._tmpSMR_CachedBones.Length);
                    sb.AppendLine("   _tmpSMR_CachedBoneWeightData: " + dgo._tmpSMR_CachedBoneWeightData.boneWeights.Length);
                    Debug.Log(sb.ToString());
                }
                return noNullBones;
            }

            // PORTED_RVA: 0x8cf3efc
            public void AllocateAndSetupSMRDataStructures(List<MB_DynamicGameObject> dgosToAdd, List<MB_DynamicGameObject> dgosInCombinedMesh, int newVertSize, IVertexAndTriangleProcessor vertexAndTriangleProcessor)
            {
                if (combiner.settings.renderType != MB_RenderType.skinnedMeshRenderer)
                {
                    return;
                }
                MeshChannelsCache_NativeArray meshChannelsCache = (MeshChannelsCache_NativeArray)combiner._meshChannelsCache;
                _CollectSkinningDataForDGOsInCombinedMesh(dgosToAdd, dgosInCombinedMesh, meshChannelsCache);
                _BuildMasterBonesArray(dgosToAdd, dgosInCombinedMesh);
                _AllocateNewArraysForCombinedMesh(newVertSize, vertexAndTriangleProcessor);
            }

            // PORTED_RVA: 0x8cf5000
            public void UpdateGameObjects_ReadBoneWeightInfoFromCombinedMesh()
            {
                if (combiner.settings.renderType != MB_RenderType.skinnedMeshRenderer)
                {
                    return;
                }
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    Debug.Log("UpdateGameObjects_ReadBoneWeightInfoFromCombinedMesh");
                }
                NativeArray<BoneWeight1> allBW = combiner._mesh.GetAllBoneWeights();
                NativeArray<byte> allBPV = combiner._mesh.GetBonesPerVertex();
                boneWeight1s_nvarr = new NativeArray<BoneWeight1>(allBW, Allocator.Persistent);
                bonesPerVertex_nvarr = new NativeArray<byte>(allBPV, Allocator.Persistent);
                dgo2firstIdxInBoneWeightsArray.Clear();
                int dgoIdx = 0;
                MB_DynamicGameObject curDgo = combiner.mbDynamicObjectsInCombinedMesh[dgoIdx];
                dgo2firstIdxInBoneWeightsArray.Add(curDgo, 0);
                int vertCountInCurDgo = 0;
                int bwIdx = 0;
                for (int i = 0; i < combiner._mesh.vertexCount; i++)
                {
                    if (vertCountInCurDgo >= curDgo.numVerts)
                    {
                        dgoIdx++;
                        curDgo = combiner.mbDynamicObjectsInCombinedMesh[dgoIdx];
                        dgo2firstIdxInBoneWeightsArray.Add(curDgo, bwIdx);
                        if (dgoIdx == combiner.mbDynamicObjectsInCombinedMesh.Count - 1)
                        {
                            return;
                        }
                        vertCountInCurDgo = 0;
                    }
                    bwIdx += bonesPerVertex_nvarr[i];
                    vertCountInCurDgo++;
                }
            }

            // PORTED_RVA: 0x8cf5334
            public void CopyBoneWeightsFromMeshForDGOsInCombined(MB_DynamicGameObject dgo, int targVidx)
            {
                AddBonesToNewBonesArrayAndAdjustBWIndexes1(dgo, targVidx);
            }

            // PORTED_RVA: 0x8cf5338
            public void AddBonesToNewBonesArrayAndAdjustBWIndexes1(MB_DynamicGameObject dgo, int firstVertexIdxForThisDGO)
            {
                int[] src2master = dgo._tmpSMR_srcMeshBoneIdx2masterListBoneIdx;
                int bwIdx = 0;
                for (int v = 0; v < dgo.numVerts; v++)
                {
                    byte numBones = dgo._tmpSMR_CachedBoneWeightData.bonesPerVertex[v];
                    bonesPerVertex_nvarr[firstVertexIdxForThisDGO + v] = numBones;
                    for (int b = 0; b < numBones; b++)
                    {
                        BoneWeight1 bw = dgo._tmpSMR_CachedBoneWeightData.boneWeights[bwIdx];
                        bw.boneIndex = src2master[bw.boneIndex];
                        boneWeight1s_nvarr[targBoneWeightIdx + bwIdx] = bw;
                        bwIdx++;
                    }
                }
                for (int i = 0; i < dgo._tmpSMR_srcMeshBoneIdx2masterListBoneIdx.Length; i++)
                {
                    dgo._tmpSMR_srcMeshBoneIdx2masterListBoneIdx[i] = src2master[i];
                }
                dgo.indexesOfBonesUsed = dgo._tmpSMR_srcMeshBoneIdx2masterListBoneIdx;
                targBoneWeightIdx += dgo.numBoneWeights;
                if (LOG_LEVEL >= MB2_LogLevel.trace)
                {
                    Debug.Log("AddBonesToNewBonesArrayAndAdjustBWIndexes1  " + dgo.name + "  remapped indexes for " + dgo._tmpSMR_CachedBoneWeightData.boneWeights.Length + "  boneweigts.");
                }
                dgo._tmpSMR_srcMeshBoneIdx2masterListBoneIdx = null;
                dgo._tmpSMR_CachedBones = null;
                dgo._tmpSMR_CachedBindposes = null;
                dgo._tmpSMR_CachedBoneWeights = null;
                dgo._tmpSMR_CachedBoneAndBindPose = null;
            }

            // PORTED_RVA: 0x8cf5644
            public void CopyBonesWeAreKeepingToNewBonesArrayAndAdjustBWIndexes(int totalDeleteVerts)
            {
            }

            // PORTED_RVA: 0x8cf5648
            public void CopyVertsNormsTansToBuffers(MB_DynamicGameObject dgo, MB_IMeshBakerSettings settings, int vertsIdx, Vector3[] nnorms, Vector4[] ntangs, Vector3[] nverts, Vector3[] normals, Vector4[] tangents, Vector3[] verts)
            {
                Debug.LogError("TODO should call the non-native array version of this");
            }

            // PORTED_RVA: 0x8cf56b0
            public void CopyVertsNormsTansToBuffers(MB_DynamicGameObject dgo, MB_IMeshBakerSettings settings, int vertsIdx, NativeSlice<Vector3> nnorms, NativeSlice<Vector4> ntangs, NativeSlice<Vector3> nverts, NativeSlice<Vector3> normals, NativeSlice<Vector4> tangents, NativeSlice<Vector3> verts)
            {
                if (dgo._renderer is MeshRenderer && settings.smrNoExtraBonesWhenCombiningMeshRenderers && dgo._tmpSMR_CachedBones[0] != dgo.gameObject.transform)
                {
                    Matrix4x4 l2w = dgo._tmpSMR_CachedBindposes[0].inverse * dgo._tmpSMR_CachedBones[0].worldToLocalMatrix * dgo.gameObject.transform.localToWorldMatrix;
                    Matrix4x4 l2wNoTrans = l2w;
                    l2wNoTrans[0, 3] = 0f;
                    l2wNoTrans[1, 3] = 0f;
                    l2wNoTrans[2, 3] = 0f;
                    Matrix4x4 normMat = l2wNoTrans.inverse.transpose;
                    for (int i = 0; i < dgo._mesh.vertexCount; i++)
                    {
                        int destIdx = vertsIdx + i;
                        verts[destIdx] = l2w.MultiplyPoint3x4(nverts[i]);
                        if (settings.doNorm)
                        {
                            normals[destIdx] = normMat.MultiplyPoint3x4(nnorms[i]).normalized;
                        }
                        if (settings.doTan)
                        {
                            float w = ntangs[i].w;
                            Vector4 t = normMat.MultiplyPoint3x4(ntangs[i]).normalized;
                            t.w = w;
                            tangents[destIdx] = t;
                        }
                    }
                    return;
                }
                if (settings.doNorm)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopyTo(nnorms, normals, vertsIdx);
                }
                if (settings.doTan)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopyTo(ntangs, tangents, vertsIdx);
                }
                MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopyTo(nverts, verts, vertsIdx);
            }

            // PORTED_RVA: 0x8cf60b0
            public void InsertNewBonesIntoBonesArray()
            {
                if (combiner.settings.renderType == MB_RenderType.skinnedMeshRenderer)
                {
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        Debug.Log("InsertNewBonesIntoBonesArray ");
                    }
                    combiner.bindPoses = nBindPoses;
                    combiner.bones = nbones;
                }
                else
                {
                    if (combiner.bindPoses == null || combiner.bindPoses.Length != 0)
                    {
                        combiner.bindPoses = new Matrix4x4[0];
                    }
                    if (combiner.bones == null || combiner.bones.Length != 0)
                    {
                        combiner.bones = new Transform[0];
                    }
                }
            }

            // PORTED_RVA: 0x8cf6284
            public void ApplySMRdataToMeshToBuffer()
            {
                if (LOG_LEVEL >= MB2_LogLevel.trace)
                {
                    Debug.Log("ApplySMRdataToMeshToBuffer ");
                }
            }

            // PORTED_RVA: 0x8cf6308
            public void ApplySMRdataToMesh(MB3_MeshCombinerSingle combiner, Mesh mesh)
            {
                mesh.bindposes = nBindPoses;
                mesh.SetBoneWeights(bonesPerVertex_nvarr, boneWeight1s_nvarr);
                nBindPoses = null;
                nbones = null;
                bonesPerVertex_nvarr.Dispose();
                boneWeight1s_nvarr.Dispose();
            }

            // PORTED_RVA: 0x8cf63e4
            public void UpdateGameObjects_UpdateBWIndexes(MB_DynamicGameObject dgo)
            {
                NativeArray<BoneWeight1> srcBW = dgo._tmpSMR_CachedBoneWeightData.boneWeights;
                int destIdx = dgo2firstIdxInBoneWeightsArray[dgo];
                for (int i = 0; i < srcBW.Length; i++)
                {
                    BoneWeight1 bw = srcBW[i];
                    bw.boneIndex = dgo.indexesOfBonesUsed[bw.boneIndex];
                    boneWeight1s_nvarr[destIdx + i] = bw;
                }
            }

            // PORTED_RVA: 0x8cf64dc
            protected void Dispose(bool disposing)
            {
                if (!_disposed)
                {
                    if (disposing)
                    {
                        if (boneWeight1s_nvarr.IsCreated)
                        {
                            boneWeight1s_nvarr.Dispose();
                        }
                        if (bonesPerVertex_nvarr.IsCreated)
                        {
                            bonesPerVertex_nvarr.Dispose();
                        }
                    }
                    _disposed = true;
                }
            }

            // PORTED_RVA: 0x8cf6588
            public void Dispose()
            {
                Dispose(true);
            }

            // PORTED_RVA: 0x8cf6590
            public void DisposeOfTemporarySMRData()
            {
                if (bonesToAddAndInCombined != null)
                {
                    bonesToAddAndInCombined.Clear();
                }
                if (masterList != null)
                {
                    masterList.Clear();
                }
                if (dgo2firstIdxInBoneWeightsArray != null)
                {
                    dgo2firstIdxInBoneWeightsArray.Clear();
                }
                for (int i = 0; i < combiner.mbDynamicObjectsInCombinedMesh.Count; i++)
                {
                    MB_DynamicGameObject dgo = combiner.mbDynamicObjectsInCombinedMesh[i];
                    dgo._tmpSMR_srcMeshBoneIdx2masterListBoneIdx = null;
                    dgo._tmpSMR_CachedBindposes = null;
                    dgo._tmpSMR_CachedBoneAndBindPose = null;
                    dgo._tmpSMR_CachedBones = null;
                    dgo._tmpSMR_CachedBoneWeightData.Dispose();
                    dgo._tmpSMR_CachedBoneWeights = null;
                }
            }

            // PORTED_RVA: 0x8cf4b9c
            internal void _AllocateNewArraysForCombinedMesh(int newVertSize, IVertexAndTriangleProcessor vertexAndTriangleProcessor)
            {
                if (boneWeight1s_nvarr.IsCreated)
                {
                    boneWeight1s_nvarr.Dispose();
                }
                if (bonesPerVertex_nvarr.IsCreated)
                {
                    bonesPerVertex_nvarr.Dispose();
                }
                boneWeight1s_nvarr = new NativeArray<BoneWeight1>(boneWeightSize, Allocator.Persistent, NativeArrayOptions.ClearMemory);
                bonesPerVertex_nvarr = new NativeArray<byte>(newVertSize, Allocator.Persistent, NativeArrayOptions.ClearMemory);
                nBindPoses = new Matrix4x4[masterList.Count];
                nbones = new Transform[masterList.Count];
                for (int i = 0; i < masterList.Count; i++)
                {
                    nBindPoses[i] = masterList[i].bindPose;
                    nbones[i] = masterList[i].bone;
                }
                if (LOG_LEVEL >= MB2_LogLevel.trace)
                {
                    Debug.Log("  _AllocateNewArraysForCombinedMesh boneWeight1s_nvarr:" + boneWeight1s_nvarr.Length + " bonesPerVertex_nvarr:" + bonesPerVertex_nvarr.Length + "  numBones: " + masterList.Count);
                }
                targBoneWeightIdx = 0;
            }

            // PORTED_RVA: 0x8cf6700
            private bool _CollectBonesToAddForDGO_Pass2(MB_DynamicGameObject dgo, bool noExtraBonesForMeshRenderers)
            {
                Transform[] dgoBones = dgo._tmpSMR_CachedBones;
                List<Matrix4x4> dgoBindPoses = dgo._tmpSMR_CachedBindposes;
                if (noExtraBonesForMeshRenderers && dgo._renderer is MeshRenderer)
                {
                    Transform parent = dgo.gameObject.transform.parent;
                    while (parent != null)
                    {
                        bool found = false;
                        foreach (BoneAndBindpose bb in bonesToAddAndInCombined)
                        {
                            if (bb.bone == parent)
                            {
                                dgoBones[0] = bb.bone;
                                dgoBindPoses[0] = bb.bindPose;
                                found = true;
                                break;
                            }
                        }
                        if (found)
                        {
                            break;
                        }
                        parent = parent.parent;
                    }
                }
                for (int i = 0; i < dgoBones.Length; i++)
                {
                    if (dgo._tmpSMR_CachedBoneWeightData.UsedBoneIdxsInSrcMesh[i])
                    {
                        dgo._tmpSMR_CachedBoneAndBindPose[i] = new BoneAndBindpose(dgoBones[i], dgoBindPoses[i]);
                    }
                }
                return true;
            }

            // PORTED_RVA: 0x8cf4324
            private int _BuildMasterBonesArray(List<MB_DynamicGameObject> dgosToAdd, List<MB_DynamicGameObject> dgosInCombinedMesh)
            {
                boneWeightSize = 0;
                Dictionary<BoneAndBindpose, int> bone2Idx = new Dictionary<BoneAndBindpose, int>();
                masterList.Clear();
                StringBuilder sb = null;
                if (LOG_LEVEL >= MB2_LogLevel.trace)
                {
                    sb = new StringBuilder();
                    sb.AppendLine("_BuildMasterBonesArray");
                }
                for (int i = 0; i < dgosInCombinedMesh.Count; i++)
                {
                    if (!dgosInCombinedMesh[i]._beingDeleted)
                    {
                        MB_DynamicGameObject dgo = dgosInCombinedMesh[i];
                        boneWeightSize += dgo.numBoneWeights;
                        int[] src2master = new int[dgo._tmpSMR_CachedBoneAndBindPose.Length];
                        int addedToMasterList = 0;
                        for (int j = 0; j < dgo._tmpSMR_CachedBoneAndBindPose.Length; j++)
                        {
                            if (dgo._tmpSMR_CachedBoneWeightData.UsedBoneIdxsInSrcMesh[j])
                            {
                                BoneAndBindpose bb = dgo._tmpSMR_CachedBoneAndBindPose[j];
                                int masterIdx;
                                if (!bone2Idx.TryGetValue(bb, out masterIdx))
                                {
                                    bone2Idx.Add(bb, masterList.Count);
                                    masterIdx = masterList.Count;
                                    addedToMasterList++;
                                    masterList.Add(bb);
                                }
                                src2master[j] = masterIdx;
                            }
                        }
                        dgo._tmpSMR_srcMeshBoneIdx2masterListBoneIdx = src2master;
                        if (LOG_LEVEL >= MB2_LogLevel.trace)
                        {
                            sb.AppendLine(dgo.name + "  addedToMasterList: " + addedToMasterList + "    srcMeshBoneIdx2masterListBoneIdx: " + src2master.Length);
                        }
                    }
                }
                for (int k = 0; k < dgosToAdd.Count; k++)
                {
                    MB_DynamicGameObject dgo = dgosToAdd[k];
                    boneWeightSize += dgo.numBoneWeights;
                    int[] src2master = new int[dgo._tmpSMR_CachedBoneAndBindPose.Length];
                    for (int m = 0; m < dgo._tmpSMR_CachedBoneAndBindPose.Length; m++)
                    {
                        if (dgo._tmpSMR_CachedBoneWeightData.UsedBoneIdxsInSrcMesh[m])
                        {
                            BoneAndBindpose bb = dgo._tmpSMR_CachedBoneAndBindPose[m];
                            int masterIdx;
                            if (!bone2Idx.TryGetValue(bb, out masterIdx))
                            {
                                bone2Idx.Add(bb, masterList.Count);
                                masterIdx = masterList.Count;
                                masterList.Add(bb);
                            }
                            src2master[m] = masterIdx;
                        }
                    }
                    dgo._tmpSMR_srcMeshBoneIdx2masterListBoneIdx = src2master;
                    if (LOG_LEVEL >= MB2_LogLevel.trace)
                    {
                        sb.AppendLine(dgo.name + "    srcMeshBoneIdx2masterListBoneIdx: " + src2master.Length);
                    }
                }
                if (LOG_LEVEL >= MB2_LogLevel.trace)
                {
                    sb.AppendLine("Master List Length: " + masterList.Count);
                    Debug.Log(sb);
                }
                return masterList.Count;
            }

            // PORTED_RVA: 0x8cf4058
            internal void _CollectSkinningDataForDGOsInCombinedMesh(List<MB_DynamicGameObject> dgosAdding, List<MB_DynamicGameObject> dgosInCombinedMesh, MeshChannelsCache_NativeArray meshChannelsCache)
            {
                for (int i = 0; i < dgosAdding.Count; i++)
                {
                    _CollectBonesToAddForDGO_Pass2(dgosAdding[i], combiner.settings.smrNoExtraBonesWhenCombiningMeshRenderers);
                }
                int numInCombined = 0;
                for (int j = 0; j < dgosInCombinedMesh.Count; j++)
                {
                    MB_DynamicGameObject dgo = dgosInCombinedMesh[j];
                    if (!dgo._beingDeleted)
                    {
                        numInCombined++;
                        _CollectBonesToAddForDGO_Pass2(dgo, combiner.settings.smrNoExtraBonesWhenCombiningMeshRenderers);
                    }
                }
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    Debug.Log("_CollectSkinningDataForDGOsInCombinedMesh: dgosAdding:" + dgosAdding.Count + " dgosInCombined:" + numInCombined);
                }
            }

            // PORTED_RVA: 0x8cf6aec
            public bool DB_CheckIntegrity()
            {
                return true;
            }
        }

        public enum MeshCreationConditions
        {
            NoMesh = 0,
            CreatedInEditor = 1,
            CreatedAtRuntime = 2,
            AssignedByUser = 3,
        }

        [Serializable]
        public struct BufferDataFromPreviousBake
        {
            public int numVertsBaked;
            public Vector3 meshVerticesShift;
            public bool meshVerticiesWereShifted;
        }

        [Serializable]
        public class SerializableIntArray
        {
            [SerializeField]
            public int[] data;

            // PORTED_RVA: 0x8cf6af4
            public SerializableIntArray()
            {
                data = new int[0];
            }

            // PORTED_RVA: 0x8cf6b58
            public SerializableIntArray(int len)
            {
                data = new int[len];
            }
        }

        public struct BoneWeightDataForMesh
        {
            private bool _disposed;
            public bool initialized;
            public bool weMustDispose;
            public NativeArray<byte> bonesPerVertex;
            public NativeArray<BoneWeight1> boneWeights;
            public bool[] UsedBoneIdxsInSrcMesh;
            public int numUsedbones;

            // PORTED_RVA: 0x8cf6bc8
            internal void Dispose()
            {
                Dispose(false);
            }

            // PORTED_RVA: 0x8cf6bd0
            private void Dispose(bool disposing)
            {
                if (!_disposed)
                {
                    _disposed = true;
                    initialized = false;
                    if (bonesPerVertex.IsCreated && weMustDispose)
                    {
                        bonesPerVertex.Dispose();
                    }
                    if (boneWeights.IsCreated && weMustDispose)
                    {
                        boneWeights.Dispose();
                    }
                }
            }
        }

        [Serializable]
        public class MB_DynamicGameObject : IComparable<MB_DynamicGameObject>
        {
            public int instanceID;
            public GameObject gameObject;
            public string name;
            public int vertIdx;
            public int blendShapeIdx;
            public int numVerts;
            public int numBlendShapes;
            public int numBoneWeights;
            public bool isSkinnedMeshWithBones;
            public int[] indexesOfBonesUsed = new int[0];
            public int lightmapIndex = -1;
            public Vector4 lightmapTilingOffset = new Vector4(1f, 1f, 0f, 0f);
            public Vector3 meshSize = Vector3.one;
            public bool show = true;
            public bool invertTriangles;
            public int[] submeshTriIdxs;
            public int[] submeshNumTris;
            public int[] targetSubmeshIdxs;
            public Rect[] uvRects;
            public Rect[] encapsulatingRect;
            public Rect[] sourceMaterialTiling;
            public Rect[] obUVRects;
            public int[] textureArraySliceIdx;
            public Material[] sourceSharedMaterials;
            [NonSerialized]
            internal bool _initialized;
            [NonSerialized]
            internal bool _beingDeleted;
            [NonSerialized]
            internal Mesh _mesh;
            [NonSerialized]
            internal Renderer _renderer;
            [NonSerialized]
            internal SerializableIntArray[] _tmpSubmeshTris;
            [NonSerialized]
            internal Transform[] _tmpSMR_CachedBones;
            [NonSerialized]
            internal List<Matrix4x4> _tmpSMR_CachedBindposes;
            [NonSerialized]
            internal BoneAndBindpose[] _tmpSMR_CachedBoneAndBindPose;
            [NonSerialized]
            internal int[] _tmpSMR_srcMeshBoneIdx2masterListBoneIdx;
            [NonSerialized]
            internal BoneWeight[] _tmpSMR_CachedBoneWeights;
            [NonSerialized]
            internal BoneWeightDataForMesh _tmpSMR_CachedBoneWeightData;

            // PORTED_RVA: 0x8cf6c8c
            public bool Initialize(bool beingDeleted)
            {
                _beingDeleted = beingDeleted;
                _initialized = true;
                if (!beingDeleted)
                {
                    _mesh = MB_Utility.GetMesh(gameObject);
                    _renderer = MB_Utility.GetRenderer(gameObject);
                    if (_mesh == null || _renderer == null)
                    {
                        return false;
                    }
                }
                return true;
            }

            // PORTED_RVA: 0x8cf6d84
            public bool InitializeNew(bool beingDeleted, GameObject go)
            {
                gameObject = go;
                name = string.Format("{0} {1}", gameObject.ToString(), gameObject.GetInstanceID());
                if (go == null)
                {
                    return false;
                }
                instanceID = gameObject.GetInstanceID();
                return Initialize(beingDeleted);
            }

            // PORTED_RVA: 0x8cf6ed0
            public void UnInitialize()
            {
                _initialized = false;
                _beingDeleted = false;
                _mesh = null;
                _renderer = null;
            }

            // PORTED_RVA: 0x8cf6efc
            public int CompareTo(MB_DynamicGameObject b)
            {
                return vertIdx - b.vertIdx;
            }

            // PORTED_RVA: 0x8cf6f18
            public MB_DynamicGameObject()
            {
            }
        }

        public class MeshChannels : IDisposable
        {
            private bool _disposed;
            public Vector3[] vertices;
            public Vector3[] normals;
            public Vector4[] tangents;
            public Vector2[] uv0raw;
            public Vector2[] uv0modified;
            public Vector2[] uv2raw;
            public Vector2[] uv2modified;
            public Vector2[] uv3;
            public Vector2[] uv4;
            public Vector2[] uv5;
            public Vector2[] uv6;
            public Vector2[] uv7;
            public Vector2[] uv8;
            public Color[] colors;
            public BoneWeight[] boneWeights;
            public List<Matrix4x4> bindPoses = new List<Matrix4x4>(128);
            public int[] triangles;
            public MBBlendShape[] blendShapes;

            // PORTED_RVA: 0x8cf6fdc
            public void Dispose()
            {
                Dispose(true);
            }

            // PORTED_RVA: 0x8cf6fec
            protected virtual void Dispose(bool disposing)
            {
                if (_disposed)
                {
                    return;
                }
                _disposed = true;
                vertices = null;
                normals = null;
                tangents = null;
                uv0raw = null;
                uv0modified = null;
                uv2raw = null;
                uv2modified = null;
                uv3 = null;
                uv4 = null;
                uv5 = null;
                uv6 = null;
                uv7 = null;
                uv8 = null;
                colors = null;
                boneWeights = null;
                bindPoses = null;
                triangles = null;
                blendShapes = null;
            }

            // PORTED_RVA: 0x8cf7128
            public MeshChannels()
            {
            }
        }

        [Serializable]
        public class MBBlendShapeFrame
        {
            public float frameWeight;
            public Vector3[] vertices;
            public Vector3[] normals;
            public Vector3[] tangents;

            // PORTED_RVA: 0x8cf71b4
            public MBBlendShapeFrame()
            {
            }
        }

        [Serializable]
        public class MBBlendShape
        {
            public int gameObjectID;
            public GameObject gameObject;
            public string name;
            public int indexInSource;
            public MBBlendShapeFrame[] frames;

            // PORTED_RVA: 0x8cf71bc
            public MBBlendShape()
            {
            }
        }

        public struct BoneAndBindpose
        {
            public Transform bone;
            public Matrix4x4 bindPose;

            // PORTED_RVA: 0x8cf71c4
            public BoneAndBindpose(Transform t, Matrix4x4 bp)
            {
                bone = t;
                bindPose = bp;
            }

            // PORTED_RVA: 0x8cf7200
            public override bool Equals(object obj)
            {
                if (obj is BoneAndBindpose)
                {
                    if (bone == ((BoneAndBindpose)obj).bone && bindPose == ((BoneAndBindpose)obj).bindPose)
                    {
                        return true;
                    }
                }
                return false;
            }

            // PORTED_RVA: 0x8cf73d8
            public override int GetHashCode()
            {
                return (bone.GetInstanceID() % int.MaxValue) ^ (int)bindPose[0, 0];
            }
        }

        public interface IMeshChannelsCacheTaggingInterface
        {
            void Dispose();
            bool HasCollectedMeshData();
            void CollectChannelDataForAllMeshesInList(List<MB_DynamicGameObject> toUpdateDGOs, List<MB_DynamicGameObject> toAddDGOs, MB_MeshVertexChannelFlags newChannels, MB_RenderType renderType, bool doBlendShapes);
            MBBlendShape[] GetBlendShapes(Mesh mesh, int instanceID, GameObject gameObject);
            bool hasOutOfBoundsUVs(Mesh m, ref MB_Utility.MeshAnalysisResult mar, int submeshIdx);
        }

        public class MeshChannelsCache : IDisposable, IMeshChannelsCacheTaggingInterface
        {
            private MB2_LogLevel LOG_LEVEL;
            private MB2_LightmapOptions lightmapOption;
            protected Dictionary<int, MeshChannels> meshID2MeshChannels = new Dictionary<int, MeshChannels>();
            private bool _collectedMeshData;
            private bool _disposed;
            private Vector2 _HALF_UV = new Vector2(0.5f, 0.5f);

            // PORTED_RVA: 0x8cf7438
            public MeshChannelsCache(MB2_LogLevel ll, MB2_LightmapOptions lo)
            {
                LOG_LEVEL = ll;
                lightmapOption = lo;
            }

            // PORTED_RVA: 0x8cf74e0
            public void Dispose()
            {
                Dispose(true);
            }

            // PORTED_RVA: 0x8cf74f0
            protected virtual void Dispose(bool disposing)
            {
                if (!_disposed)
                {
                    foreach (MeshChannels mc in meshID2MeshChannels.Values)
                    {
                        mc.Dispose();
                    }
                    _collectedMeshData = false;
                    _disposed = true;
                }
            }

            // PORTED_RVA: 0x8cf7660
            public bool HasCollectedMeshData()
            {
                return _collectedMeshData;
            }

            // PORTED_RVA: 0x8cf7668
            public bool hasOutOfBoundsUVs(Mesh m, ref MB_Utility.MeshAnalysisResult mar, int submeshIdx)
            {
                Vector2[] uvs = GetUv0Raw(m);
                return MB_Utility.hasOutOfBoundsUVs(uvs, m, ref mar, submeshIdx);
            }

            // PORTED_RVA: 0x8cf7728
            internal Vector3[] GetVertices(Mesh m)
            {
                MeshChannels mc;
                if (!meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out mc))
                {
                    Debug.LogError("Could not find mesh in the MeshChannelsCache." + m);
                }
                return mc.vertices;
            }

            // PORTED_RVA: 0x8cf7828
            internal Vector3[] GetNormals(Mesh m)
            {
                MeshChannels mc;
                meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out mc);
                return mc.normals;
            }

            // PORTED_RVA: 0x8cf78b4
            internal Vector4[] GetTangents(Mesh m)
            {
                MeshChannels mc;
                meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out mc);
                return mc.tangents;
            }

            // PORTED_RVA: 0x8cf769c
            internal Vector2[] GetUv0Raw(Mesh m)
            {
                MeshChannels mc;
                meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out mc);
                return mc.uv0raw;
            }

            // PORTED_RVA: 0x8cf7940
            internal Vector2[] GetUv2Modified(Mesh m)
            {
                MeshChannels mc;
                meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out mc);
                return mc.uv2modified;
            }

            // PORTED_RVA: 0x8cf79cc
            internal Vector2[] GetUVChannel(int channel, Mesh m)
            {
                MeshChannels mc;
                meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out mc);
                switch (channel)
                {
                    case 0:
                        return mc.uv0raw;
                    case 2:
                        return mc.uv2raw;
                    case 3:
                        return mc.uv3;
                    case 4:
                        return mc.uv4;
                    case 5:
                        return mc.uv5;
                    case 6:
                        return mc.uv6;
                    case 7:
                        return mc.uv7;
                    case 8:
                        return mc.uv8;
                    default:
                        Debug.LogError("Error mesh channel " + channel + " not supported");
                        return null;
                }
            }

            // PORTED_RVA: 0x8cf7bb8
            internal Color[] GetColors(Mesh m)
            {
                MeshChannels mc;
                meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out mc);
                return mc.colors;
            }

            // PORTED_RVA: 0x8cf7c44
            public void CollectChannelDataForAllMeshesInList(List<MB_DynamicGameObject> toUpdateDGOs, List<MB_DynamicGameObject> toAddDGOs, MB_MeshVertexChannelFlags newChannels, MB_RenderType renderType, bool doBlendShapes)
            {
                List<MB_DynamicGameObject> allDGOs = new List<MB_DynamicGameObject>();
                allDGOs.AddRange(toUpdateDGOs);
                allDGOs.AddRange(toAddDGOs);
                for (int i = 0; i < allDGOs.Count; i++)
                {
                    MB_DynamicGameObject dgo = allDGOs[i];
                    Mesh m = dgo._mesh;
                    if (!meshID2MeshChannels.ContainsKey(m.GetInstanceID()))
                    {
                        MeshChannels mc = new MeshChannels();
                        meshID2MeshChannels.Add(m.GetInstanceID(), mc);
                        if ((newChannels & MB_MeshVertexChannelFlags.vertex) == MB_MeshVertexChannelFlags.vertex)
                        {
                            mc.vertices = m.vertices;
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.uv0) == MB_MeshVertexChannelFlags.uv0)
                        {
                            mc.uv0raw = _getMeshUVs(m);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.uv2) == MB_MeshVertexChannelFlags.uv2)
                        {
                            mc.uv2raw = _getMeshUV2s(m, ref mc.uv2modified);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.normal) == MB_MeshVertexChannelFlags.normal)
                        {
                            mc.normals = _getMeshNormals(m);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.tangent) == MB_MeshVertexChannelFlags.tangent)
                        {
                            mc.tangents = _getMeshTangents(m);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.uv3) == MB_MeshVertexChannelFlags.uv3)
                        {
                            mc.uv3 = MBVersion.GetMeshChannel(3, m, LOG_LEVEL);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.uv4) == MB_MeshVertexChannelFlags.uv4)
                        {
                            mc.uv4 = MBVersion.GetMeshChannel(4, m, LOG_LEVEL);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.uv5) == MB_MeshVertexChannelFlags.uv5)
                        {
                            mc.uv5 = MBVersion.GetMeshChannel(5, m, LOG_LEVEL);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.uv6) == MB_MeshVertexChannelFlags.uv6)
                        {
                            mc.uv6 = MBVersion.GetMeshChannel(6, m, LOG_LEVEL);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.uv7) == MB_MeshVertexChannelFlags.uv7)
                        {
                            mc.uv7 = MBVersion.GetMeshChannel(7, m, LOG_LEVEL);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.uv8) == MB_MeshVertexChannelFlags.uv8)
                        {
                            mc.uv8 = MBVersion.GetMeshChannel(8, m, LOG_LEVEL);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.colors) == MB_MeshVertexChannelFlags.colors)
                        {
                            mc.colors = _getMeshColors(m);
                        }
                        if (renderType == MB_RenderType.skinnedMeshRenderer)
                        {
                            Renderer r = dgo._renderer;
                            bool isSkinnedMeshWithBones;
                            _getBindPoses(r, mc.bindPoses, out isSkinnedMeshWithBones);
                            mc.boneWeights = _getBoneWeights(r, m.vertexCount, isSkinnedMeshWithBones);
                            if (doBlendShapes)
                            {
                                MBBlendShape[] shapes = new MBBlendShape[m.blendShapeCount];
                                int vertexCount = m.vertexCount;
                                for (int j = 0; j < shapes.Length; j++)
                                {
                                    MBBlendShape shape = shapes[j] = new MBBlendShape();
                                    shape.frames = new MBBlendShapeFrame[MBVersion.GetBlendShapeFrameCount(m, j)];
                                    shape.name = m.GetBlendShapeName(j);
                                    shape.indexInSource = j;
                                    shape.gameObjectID = dgo.instanceID;
                                    shape.gameObject = dgo.gameObject;
                                    for (int k = 0; k < shape.frames.Length; k++)
                                    {
                                        MBBlendShapeFrame frame = shape.frames[k] = new MBBlendShapeFrame();
                                        frame.frameWeight = MBVersion.GetBlendShapeFrameWeight(m, j, k);
                                        frame.vertices = new Vector3[vertexCount];
                                        frame.normals = new Vector3[vertexCount];
                                        frame.tangents = new Vector3[vertexCount];
                                        MBVersion.GetBlendShapeFrameVertices(m, j, k, frame.vertices, frame.normals, frame.tangents);
                                    }
                                }
                                mc.blendShapes = shapes;
                            }
                        }
                    }
                }
                _collectedMeshData = true;
            }

            // PORTED_RVA: 0x8cf917c
            internal List<Matrix4x4> GetBindposes(Renderer r, out bool isSkinnedMeshWithBones)
            {
                Mesh m = MB_Utility.GetMesh(r.gameObject);
                MeshChannels mc;
                meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out mc);
                if (r is SkinnedMeshRenderer)
                {
                    isSkinnedMeshWithBones = mc.bindPoses.Count > 0;
                }
                else
                {
                    isSkinnedMeshWithBones = false;
                }
                return mc.bindPoses;
            }

            // PORTED_RVA: 0x8cf9298
            internal BoneWeight[] GetBoneWeights(Renderer r, int numVertsInMeshBeingAdded, bool isSkinnedMeshWithBones)
            {
                Mesh m = MB_Utility.GetMesh(r.gameObject);
                MeshChannels mc;
                meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out mc);
                return mc.boneWeights;
            }

            // PORTED_RVA: 0x8cf9338
            public MBBlendShape[] GetBlendShapes(Mesh m, int gameObjectID, GameObject gameObject)
            {
                MeshChannels mc;
                meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out mc);
                MBBlendShape[] shapes = new MBBlendShape[mc.blendShapes.Length];
                for (int i = 0; i < shapes.Length; i++)
                {
                    shapes[i] = new MBBlendShape();
                    shapes[i].name = mc.blendShapes[i].name;
                    shapes[i].indexInSource = mc.blendShapes[i].indexInSource;
                    shapes[i].frames = mc.blendShapes[i].frames;
                    shapes[i].gameObject = gameObject;
                    shapes[i].gameObjectID = gameObjectID;
                }
                return shapes;
            }

            // PORTED_RVA: 0x8cf89a0
            private Color[] _getMeshColors(Mesh m)
            {
                Color[] colors = m.colors;
                if (colors.Length == 0)
                {
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        MB2_Log.LogDebug("Mesh " + m + " has no colors. Generating");
                    }
                    if (LOG_LEVEL >= MB2_LogLevel.warn)
                    {
                        Debug.LogWarning("Mesh " + m + " didn't have colors. Generating an array of white colors");
                    }
                    colors = new Color[m.vertexCount];
                    for (int i = 0; i < colors.Length; i++)
                    {
                        colors[i] = Color.white;
                    }
                }
                return colors;
            }

            // PORTED_RVA: 0x8cf84f0
            private Vector3[] _getMeshNormals(Mesh m)
            {
                Vector3[] normals = m.normals;
                if (normals.Length == 0)
                {
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        MB2_Log.LogDebug("Mesh " + m + " has no normals. Generating");
                    }
                    if (LOG_LEVEL >= MB2_LogLevel.warn)
                    {
                        Debug.LogWarning("Mesh " + m + " didn't have normals. Generating normals.");
                    }
                    Mesh tempMesh = UnityEngine.Object.Instantiate(m);
                    tempMesh.RecalculateNormals();
                    normals = tempMesh.normals;
                    MB_Utility.Destroy(tempMesh);
                }
                return normals;
            }

            // PORTED_RVA: 0x8cf871c
            private Vector4[] _getMeshTangents(Mesh m)
            {
                Vector4[] tangents = m.tangents;
                if (tangents.Length == 0)
                {
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        MB2_Log.LogDebug("Mesh " + m + " has no tangents. Generating");
                    }
                    if (LOG_LEVEL >= MB2_LogLevel.warn)
                    {
                        Debug.LogWarning("Mesh " + m + " didn't have tangents. Generating tangents.");
                    }
                    Vector3[] verts = m.vertices;
                    Vector2[] uvs = GetUv0Raw(m);
                    Vector3[] normals = _getMeshNormals(m);
                    tangents = new Vector4[m.vertexCount];
                    for (int i = 0; i < m.subMeshCount; i++)
                    {
                        int[] tris = m.GetTriangles(i);
                        _generateTangents(tris, verts, uvs, normals, tangents);
                    }
                }
                return tangents;
            }

            // PORTED_RVA: 0x8cf8350
            private Vector2[] _getMeshUVs(Mesh m)
            {
                Vector2[] uvs = m.uv;
                if (uvs.Length == 0)
                {
                    uvs = new Vector2[m.vertexCount];
                    for (int i = 0; i < uvs.Length; i++)
                    {
                        uvs[i] = _HALF_UV;
                    }
                }
                return uvs;
            }

            // PORTED_RVA: 0x8cf8410
            private Vector2[] _getMeshUV2s(Mesh m, ref Vector2[] uv2modified)
            {
                Vector2[] uv2s = m.uv2;
                if (uv2s.Length == 0)
                {
                    uv2modified = new Vector2[m.vertexCount];
                    for (int i = 0; i < uv2modified.Length; i++)
                    {
                        uv2modified[i] = _HALF_UV;
                    }
                }
                return uv2s;
            }

            // PORTED_RVA: 0x8cf8bc8
            private static void _getBindPoses(Renderer r, List<Matrix4x4> poses, out bool isSkinnedMeshWithBones)
            {
                poses.Clear();
                isSkinnedMeshWithBones = r is SkinnedMeshRenderer;
                if (r is SkinnedMeshRenderer)
                {
                    Mesh m = MB_Utility.GetMesh(r.gameObject);
                    m.GetBindposes(poses);
                    if (poses.Count == 0)
                    {
                        if (m.blendShapeCount > 0)
                        {
                            isSkinnedMeshWithBones = false;
                        }
                        else
                        {
                            Debug.LogError("Skinned mesh " + r + " had no bindposes AND no blend shapes");
                        }
                    }
                }
                if (r is MeshRenderer || (r is SkinnedMeshRenderer && !isSkinnedMeshWithBones))
                {
                    poses.Clear();
                    poses.Add(Matrix4x4.identity);
                }
                if (poses.Count == 0)
                {
                    Debug.LogError("Could not _getBindPoses. Object does not have a renderer");
                }
            }

            // PORTED_RVA: 0x8cf8f14
            private static BoneWeight[] _getBoneWeights(Renderer r, int numVertsInMeshBeingAdded, bool isSkinnedMeshWithBones)
            {
                if (isSkinnedMeshWithBones)
                {
                    return ((SkinnedMeshRenderer)r).sharedMesh.boneWeights;
                }
                if (r is MeshRenderer || r is SkinnedMeshRenderer)
                {
                    BoneWeight bw = default(BoneWeight);
                    bw.boneIndex0 = (bw.boneIndex1 = (bw.boneIndex2 = (bw.boneIndex3 = 0)));
                    bw.weight0 = 1f;
                    bw.weight1 = (bw.weight2 = (bw.weight3 = 0f));
                    BoneWeight[] bws = new BoneWeight[numVertsInMeshBeingAdded];
                    for (int i = 0; i < bws.Length; i++)
                    {
                        bws[i] = bw;
                    }
                    return bws;
                }
                Debug.LogError("Could not _getBoneWeights. Object does not have a renderer");
                return null;
            }

            // PORTED_RVA: 0x8cf9568
            private void _generateTangents(int[] triangles, Vector3[] verts, Vector2[] uvs, Vector3[] normals, Vector4[] outTangents)
            {
                int triangleCount = triangles.Length;
                int vertexCount = verts.Length;
                Vector3[] tan1 = new Vector3[vertexCount];
                Vector3[] tan2 = new Vector3[vertexCount];
                for (int a = 0; a < triangleCount; a += 3)
                {
                    int i1 = triangles[a];
                    int i2 = triangles[a + 1];
                    int i3 = triangles[a + 2];
                    Vector3 v1 = verts[i1];
                    Vector3 v2 = verts[i2];
                    Vector3 v3 = verts[i3];
                    Vector2 w1 = uvs[i1];
                    Vector2 w2 = uvs[i2];
                    Vector2 w3 = uvs[i3];
                    float x1 = v2.x - v1.x;
                    float x2 = v3.x - v1.x;
                    float y1 = v2.y - v1.y;
                    float y2 = v3.y - v1.y;
                    float z1 = v2.z - v1.z;
                    float z2 = v3.z - v1.z;
                    float s1 = w2.x - w1.x;
                    float s2 = w3.x - w1.x;
                    float t1 = w2.y - w1.y;
                    float t2 = w3.y - w1.y;
                    float div = s1 * t2 - s2 * t1;
                    if (div == 0f)
                    {
                        Debug.LogError("Could not compute tangents. All UVs need to form a valid triangles in UV space. If any UV triangles are collapsed, tangents cannot be generated.");
                        return;
                    }
                    float r = 1f / div;
                    Vector3 sdir = new Vector3((t2 * x1 - t1 * x2) * r, (t2 * y1 - t1 * y2) * r, (t2 * z1 - t1 * z2) * r);
                    Vector3 tdir = new Vector3((s1 * x2 - s2 * x1) * r, (s1 * y2 - s2 * y1) * r, (s1 * z2 - s2 * z1) * r);
                    tan1[i1] += sdir;
                    tan1[i2] += sdir;
                    tan1[i3] += sdir;
                    tan2[i1] += tdir;
                    tan2[i2] += tdir;
                    tan2[i3] += tdir;
                }
                for (int b = 0; b < vertexCount; b++)
                {
                    Vector3 n = normals[b];
                    Vector3 t = tan1[b];
                    Vector3 tmp = (t - n * Vector3.Dot(n, t)).normalized;
                    outTangents[b] = new Vector4(tmp.x, tmp.y, tmp.z);
                    outTangents[b].w = (Vector3.Dot(Vector3.Cross(n, t), tan2[b]) < 0f) ? (-1f) : 1f;
                }
            }
        }

        public interface IVertexAndTriangleProcessor : IDisposable
        {
            MB_MeshVertexChannelFlags channels { get; }
            bool IsInitialized();
            bool IsDisposed();
            void Init(MB3_MeshCombinerSingle combiner, MB_MeshVertexChannelFlags newChannels, int vertexCount, int[] newSubmeshTrisSize, int uvChannelWithExtraParameter, IMeshChannelsCacheTaggingInterface meshChannelsCache, bool loadDataFromCombinedMesh, MB2_LogLevel logLevel);
            void InitShowHide(MB3_MeshCombinerSingle combiner);
            void InitFromMeshCombiner(MB3_MeshCombinerSingle combiner, MB_MeshVertexChannelFlags newChannels, int uvChannelWithExtraParameter);
            int GetVertexCount();
            int GetSubmeshCount();
            void TransferOwnershipOfSerializableBuffersToCombiner(MB3_MeshCombinerSingle c, MB_MeshVertexChannelFlags channelsToTransfer, BufferDataFromPreviousBake serializableBufferData);
            void CopyArraysFromPreviousBakeBuffersToNewBuffers(MB_DynamicGameObject dgo, ref IVertexAndTriangleProcessor iOldBuffers, int destStartVertIdx, int triangleIdxAdjustment, int[] targSubmeshTidx, MB2_LogLevel LOG_LEVEL);
            void CopyFromDGOMeshToBuffers(MB_DynamicGameObject dgo, int destStartVertsIdx, MB_MeshVertexChannelFlags channelsToUpdate, bool updateTris, bool updateBWdata, MB_IMeshBakerSettings settings, MB_IMeshCombinerSingle_BoneProcessor boneProcessor, int[] targSubmeshTidx, MB2_TextureBakeResults textureBakeResults, UVAdjuster_Atlas uvAdjuster, MB2_LogLevel LOG_LEVEL, IMeshChannelsCacheTaggingInterface meshChannelCache);
            void AssignBuffersToMesh(Mesh mesh, MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, MB_MeshVertexChannelFlags channelsToWriteToMesh, bool doWriteTrisToMesh, IAssignToMeshCustomizer assignToMeshCustomizer, List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, out BufferDataFromPreviousBake serializableBufferData, out SerializableIntArray[] submeshTrisToUse, out int numNonZeroLengthSubmeshes);
            void AssignTriangleDataForSubmeshes(Mesh mesh, List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, ref BufferDataFromPreviousBake serializableBufferData, out SerializableIntArray[] submeshTrisToUse, out int numNonZeroLengthSubmeshes);
            void AssignTriangleDataForSubmeshes_ShowHide(Mesh mesh, List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, ref BufferDataFromPreviousBake serializableBufferData, out SerializableIntArray[] submeshTrisToUse, out int numNonZeroLengthSubmeshes);
            void CopyUV2unchangedToSeparateRects(List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, float uv2UnwrappingParamsPackMargin);
            int[] GetTriangleSizes();
        }

        public class MB_MeshCombinerSingle_SubCombiner
        {
            // PORTED_RVA: 0x8cf9ac0
            public static void instance2Combined_MapAdd(ref Dictionary<GameObject, MB_DynamicGameObject> _instance2combined_map, GameObject gameObjectID, MB_DynamicGameObject dgo)
            {
                _instance2combined_map.Add(gameObjectID, dgo);
            }

            // PORTED_RVA: 0x8cf9b28
            public static void instance2Combined_MapRemove(ref Dictionary<GameObject, MB_DynamicGameObject> _instance2combined_map, GameObject gameObjectID)
            {
                _instance2combined_map.Remove(gameObjectID);
            }

            // PORTED_RVA: 0x8cf9b80
            internal static bool _ShowHideGameObjects(MB3_MeshCombinerSingle c)
            {
                c._vertexAndTriProcessor.InitShowHide(c);
                return true;
            }

            // PORTED_RVA: 0x8cf9c34
            internal static bool _AddToCombined(MB3_MeshCombinerSingle c, MB_MeshVertexChannelFlags newChannels, int totalAddVerts, int totalDeleteVerts, int numResultMats, int totalAddBlendShapes, int totalDeleteBlendShapes, int[] totalAddSubmeshTris, int[] totalDeleteSubmeshTris, int[] _goToDelete, List<MB_DynamicGameObject> toAddDGOs, GameObject[] _goToAdd, UVAdjuster_Atlas uvAdjuster, ref IVertexAndTriangleProcessor oldMeshData, Stopwatch sw)
            {
                MB_IMeshCombinerSingle_BoneProcessor boneProcessor = c._boneProcessor;
                MB_MeshCombinerSingle_BlendShapeProcessor blendShapeProcessor = c._blendShapeProcessor;
                IMeshChannelsCacheTaggingInterface meshChannelsCache = c._meshChannelsCache;
                MB_IMeshBakerSettings settings = c.settings;
                MB2_LogLevel LOG_LEVEL = c.LOG_LEVEL;
                MB2_TextureBakeResults textureBakeResults = c.textureBakeResults;
                List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh = c.mbDynamicObjectsInCombinedMesh;
                Dictionary<GameObject, MB_DynamicGameObject> _instance2combined_map = c._instance2combined_map;
                List<GameObject> objectsInCombinedMesh = c.objectsInCombinedMesh;
                int uvChannelWithExtraParameter = -1;
                if (c.settings.assignToMeshCustomizer != null && c.settings.assignToMeshCustomizer is IAssignToMeshCustomizer_NativeArrays)
                {
                    uvChannelWithExtraParameter = ((IAssignToMeshCustomizer_NativeArrays)c.settings.assignToMeshCustomizer).UVchannelWithExtraParameter();
                }
                c.db_addDeleteGameObjects_InitFromMeshCombiner.Start();
                int oldVertsLength = 0;
                int[] oldSubmeshTrisSizes;
                if (!settings.clearBuffersAfterBake && mbDynamicObjectsInCombinedMesh.Count > 0)
                {
                    oldMeshData.InitFromMeshCombiner(c, newChannels, uvChannelWithExtraParameter);
                    oldVertsLength = oldMeshData.GetVertexCount();
                    oldSubmeshTrisSizes = oldMeshData.GetTriangleSizes();
                }
                else
                {
                    oldSubmeshTrisSizes = new int[numResultMats];
                }
                c.db_addDeleteGameObjects_InitFromMeshCombiner.Stop();
                c.db_addDeleteGameObjects_Init.Start();
                int newVertSize = oldVertsLength + totalAddVerts - totalDeleteVerts;
                int newBlendShapeSize = 0;
                if (settings.doBlendShapes)
                {
                    newBlendShapeSize = c.blendShapes.Length + totalAddBlendShapes - totalDeleteBlendShapes;
                }
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    Debug.Log("Verts adding:" + totalAddVerts + " deleting:" + totalDeleteVerts + " submeshes:" + numResultMats + " blendShapes:" + newBlendShapeSize);
                }
                int[] newSubmeshTrisSize = new int[numResultMats];
                for (int i = 0; i < newSubmeshTrisSize.Length; i++)
                {
                    newSubmeshTrisSize[i] = oldSubmeshTrisSizes[i] + totalAddSubmeshTris[i] - totalDeleteSubmeshTris[i];
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        MB2_Log.LogDebug("    submesh :" + i + " already contains:" + oldSubmeshTrisSizes[i] + " tris to be Added:" + totalAddSubmeshTris[i] + " tris to be Deleted:" + totalDeleteSubmeshTris[i]);
                    }
                }
                if (newVertSize >= MBVersion.MaxMeshVertexCount())
                {
                    Debug.LogError("Cannot add objects. Resulting mesh will have more than " + MBVersion.MaxMeshVertexCount() + " vertices. Try using a Multi-MeshBaker component. This will split the combined mesh into several meshes. You don't have to re-configure the MB2_TextureBaker. Just remove the MB2_MeshBaker component and add a MB2_MultiMeshBaker component.");
                    return false;
                }
                IVertexAndTriangleProcessor newBuffers = c._vertexAndTriProcessor;
                newBuffers.Init(c, newChannels, newVertSize, newSubmeshTrisSize, uvChannelWithExtraParameter, meshChannelsCache, false, c.LOG_LEVEL);
                boneProcessor.AllocateAndSetupSMRDataStructures(toAddDGOs, mbDynamicObjectsInCombinedMesh, newVertSize, c._vertexAndTriProcessor);
                blendShapeProcessor.AllocateBlendShapeArrayIfNecessary(newBlendShapeSize);
                c.db_addDeleteGameObjects_Init.Stop();
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    Debug.Log("Allocating buffers: " + newBuffers.channels + "  vertexCount:" + newVertSize);
                }
                mbDynamicObjectsInCombinedMesh.Sort();
                int targVidx = 0;
                int targBlendShapeIdx = 0;
                int[] targSubmeshTidx = new int[numResultMats];
                int triangleIdxAdjustment = 0;
                c.db_addDeleteGameObjects_CopyArraysFromPreviousBakeBuffersToNewBuffers.Start();
                if (!settings.clearBuffersAfterBake && mbDynamicObjectsInCombinedMesh.Count > 0)
                {
                    for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
                    {
                        MB_DynamicGameObject dgo = mbDynamicObjectsInCombinedMesh[i];
                        if (!dgo._beingDeleted)
                        {
                            if (LOG_LEVEL >= MB2_LogLevel.debug)
                            {
                                MB2_Log.LogDebug("Copying obj in combined arrays idx:" + i, LOG_LEVEL);
                            }
                            newBuffers.CopyArraysFromPreviousBakeBuffersToNewBuffers(dgo, ref oldMeshData, targVidx, triangleIdxAdjustment, targSubmeshTidx, LOG_LEVEL);
                            if (settings.doBlendShapes)
                            {
                                blendShapeProcessor.CopyBlendShapesInCurrentMeshIfNecessary(ref targBlendShapeIdx, dgo);
                            }
                            if (settings.renderType == MB_RenderType.skinnedMeshRenderer)
                            {
                                boneProcessor.CopyBoneWeightsFromMeshForDGOsInCombined(dgo, targVidx);
                            }
                            dgo.vertIdx = targVidx;
                            for (int subIdx = 0; subIdx < targSubmeshTidx.Length; subIdx++)
                            {
                                dgo.submeshTriIdxs[subIdx] = targSubmeshTidx[subIdx];
                                targSubmeshTidx[subIdx] += dgo.submeshNumTris[subIdx];
                            }
                            targVidx += dgo.numVerts;
                        }
                        else
                        {
                            if (LOG_LEVEL >= MB2_LogLevel.debug)
                            {
                                MB2_Log.LogDebug("Not copying obj: " + i, LOG_LEVEL);
                            }
                            triangleIdxAdjustment += dgo.numVerts;
                        }
                    }
                    if (settings.renderType == MB_RenderType.skinnedMeshRenderer)
                    {
                        boneProcessor.CopyBonesWeAreKeepingToNewBonesArrayAndAdjustBWIndexes(totalDeleteVerts);
                    }
                    for (int i = mbDynamicObjectsInCombinedMesh.Count - 1; i >= 0; i--)
                    {
                        if (mbDynamicObjectsInCombinedMesh[i]._beingDeleted)
                        {
                            instance2Combined_MapRemove(ref _instance2combined_map, mbDynamicObjectsInCombinedMesh[i].gameObject);
                            objectsInCombinedMesh.RemoveAt(i);
                            mbDynamicObjectsInCombinedMesh.RemoveAt(i);
                        }
                    }
                }
                c.db_addDeleteGameObjects_CopyArraysFromPreviousBakeBuffersToNewBuffers.Stop();
                c.db_addDeleteGameObjects_CopyFromDGOMeshToBuffers.Start();
                if (settings.renderType == MB_RenderType.skinnedMeshRenderer)
                {
                    boneProcessor.InsertNewBonesIntoBonesArray();
                }
                for (int i = 0; i < toAddDGOs.Count; i++)
                {
                    MB_DynamicGameObject dgo = toAddDGOs[i];
                    GameObject go = _goToAdd[i];
                    Mesh mesh = dgo._mesh;
                    newBuffers.CopyFromDGOMeshToBuffers(dgo, targVidx, newBuffers.channels, true, false, settings, boneProcessor, targSubmeshTidx, textureBakeResults, uvAdjuster, LOG_LEVEL, meshChannelsCache);
                    int numSubmeshes = mesh.subMeshCount;
                    if (dgo.uvRects.Length < numSubmeshes)
                    {
                        if (LOG_LEVEL >= MB2_LogLevel.debug)
                        {
                            MB2_Log.LogDebug("Mesh " + dgo.name + " has more submeshes than materials");
                        }
                    }
                    else if (dgo.uvRects.Length > numSubmeshes)
                    {
                        if (LOG_LEVEL >= MB2_LogLevel.warn)
                        {
                            Debug.LogWarning("Mesh " + dgo.name + " has fewer submeshes than materials");
                        }
                    }
                    if (settings.doBlendShapes)
                    {
                        blendShapeProcessor.CopyBlendShapesForNewMeshIfNecessary(ref targBlendShapeIdx, dgo, mesh, meshChannelsCache);
                    }
                    if (settings.renderType == MB_RenderType.skinnedMeshRenderer)
                    {
                        boneProcessor.AddBonesToNewBonesArrayAndAdjustBWIndexes1(dgo, targVidx);
                    }
                    dgo.vertIdx = targVidx;
                    instance2Combined_MapAdd(ref _instance2combined_map, go, dgo);
                    objectsInCombinedMesh.Add(go);
                    mbDynamicObjectsInCombinedMesh.Add(dgo);
                    targVidx += dgo.numVerts;
                    for (int j = 0; j < dgo._tmpSubmeshTris.Length; j++)
                    {
                        dgo._tmpSubmeshTris[j] = null;
                    }
                    dgo._tmpSubmeshTris = null;
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        MB2_Log.LogDebug("Added to combined:" + dgo.name + " verts:" + newBuffers.GetVertexCount() + " bindPoses:" + boneProcessor.GetNewBonesSize(), LOG_LEVEL);
                    }
                }
                if (settings.lightmapOption == MB2_LightmapOptions.copy_UV2_unchanged_to_separate_rects)
                {
                    newBuffers.CopyUV2unchangedToSeparateRects(mbDynamicObjectsInCombinedMesh, settings.uv2UnwrappingParamsPackMargin);
                }
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    MB2_Log.LogDebug("===== _addToCombined completed. Verts in buffer: " + newBuffers.GetVertexCount() + " time(ms): " + sw.ElapsedMilliseconds, LOG_LEVEL);
                }
                c.db_addDeleteGameObjects_CopyFromDGOMeshToBuffers.Stop();
                return true;
            }

            // PORTED_RVA: 0x8cfbd94
            public static bool _UpdateGameObjects(MB3_MeshCombinerSingle combiner, List<MB_DynamicGameObject> dgosToUpdate, MB_MeshVertexChannelFlags newChannels, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateUV5, bool updateUV6, bool updateUV7, bool updateUV8, bool updateColors, bool updateSkinningInfo, UVAdjuster_Atlas uVAdjuster, MB2_LogLevel LOG_LEVEL)
            {
                IMeshChannelsCacheTaggingInterface meshChannelsCache = combiner._meshChannelsCache;
                MB_IMeshBakerSettings settings = combiner.settings;
                IVertexAndTriangleProcessor buffers = combiner._vertexAndTriProcessor;
                int uvChannelWithExtraParameter = -1;
                if (combiner.settings.assignToMeshCustomizer != null && combiner.settings.assignToMeshCustomizer is IAssignToMeshCustomizer_NativeArrays)
                {
                    uvChannelWithExtraParameter = ((IAssignToMeshCustomizer_NativeArrays)combiner.settings.assignToMeshCustomizer).UVchannelWithExtraParameter();
                }
                buffers.Init(combiner, newChannels, combiner._mesh.vertexCount, new int[0], uvChannelWithExtraParameter, combiner._meshChannelsCache, true, LOG_LEVEL);
                if (settings.renderType == MB_RenderType.skinnedMeshRenderer && updateSkinningInfo)
                {
                    combiner._boneProcessor.UpdateGameObjects_ReadBoneWeightInfoFromCombinedMesh();
                }
                MB_MeshVertexChannelFlags channelsToUpdate = MB_MeshVertexChannelFlags.none;
                if (updateVertices)
                {
                    channelsToUpdate |= MB_MeshVertexChannelFlags.vertex;
                }
                if (updateNormals)
                {
                    channelsToUpdate |= MB_MeshVertexChannelFlags.normal;
                }
                if (updateTangents)
                {
                    channelsToUpdate |= MB_MeshVertexChannelFlags.tangent;
                }
                if (updateColors)
                {
                    channelsToUpdate |= MB_MeshVertexChannelFlags.colors;
                }
                if (updateUV)
                {
                    channelsToUpdate |= MB_MeshVertexChannelFlags.uv0;
                }
                if (updateUV2)
                {
                    channelsToUpdate |= MB_MeshVertexChannelFlags.uv2;
                }
                if (updateUV3)
                {
                    channelsToUpdate |= MB_MeshVertexChannelFlags.uv3;
                }
                if (updateUV4)
                {
                    channelsToUpdate |= MB_MeshVertexChannelFlags.uv4;
                }
                if (updateUV5)
                {
                    channelsToUpdate |= MB_MeshVertexChannelFlags.uv5;
                }
                if (updateUV6)
                {
                    channelsToUpdate |= MB_MeshVertexChannelFlags.uv6;
                }
                if (updateUV7)
                {
                    channelsToUpdate |= MB_MeshVertexChannelFlags.uv7;
                }
                if (updateUV8)
                {
                    channelsToUpdate |= MB_MeshVertexChannelFlags.uv8;
                }
                for (int i = 0; i < dgosToUpdate.Count; i++)
                {
                    MB_DynamicGameObject dgo = dgosToUpdate[i];
                    bool updateBW = settings.renderType == MB_RenderType.skinnedMeshRenderer && updateSkinningInfo;
                    buffers.CopyFromDGOMeshToBuffers(dgo, dgo.vertIdx, channelsToUpdate, false, updateBW, settings, combiner._boneProcessor, null, combiner.textureBakeResults, uVAdjuster, LOG_LEVEL, meshChannelsCache);
                    dgo.UnInitialize();
                }
                combiner._bakeStatus = MeshCombiningStatus.readyForApply;
                if (settings.renderType == MB_RenderType.skinnedMeshRenderer)
                {
                    ((SkinnedMeshRenderer)combiner.targetRenderer).sharedMesh = null;
                    ((SkinnedMeshRenderer)combiner.targetRenderer).sharedMesh = combiner._mesh;
                }
                return true;
            }

            // PORTED_RVA: 0x8cfc630
            public static bool Apply(MB3_MeshCombinerSingle combiner, GenerateUV2Delegate uv2GenerationMethod)
            {
                MB_IMeshBakerSettings settings = combiner.settings;
                bool bones = settings.renderType == MB_RenderType.skinnedMeshRenderer;
                return Apply(combiner, true, true, settings.doNorm, settings.doTan, settings.doUV, MeshBakerSettingsUtility.DoUV2getDataFromSourceMeshes(ref settings), settings.doUV3, settings.doUV4, settings.doUV5, settings.doUV6, settings.doUV7, settings.doUV8, settings.doCol, bones, settings.doBlendShapes, false, uv2GenerationMethod);
            }

            // PORTED_RVA: 0x8cfed0c
            public static bool Apply(MB3_MeshCombinerSingle combiner, bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool uv2, bool uv3, bool uv4, bool colors, bool bones = false, bool blendShapesFlag = false, GenerateUV2Delegate uv2GenerationMethod = null)
            {
                return Apply(combiner, triangles, vertices, normals, tangents, uvs, uv2, uv3, uv4, false, false, false, false, colors, bones, blendShapesFlag, false, uv2GenerationMethod);
            }

            // PORTED_RVA: 0x8cfcc40
            internal static bool Apply(MB3_MeshCombinerSingle combiner, bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool uv2, bool uv3, bool uv4, bool uv5, bool uv6, bool uv7, bool uv8, bool colors, bool bones = false, bool blendShapesFlag = false, bool suppressClearMesh = false, GenerateUV2Delegate uv2GenerationMethod = null)
            {
                MB2_LogLevel LOG_LEVEL = combiner.LOG_LEVEL;
                MB2_ValidationLevel validationLevel = combiner._validationLevel;
                MB_IMeshBakerSettings settings = combiner.settings;
                bool error = false;
                if (bones && combiner._boneProcessor == null)
                {
                    Debug.LogError("Apply was called with 'bones = true', but the meshCombiner did not contain valid bone data. Was AddDelete(...), Update(...) or ShowHide() called with 'renderType = skinnedMeshRenderer'?");
                    error = true;
                }
                if (validationLevel >= MB2_ValidationLevel.quick && !combiner.ValidateTargRendererAndMeshAndResultSceneObj())
                {
                    error = true;
                }
                if (combiner._bakeStatus != MeshCombiningStatus.readyForApply)
                {
                    Debug.LogError("Apply was called when combiner was not in 'readyForApply' state. Did you call AddDelete(), Update() or ShowHide()");
                    error = true;
                }
                if (combiner._vertexAndTriProcessor != null && combiner._vertexAndTriProcessor.IsDisposed() && combiner._vertexAndTriProcessor.IsInitialized())
                {
                    Debug.LogError("Apply was called with bad meshDataBuffer");
                    return false;
                }
                if (error)
                {
                    return false;
                }
                Mesh _mesh = combiner._mesh;
                Renderer _targetRenderer = combiner.targetRenderer;
                MB2_TextureBakeResults _textureBakeResults = combiner._textureBakeResults;
                MB2_TextureBakeResults textureBakeResults = combiner.textureBakeResults;
                Stopwatch sw = null;
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    sw = new Stopwatch();
                    sw.Start();
                }
                if (_mesh != null)
                {
                    IVertexAndTriangleProcessor vatp = combiner._vertexAndTriProcessor;
                    if (LOG_LEVEL >= MB2_LogLevel.trace)
                    {
                        Debug.Log(string.Format("Apply called:\n tri={0}\n vert={1}\n norm={2}\n tan={3}\n uv={4}\n col={5}\n uv3={6}\n uv4={7}\n uv2={8}\n bone={9}\n blendShape{10}\n meshID={11}\n", triangles, vertices, normals, tangents, uvs, colors, uv3, uv4, uv2, bones, blendShapesFlag, _mesh.GetInstanceID()));
                    }
                    if (!suppressClearMesh && (triangles || _mesh.vertexCount != vatp.GetVertexCount()))
                    {
                        bool justClearTriangles = triangles && !vertices && !normals && !tangents && !uvs && !colors && !uv3 && !uv4 && !uv2 && !bones;
                        MBVersion.SetMeshIndexFormatAndClearMesh(_mesh, vatp.GetVertexCount(), vertices, justClearTriangles);
                    }
                    MB_MeshVertexChannelFlags channelsToWrite = MB_MeshVertexChannelFlags.none;
                    if (vertices)
                    {
                        channelsToWrite |= MB_MeshVertexChannelFlags.vertex;
                    }
                    bool doWriteTrisToMesh = false;
                    if (triangles && (bool)_textureBakeResults)
                    {
                        if (_textureBakeResults == null)
                        {
                            Debug.LogError("Texture Bake Result was not set.");
                        }
                        else
                        {
                            doWriteTrisToMesh = true;
                        }
                    }
                    if (normals)
                    {
                        if (settings.doNorm)
                        {
                            channelsToWrite |= MB_MeshVertexChannelFlags.normal;
                        }
                        else
                        {
                            Debug.LogError("normal flag was set in Apply but MeshBaker didn't generate normals");
                        }
                    }
                    if (tangents)
                    {
                        if (settings.doTan)
                        {
                            channelsToWrite |= MB_MeshVertexChannelFlags.tangent;
                        }
                        else
                        {
                            Debug.LogError("tangent flag was set in Apply but MeshBaker didn't generate tangents");
                        }
                    }
                    if (colors)
                    {
                        if (settings.doCol)
                        {
                            channelsToWrite |= MB_MeshVertexChannelFlags.colors;
                        }
                        else
                        {
                            Debug.LogError("color flag was set in Apply but MeshBaker didn't generate colors");
                        }
                    }
                    if (uvs)
                    {
                        if (settings.doUV)
                        {
                            channelsToWrite |= MB_MeshVertexChannelFlags.uv0;
                        }
                        else
                        {
                            Debug.LogError("uv flag was set in Apply but MeshBaker didn't generate uvs");
                        }
                    }
                    if (uv2)
                    {
                        if (MeshBakerSettingsUtility.DoUV2getDataFromSourceMeshes(ref settings))
                        {
                            channelsToWrite |= MB_MeshVertexChannelFlags.uv2;
                        }
                        else
                        {
                            Debug.LogError("uv2 flag was set in Apply but lightmapping option was set to " + settings.lightmapOption);
                        }
                    }
                    if (uv3)
                    {
                        if (settings.doUV3)
                        {
                            channelsToWrite |= MB_MeshVertexChannelFlags.uv3;
                        }
                        else
                        {
                            Debug.LogError("uv3 flag was set in Apply but MeshBaker didn't generate uv3s");
                        }
                    }
                    if (uv4)
                    {
                        if (settings.doUV4)
                        {
                            channelsToWrite |= MB_MeshVertexChannelFlags.uv4;
                        }
                        else
                        {
                            Debug.LogError("uv4 flag was set in Apply but MeshBaker didn't generate uv4s");
                        }
                    }
                    if (uv5)
                    {
                        if (settings.doUV5)
                        {
                            channelsToWrite |= MB_MeshVertexChannelFlags.uv5;
                        }
                        else
                        {
                            Debug.LogError("uv5 flag was set in Apply but MeshBaker didn't generate uv5s");
                        }
                    }
                    if (uv6)
                    {
                        if (settings.doUV6)
                        {
                            channelsToWrite |= MB_MeshVertexChannelFlags.uv6;
                        }
                        else
                        {
                            Debug.LogError("uv6 flag was set in Apply but MeshBaker didn't generate uv6s");
                        }
                    }
                    if (uv7)
                    {
                        if (settings.doUV7)
                        {
                            channelsToWrite |= MB_MeshVertexChannelFlags.uv7;
                        }
                        else
                        {
                            Debug.LogError("uv7 flag was set in Apply but MeshBaker didn't generate uv7s");
                        }
                    }
                    if (uv8)
                    {
                        if (settings.doUV8)
                        {
                            channelsToWrite |= MB_MeshVertexChannelFlags.uv8;
                        }
                        else
                        {
                            Debug.LogError("uv8 flag was set in Apply but MeshBaker didn't generate uv8s");
                        }
                    }
                    if (bones)
                    {
                        combiner._boneProcessor.ApplySMRdataToMeshToBuffer();
                    }
                    BufferDataFromPreviousBake serializableBufferData;
                    SerializableIntArray[] submeshTrisToUse;
                    int numNonZeroLengthSubmeshes;
                    vatp.AssignBuffersToMesh(_mesh, settings, textureBakeResults, channelsToWrite, doWriteTrisToMesh, settings.assignToMeshCustomizer, combiner.mbDynamicObjectsInCombinedMesh, out serializableBufferData, out submeshTrisToUse, out numNonZeroLengthSubmeshes);
                    vatp.TransferOwnershipOfSerializableBuffersToCombiner(combiner, vatp.channels, serializableBufferData);
                    vatp.Dispose();
                    if ((channelsToWrite & MB_MeshVertexChannelFlags.vertex) == MB_MeshVertexChannelFlags.vertex)
                    {
                        _targetRenderer.transform.position = serializableBufferData.meshVerticesShift;
                    }
                    if (doWriteTrisToMesh)
                    {
                        _UpdateMaterialsOnTargetRenderer(combiner.textureBakeResults, combiner.targetRenderer, submeshTrisToUse, numNonZeroLengthSubmeshes);
                    }
                    bool generatedUV2 = false;
                    if (settings.renderType != MB_RenderType.skinnedMeshRenderer && settings.lightmapOption == MB2_LightmapOptions.generate_new_UV2_layout)
                    {
                        if (uv2GenerationMethod != null)
                        {
                            uv2GenerationMethod(_mesh, settings.uv2UnwrappingParamsHardAngle, settings.uv2UnwrappingParamsPackMargin);
                            if (LOG_LEVEL >= MB2_LogLevel.trace)
                            {
                                Debug.Log("generating new UV2 layout for the combined mesh ");
                            }
                        }
                        else
                        {
                            Debug.LogError("No GenerateUV2Delegate method was supplied. UV2 cannot be generated.");
                        }
                        generatedUV2 = true;
                    }
                    else if (settings.renderType == MB_RenderType.skinnedMeshRenderer && settings.lightmapOption == MB2_LightmapOptions.generate_new_UV2_layout && LOG_LEVEL >= MB2_LogLevel.warn)
                    {
                        Debug.LogWarning("UV2 cannot be generated for SkinnedMeshRenderer objects.");
                    }
                    if (settings.renderType != MB_RenderType.skinnedMeshRenderer && settings.lightmapOption == MB2_LightmapOptions.generate_new_UV2_layout && !generatedUV2)
                    {
                        Debug.LogError("Failed to generate new UV2 layout. Only works in editor.");
                    }
                    if (bones)
                    {
                        combiner._boneProcessor.ApplySMRdataToMesh(combiner, _mesh);
                        combiner._boneProcessor.Dispose();
                        combiner._boneProcessor = null;
                    }
                    if (blendShapesFlag)
                    {
                        combiner._blendShapeProcessor.AssignNewBlendShapesToCombinerIfNecessary();
                        if (settings.smrMergeBlendShapesWithSameNames)
                        {
                            combiner._blendShapeProcessor.ApplyBlendShapeFramesToMeshAndBuildMap_MergeBlendShapesWithTheSameName(combiner._mesh.vertexCount);
                        }
                        else
                        {
                            combiner._blendShapeProcessor.ApplyBlendShapeFramesToMeshAndBuildMap(combiner._mesh.vertexCount);
                        }
                        combiner._blendShapeProcessor.Dispose();
                        combiner._blendShapeProcessor = null;
                    }
                    if (triangles || vertices)
                    {
                        if (LOG_LEVEL >= MB2_LogLevel.trace)
                        {
                            Debug.Log("recalculating bounds on mesh.");
                        }
                        _mesh.RecalculateBounds();
                    }
                    if (settings.optimizeAfterBake && !Application.isPlaying)
                    {
                        MBVersion.OptimizeMesh(_mesh);
                    }
                    combiner._SetLightmapIndexIfPreserveLightmapping(_targetRenderer);
                    if (settings.renderType == MB_RenderType.skinnedMeshRenderer)
                    {
                        if (combiner._mesh.vertexCount == 0)
                        {
                            if (LOG_LEVEL >= MB2_LogLevel.debug)
                            {
                                Debug.Log(" combined mesh had zero vertices. Disabling combined SkinnedMeshRenderer.");
                            }
                            _targetRenderer.enabled = false;
                        }
                        else
                        {
                            _targetRenderer.enabled = true;
                            SkinnedMeshRenderer smr = (SkinnedMeshRenderer)_targetRenderer;
                            bool uwos = smr.updateWhenOffscreen;
                            smr.updateWhenOffscreen = true;
                            smr.updateWhenOffscreen = uwos;
                            smr.sharedMesh = null;
                            smr.sharedMesh = _mesh;
                            smr.bones = combiner.bones;
                            if (LOG_LEVEL >= MB2_LogLevel.debug)
                            {
                                Debug.Log(" Applying bones and mesh to SkinnedMeshRenderer component  numbones: " + combiner.bones.Length);
                            }
                            UpdateSkinnedMeshApproximateBoundsFromBoundsStatic(combiner.objectsInCombinedMesh, smr);
                        }
                    }
                    combiner._boneProcessor = null;
                }
                else
                {
                    Debug.LogError("Need to add objects to this meshbaker before calling Apply or ApplyAll");
                }
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    Debug.Log("Apply Complete time: " + sw.ElapsedMilliseconds + " vertices: " + _mesh.vertexCount);
                }
                combiner._bakeStatus = MeshCombiningStatus.preAddDeleteOrUpdate;
                if (settings.clearBuffersAfterBake)
                {
                    combiner.ClearBuffers();
                }
                return true;
            }

            // PORTED_RVA: 0x8cfed64
            public static bool ApplyShowHide(MB3_MeshCombinerSingle combiner)
            {
                MB_IMeshBakerSettings settings = combiner.settings;
                Renderer _targetRenderer = combiner.targetRenderer;
                bool error = false;
                if (combiner._bakeStatus != MeshCombiningStatus.readyForApply)
                {
                    Debug.LogError("Apply was called when combiner was not in 'readyForApply' state. Did you call AddDelete(), Update() or ShowHide()");
                    error = true;
                }
                if (combiner._vertexAndTriProcessor != null && combiner._vertexAndTriProcessor.IsDisposed() && combiner._vertexAndTriProcessor.IsInitialized())
                {
                    Debug.LogError("Apply was called with bad meshDataBuffer");
                    return false;
                }
                if (error)
                {
                    return false;
                }
                IVertexAndTriangleProcessor vatp = combiner._vertexAndTriProcessor;
                BufferDataFromPreviousBake serializableBufferData = combiner.bufferDataFromPrevious;
                SerializableIntArray[] submeshTrisToUse;
                int numNonZeroLengthSubmeshes;
                vatp.AssignTriangleDataForSubmeshes_ShowHide(combiner._mesh, combiner.mbDynamicObjectsInCombinedMesh, ref serializableBufferData, out submeshTrisToUse, out numNonZeroLengthSubmeshes);
                vatp.TransferOwnershipOfSerializableBuffersToCombiner(combiner, MB_MeshVertexChannelFlags.none, serializableBufferData);
                vatp.Dispose();
                _UpdateMaterialsOnTargetRenderer(combiner.textureBakeResults, combiner.targetRenderer, submeshTrisToUse, numNonZeroLengthSubmeshes);
                if (settings.renderType == MB_RenderType.skinnedMeshRenderer)
                {
                    if (combiner._mesh.vertexCount == 0)
                    {
                        if (combiner.LOG_LEVEL >= MB2_LogLevel.debug)
                        {
                            Debug.Log(" combined mesh had zero vertices. Disabling combined SkinnedMeshRenderer.");
                        }
                        _targetRenderer.enabled = false;
                    }
                    else
                    {
                        _targetRenderer.enabled = true;
                        SkinnedMeshRenderer smr = (SkinnedMeshRenderer)_targetRenderer;
                        bool uwos = smr.updateWhenOffscreen;
                        smr.updateWhenOffscreen = true;
                        smr.updateWhenOffscreen = uwos;
                        smr.sharedMesh = null;
                        smr.sharedMesh = combiner._mesh;
                        smr.bones = combiner.bones;
                        if (combiner.LOG_LEVEL >= MB2_LogLevel.debug)
                        {
                            Debug.Log(" Applying bones and mesh to SkinnedMeshRenderer component  numbones: " + combiner.bones.Length);
                        }
                        UpdateSkinnedMeshApproximateBoundsFromBoundsStatic(combiner.objectsInCombinedMesh, smr);
                    }
                }
                if (combiner.LOG_LEVEL >= MB2_LogLevel.trace)
                {
                    Debug.Log("ApplyShowHide");
                }
                return true;
            }

            // PORTED_RVA: 0x8cff3e0
            public MB_MeshCombinerSingle_SubCombiner()
            {
            }
        }

        public class UVAdjuster_Atlas
        {
            private MB2_TextureBakeResults textureBakeResults;
            private MB2_LogLevel LOG_LEVEL;
            private int[] numTimesMatAppearsInAtlas;
            private MB_MaterialAndUVRect[] matsAndSrcUVRect;
            private bool compareNamesWhenComparingMaterials;

            // PORTED_RVA: 0x8cff3e8
            public UVAdjuster_Atlas(MB2_TextureBakeResults tbr, MB2_LogLevel ll)
            {
                textureBakeResults = tbr;
                LOG_LEVEL = ll;
                matsAndSrcUVRect = textureBakeResults.materialsAndUVRects;
                compareNamesWhenComparingMaterials = false;
                if (MBVersion.IsUsingAddressables() && Application.isPlaying)
                {
                    compareNamesWhenComparingMaterials = true;
                }
                numTimesMatAppearsInAtlas = new int[matsAndSrcUVRect.Length];
                for (int i = 0; i < matsAndSrcUVRect.Length; i++)
                {
                    if (numTimesMatAppearsInAtlas[i] > 1)
                    {
                        continue;
                    }
                    int count = 1;
                    for (int j = i + 1; j < matsAndSrcUVRect.Length; j++)
                    {
                        if (matsAndSrcUVRect[i].material == matsAndSrcUVRect[j].material)
                        {
                            count++;
                        }
                    }
                    numTimesMatAppearsInAtlas[i] = count;
                    if (count > 1)
                    {
                        for (int k = i + 1; k < matsAndSrcUVRect.Length; k++)
                        {
                            if (matsAndSrcUVRect[i].material == matsAndSrcUVRect[k].material)
                            {
                                numTimesMatAppearsInAtlas[k] = count;
                            }
                        }
                    }
                }
            }

            // PORTED_RVA: 0x8cff6a0
            public bool MapSharedMaterialsToAtlasRects(Material[] sharedMaterials, bool checkTargetSubmeshIdxsFromPreviousBake, Mesh m, IMeshChannelsCacheTaggingInterface meshChannelsCache, Dictionary<int, MB_Utility.MeshAnalysisResult[]> meshAnalysisResultsCache, OrderedDictionary sourceMats2submeshIdx_map, GameObject go, MB_DynamicGameObject dgoOut)
            {
                MB_TextureTilingTreatment[] tilingTreatment = new MB_TextureTilingTreatment[sharedMaterials.Length];
                Rect[] uvRects = new Rect[sharedMaterials.Length];
                Rect[] encapsulatingRect = new Rect[sharedMaterials.Length];
                Rect[] sourceMaterialTiling = new Rect[sharedMaterials.Length];
                int[] sliceIdx = new int[sharedMaterials.Length];
                string errorMsg = "";
                for (int i = 0; i < sharedMaterials.Length; i++)
                {
                    object submeshIdxObj = null;
                    foreach (DictionaryEntry entry in sourceMats2submeshIdx_map)
                    {
                        if (IsSameMaterialInTextureBakeResult(sharedMaterials[i], (Material)entry.Key))
                        {
                            submeshIdxObj = (int)entry.Value;
                        }
                    }
                    if (submeshIdxObj == null)
                    {
                        Debug.LogError("Source object " + go.name + " used a material " + sharedMaterials[i] + " that was not in the baked materials.");
                        return false;
                    }
                    int idxInResultMats = (int)submeshIdxObj;
                    if (checkTargetSubmeshIdxsFromPreviousBake && idxInResultMats != dgoOut.targetSubmeshIdxs[i])
                    {
                        Debug.LogError(string.Format("Update failed for object {0}. Material {1} is mapped to a different submesh in the combined mesh than the previous material. This is not supported. Try using AddDelete.", go.name, sharedMaterials[i]));
                        return false;
                    }
                    if (!TryMapMaterialToUVRect(sharedMaterials[i], m, i, idxInResultMats, meshChannelsCache, meshAnalysisResultsCache, out tilingTreatment[i], out uvRects[i], out encapsulatingRect[i], out sourceMaterialTiling[i], out sliceIdx[i], ref errorMsg, LOG_LEVEL))
                    {
                        Debug.LogError(errorMsg);
                        return false;
                    }
                }
                dgoOut.uvRects = uvRects;
                dgoOut.encapsulatingRect = encapsulatingRect;
                dgoOut.sourceMaterialTiling = sourceMaterialTiling;
                dgoOut.textureArraySliceIdx = sliceIdx;
                return true;
            }

            // PORTED_RVA: 0x8cfff10
            public bool IsSameMaterialInTextureBakeResult(Material a, Material b)
            {
                if (a == b)
                {
                    return true;
                }
                if (compareNamesWhenComparingMaterials && a != null && b != null && a.name.Equals(b.name))
                {
                    return true;
                }
                return false;
            }

            // PORTED_RVA: 0x8d00020
            public bool TryMapMaterialToUVRect(Material mat, Mesh m, int submeshIdx, int idxInResultMats, IMeshChannelsCacheTaggingInterface meshChannelCache, Dictionary<int, MB_Utility.MeshAnalysisResult[]> meshAnalysisCache, out MB_TextureTilingTreatment tilingTreatment, out Rect rectInAtlas, out Rect encapsulatingRectOut, out Rect sourceMaterialTilingOut, out int sliceIdx, ref string errorMsg, MB2_LogLevel logLevel)
            {
                if (textureBakeResults.version < MB2_TextureBakeResults.VERSION)
                {
                    textureBakeResults.UpgradeToCurrentVersion(textureBakeResults);
                }
                tilingTreatment = MB_TextureTilingTreatment.unknown;
                if (textureBakeResults.materialsAndUVRects.Length == 0)
                {
                    errorMsg = "The 'Texture Bake Result' needs to be re-baked to be compatible with this version of Mesh Baker. Please re-bake using the MB3_TextureBaker.";
                    rectInAtlas = default(Rect);
                    encapsulatingRectOut = default(Rect);
                    sourceMaterialTilingOut = default(Rect);
                    sliceIdx = -1;
                    return false;
                }
                if (mat == null)
                {
                    rectInAtlas = default(Rect);
                    encapsulatingRectOut = default(Rect);
                    sourceMaterialTilingOut = default(Rect);
                    sliceIdx = -1;
                    errorMsg = string.Format("Mesh {0} Had no material on submesh {1} cannot map to a material in the atlas", m.name, submeshIdx);
                    return false;
                }
                if (submeshIdx >= m.subMeshCount)
                {
                    errorMsg = "Submesh index is greater than the number of submeshes";
                    rectInAtlas = default(Rect);
                    encapsulatingRectOut = default(Rect);
                    sourceMaterialTilingOut = default(Rect);
                    sliceIdx = -1;
                    return false;
                }
                int idx = -1;
                for (int i = 0; i < matsAndSrcUVRect.Length; i++)
                {
                    if (IsSameMaterialInTextureBakeResult(mat, matsAndSrcUVRect[i].material))
                    {
                        idx = i;
                        break;
                    }
                }
                if (idx == -1)
                {
                    rectInAtlas = default(Rect);
                    encapsulatingRectOut = default(Rect);
                    sourceMaterialTilingOut = default(Rect);
                    sliceIdx = -1;
                    errorMsg = string.Format("Material {0} could not be found in the Texture Bake Result", mat.name);
                    return false;
                }
                if (!textureBakeResults.GetConsiderMeshUVs(idxInResultMats, mat))
                {
                    if (numTimesMatAppearsInAtlas[idx] != 1)
                    {
                        Debug.LogError("There is a problem with this TextureBakeResults. FixOutOfBoundsUVs is false and a material appears more than once: " + matsAndSrcUVRect[idx].material + " appears: " + numTimesMatAppearsInAtlas[idx]);
                    }
                    MB_MaterialAndUVRect muvr = matsAndSrcUVRect[idx];
                    rectInAtlas = muvr.atlasRect;
                    tilingTreatment = muvr.tilingTreatment;
                    encapsulatingRectOut = muvr.GetEncapsulatingRect();
                    sourceMaterialTilingOut = muvr.GetMaterialTilingRect();
                    sliceIdx = muvr.textureArraySliceIdx;
                    return true;
                }
                MB_Utility.MeshAnalysisResult[] marArr;
                if (!meshAnalysisCache.TryGetValue(m.GetInstanceID(), out marArr))
                {
                    marArr = new MB_Utility.MeshAnalysisResult[m.subMeshCount];
                    for (int s = 0; s < m.subMeshCount; s++)
                    {
                        meshChannelCache.hasOutOfBoundsUVs(m, ref marArr[s], s);
                    }
                    meshAnalysisCache.Add(m.GetInstanceID(), marArr);
                }
                if (logLevel >= MB2_LogLevel.trace)
                {
                    Debug.Log(string.Format("Trying to find a rectangle in atlas capable of holding tiled sampling rect for mesh {0} using material {1} meshUVrect={2}", m, mat, marArr[submeshIdx].uvRect.ToString("f5")));
                }
                bool found = false;
                for (int k = idx; k < matsAndSrcUVRect.Length; k++)
                {
                    MB_MaterialAndUVRect muvr = matsAndSrcUVRect[k];
                    if (IsSameMaterialInTextureBakeResult(mat, muvr.material))
                    {
                        Rect sourceMaterialTiling = muvr.allPropsUseSameTiling ? muvr.allPropsUseSameTiling_sourceMaterialTiling : new Rect(0f, 0f, 1f, 1f);
                        Rect encapsulatingRect = muvr.allPropsUseSameTiling ? muvr.allPropsUseSameTiling_samplingEncapsulatinRect : muvr.propsUseDifferntTiling_srcUVsamplingRect;
                        if (MB2_TextureBakeResults.IsMeshAndMaterialRectEnclosedByAtlasRect(muvr.tilingTreatment, marArr[submeshIdx].uvRect, sourceMaterialTiling, encapsulatingRect, logLevel))
                        {
                            if (logLevel >= MB2_LogLevel.trace)
                            {
                                Debug.Log("Found rect in atlas capable of containing tiled sampling rect for mesh " + m + " at idx=" + k);
                            }
                            idx = k;
                            found = true;
                            break;
                        }
                    }
                }
                if (found)
                {
                    MB_MaterialAndUVRect muvr = matsAndSrcUVRect[idx];
                    rectInAtlas = muvr.atlasRect;
                    tilingTreatment = muvr.tilingTreatment;
                    encapsulatingRectOut = muvr.GetEncapsulatingRect();
                    sourceMaterialTilingOut = muvr.GetMaterialTilingRect();
                    sliceIdx = muvr.textureArraySliceIdx;
                    return true;
                }
                rectInAtlas = default(Rect);
                encapsulatingRectOut = default(Rect);
                sourceMaterialTilingOut = default(Rect);
                sliceIdx = -1;
                errorMsg = string.Format("Objects To Be Combined mesh {0} uses material {1} on submesh {2}. This material requires a rectangle in the atlas that tiles the texture {3}. However, MeshBaker could not find a rectangle in the atlas that can contain this tiled rectangle.\n\nTo explain in greater detail, suppose there are two meshes:\n\n - A single-brick mesh that uses a small UV rectangle in a brick-wall.png texture.\n - A brick-wall mesh that tiles the same brick-wall.png texture three times.\n\nIf TextureBaker is used to bake a texture atlas that includes only the single-brick mesh (NOT the brick-wall mesh) and the \"considerUVs\" feature is used, then the TextureBaker will copy only the small UV rectangle (the single brick) with the brick-wall.png texture to the texture atlas.\n\nTHE PROBLEM: If one now attempts to use the same atlas in a MeshBaker-bake with the brick-wall-mesh, this will not work because the brick-wall mesh requires more of the brick-wall.png texture than was copied to the atlas. The brick-wall mesh needs the entire brick-wall.png texture tiled three times.\n\nTHE SOLUTION: To resolve this issue, both the \"single-brick mesh\" and the \"brick-wall mesh\" in the original texture bake, then the TextureBaker will copy the entire brick-wall.png to the atlas tiled three times. This atlas rectangle will work for both the single-brick mesh and the brick-wall mesh.", m.name, mat, submeshIdx, marArr[submeshIdx].uvRect.ToString());
                return false;
            }
        }

        public struct VertexAndTriangleProcessor : IVertexAndTriangleProcessor, IDisposable
        {
            private bool _disposed;
            private bool _isInitialized;
            internal MB2_LogLevel LOG_LEVEL;
            public MB_MeshVertexChannelFlags channels
            {
                // PORTED_RVA: 0x8d00b30
                get;
                // PORTED_RVA: 0x8d00b38
                private set;
            }
            private Vector3[] verticies;
            private Vector3[] normals;
            private Vector4[] tangents;
            private Color[] colors;
            private Vector2[] uv0s;
            private float[] uvsSliceIdx;
            private Vector2[] uv2s;
            private Vector2[] uv3s;
            private Vector2[] uv4s;
            private Vector2[] uv5s;
            private Vector2[] uv6s;
            private Vector2[] uv7s;
            private Vector2[] uv8s;
            private SerializableIntArray[] submeshTris;

            // PORTED_RVA: 0x8d00b40
            public void Dispose()
            {
                if (!_disposed)
                {
                    _isInitialized = false;
                    channels = MB_MeshVertexChannelFlags.none;
                    verticies = null;
                    normals = null;
                    tangents = null;
                    colors = null;
                    uv0s = null;
                    uvsSliceIdx = null;
                    uv2s = null;
                    uv3s = null;
                    uv4s = null;
                    uv5s = null;
                    uv6s = null;
                    uv7s = null;
                    uv8s = null;
                    submeshTris = null;
                    _disposed = true;
                }
            }

            // PORTED_RVA: 0x8d00c48
            public bool IsInitialized()
            {
                return _isInitialized;
            }

            // PORTED_RVA: 0x8d00c50
            public bool IsDisposed()
            {
                return _disposed;
            }

            // PORTED_RVA: 0x8d00c58
            public void Init(MB3_MeshCombinerSingle combiner, MB_MeshVertexChannelFlags newChannels, int vertexCount, int[] newSubmeshTrisSize, int uvChannelWithExtraParameter, IMeshChannelsCacheTaggingInterface meshChannelsCache, bool loadDataFromCombinedMesh, MB2_LogLevel logLevel)
            {
                if (loadDataFromCombinedMesh)
                {
                    InitFromMeshCombiner(combiner, newChannels, uvChannelWithExtraParameter);
                }
                else
                {
                    channels = newChannels;
                    if ((channels & MB_MeshVertexChannelFlags.vertex) == MB_MeshVertexChannelFlags.vertex)
                    {
                        verticies = new Vector3[vertexCount];
                    }
                    if ((channels & MB_MeshVertexChannelFlags.normal) == MB_MeshVertexChannelFlags.normal)
                    {
                        normals = new Vector3[vertexCount];
                    }
                    if ((channels & MB_MeshVertexChannelFlags.tangent) == MB_MeshVertexChannelFlags.tangent)
                    {
                        tangents = new Vector4[vertexCount];
                    }
                    if ((channels & MB_MeshVertexChannelFlags.colors) == MB_MeshVertexChannelFlags.colors)
                    {
                        colors = new Color[vertexCount];
                    }
                    if ((channels & MB_MeshVertexChannelFlags.uv0) == MB_MeshVertexChannelFlags.uv0)
                    {
                        uv0s = new Vector2[vertexCount];
                    }
                    if ((channels & MB_MeshVertexChannelFlags.nuvsSliceIdx) == MB_MeshVertexChannelFlags.nuvsSliceIdx)
                    {
                        uvsSliceIdx = new float[vertexCount];
                    }
                    if ((channels & MB_MeshVertexChannelFlags.uv2) == MB_MeshVertexChannelFlags.uv2)
                    {
                        uv2s = new Vector2[vertexCount];
                    }
                    if ((channels & MB_MeshVertexChannelFlags.uv3) == MB_MeshVertexChannelFlags.uv3)
                    {
                        uv3s = new Vector2[vertexCount];
                    }
                    if ((channels & MB_MeshVertexChannelFlags.uv4) == MB_MeshVertexChannelFlags.uv4)
                    {
                        uv4s = new Vector2[vertexCount];
                    }
                    if ((channels & MB_MeshVertexChannelFlags.uv5) == MB_MeshVertexChannelFlags.uv5)
                    {
                        uv5s = new Vector2[vertexCount];
                    }
                    if ((channels & MB_MeshVertexChannelFlags.uv6) == MB_MeshVertexChannelFlags.uv6)
                    {
                        uv6s = new Vector2[vertexCount];
                    }
                    if ((channels & MB_MeshVertexChannelFlags.uv7) == MB_MeshVertexChannelFlags.uv7)
                    {
                        uv7s = new Vector2[vertexCount];
                    }
                    if ((channels & MB_MeshVertexChannelFlags.uv8) == MB_MeshVertexChannelFlags.uv8)
                    {
                        uv8s = new Vector2[vertexCount];
                    }
                    submeshTris = new SerializableIntArray[newSubmeshTrisSize.Length];
                    for (int i = 0; i < newSubmeshTrisSize.Length; i++)
                    {
                        submeshTris[i] = new SerializableIntArray(newSubmeshTrisSize[i]);
                    }
                }
                _isInitialized = true;
            }

            // PORTED_RVA: 0x8d013a4
            public void InitShowHide(MB3_MeshCombinerSingle combiner)
            {
                channels = MB_MeshVertexChannelFlags.none;
                submeshTris = combiner.submeshTris;
                _isInitialized = true;
            }

            // PORTED_RVA: 0x8d010a8
            public void InitFromMeshCombiner(MB3_MeshCombinerSingle combiner, MB_MeshVertexChannelFlags newChannels, int uvChannelWithExtraParameter)
            {
                if (combiner.channelsLastBake != newChannels)
                {
                    if (combiner.channelsLastBake == MB_MeshVertexChannelFlags.none && combiner.verts.Length != 0)
                    {
                        combiner.channelsLastBake = newChannels;
                    }
                    else
                    {
                        Debug.LogError("Shouldn't change channels between bakes. \n" + combiner.channelsLastBake + " \n" + newChannels);
                        newChannels = combiner.channelsLastBake;
                    }
                }
                channels = newChannels;
                if ((channels & MB_MeshVertexChannelFlags.vertex) == MB_MeshVertexChannelFlags.vertex)
                {
                    verticies = combiner.verts;
                }
                if ((channels & MB_MeshVertexChannelFlags.normal) == MB_MeshVertexChannelFlags.normal)
                {
                    normals = combiner.normals;
                }
                if ((channels & MB_MeshVertexChannelFlags.tangent) == MB_MeshVertexChannelFlags.tangent)
                {
                    tangents = combiner.tangents;
                }
                if ((channels & MB_MeshVertexChannelFlags.colors) == MB_MeshVertexChannelFlags.colors)
                {
                    colors = combiner.colors;
                }
                if ((channels & MB_MeshVertexChannelFlags.uv0) == MB_MeshVertexChannelFlags.uv0)
                {
                    uv0s = combiner.uvs;
                }
                if ((channels & MB_MeshVertexChannelFlags.nuvsSliceIdx) == MB_MeshVertexChannelFlags.nuvsSliceIdx)
                {
                    uvsSliceIdx = combiner.uvsSliceIdx;
                }
                if ((channels & MB_MeshVertexChannelFlags.uv2) == MB_MeshVertexChannelFlags.uv2)
                {
                    uv2s = combiner.uv2s;
                }
                if ((channels & MB_MeshVertexChannelFlags.uv3) == MB_MeshVertexChannelFlags.uv3)
                {
                    uv3s = combiner.uv3s;
                }
                if ((channels & MB_MeshVertexChannelFlags.uv4) == MB_MeshVertexChannelFlags.uv4)
                {
                    uv4s = combiner.uv4s;
                }
                if ((channels & MB_MeshVertexChannelFlags.uv5) == MB_MeshVertexChannelFlags.uv5)
                {
                    uv5s = combiner.uv5s;
                }
                if ((channels & MB_MeshVertexChannelFlags.uv6) == MB_MeshVertexChannelFlags.uv6)
                {
                    uv6s = combiner.uv6s;
                }
                if ((channels & MB_MeshVertexChannelFlags.uv7) == MB_MeshVertexChannelFlags.uv7)
                {
                    uv7s = combiner.uv7s;
                }
                if ((channels & MB_MeshVertexChannelFlags.uv8) == MB_MeshVertexChannelFlags.uv8)
                {
                    uv8s = combiner.uv8s;
                }
                submeshTris = combiner.submeshTris;
                _isInitialized = true;
            }

            // PORTED_RVA: 0x8d013d8
            public int GetVertexCount()
            {
                return verticies.Length;
            }

            // PORTED_RVA: 0x8d013f0
            public int GetSubmeshCount()
            {
                return submeshTris.Length;
            }

            // PORTED_RVA: 0x8d01408
            public void TransferOwnershipOfSerializableBuffersToCombiner(MB3_MeshCombinerSingle c, MB_MeshVertexChannelFlags channelsToTransfer, BufferDataFromPreviousBake serializableBufferData)
            {
                c.channelsLastBake = channels;
                if ((channelsToTransfer & MB_MeshVertexChannelFlags.vertex) == MB_MeshVertexChannelFlags.vertex)
                {
                    c.verts = verticies;
                }
                if ((channelsToTransfer & MB_MeshVertexChannelFlags.normal) == MB_MeshVertexChannelFlags.normal)
                {
                    c.normals = normals;
                }
                if ((channelsToTransfer & MB_MeshVertexChannelFlags.tangent) == MB_MeshVertexChannelFlags.tangent)
                {
                    c.tangents = tangents;
                }
                if ((channelsToTransfer & MB_MeshVertexChannelFlags.uv0) == MB_MeshVertexChannelFlags.uv0)
                {
                    c.uvs = uv0s;
                }
                if ((channelsToTransfer & MB_MeshVertexChannelFlags.nuvsSliceIdx) == MB_MeshVertexChannelFlags.nuvsSliceIdx)
                {
                    c.uvsSliceIdx = uvsSliceIdx;
                }
                if ((channelsToTransfer & MB_MeshVertexChannelFlags.uv2) == MB_MeshVertexChannelFlags.uv2)
                {
                    c.uv2s = uv2s;
                }
                if ((channelsToTransfer & MB_MeshVertexChannelFlags.uv3) == MB_MeshVertexChannelFlags.uv3)
                {
                    c.uv3s = uv3s;
                }
                if ((channelsToTransfer & MB_MeshVertexChannelFlags.uv4) == MB_MeshVertexChannelFlags.uv4)
                {
                    c.uv4s = uv4s;
                }
                if ((channelsToTransfer & MB_MeshVertexChannelFlags.uv5) == MB_MeshVertexChannelFlags.uv5)
                {
                    c.uv5s = uv5s;
                }
                if ((channelsToTransfer & MB_MeshVertexChannelFlags.uv6) == MB_MeshVertexChannelFlags.uv6)
                {
                    c.uv6s = uv6s;
                }
                if ((channelsToTransfer & MB_MeshVertexChannelFlags.uv7) == MB_MeshVertexChannelFlags.uv7)
                {
                    c.uv7s = uv7s;
                }
                if ((channelsToTransfer & MB_MeshVertexChannelFlags.uv8) == MB_MeshVertexChannelFlags.uv8)
                {
                    c.uv8s = uv8s;
                }
                if ((channelsToTransfer & MB_MeshVertexChannelFlags.colors) == MB_MeshVertexChannelFlags.colors)
                {
                    c.colors = colors;
                }
                c.submeshTris = submeshTris;
                c.bufferDataFromPrevious = serializableBufferData;
                verticies = null;
                normals = null;
                tangents = null;
                uv0s = null;
                uvsSliceIdx = null;
                uv2s = null;
                uv3s = null;
                uv4s = null;
                uv5s = null;
                uv6s = null;
                uv7s = null;
                uv8s = null;
                colors = null;
                submeshTris = null;
                _isInitialized = false;
            }

            // PORTED_RVA: 0x8d01688
            public void CopyArraysFromPreviousBakeBuffersToNewBuffers(MB_DynamicGameObject dgo, ref IVertexAndTriangleProcessor iOldBuffers, int destStartVertIdx, int triangleIdxAdjustment, int[] targSubmeshTidx, MB2_LogLevel LOG_LEVEL)
            {
                VertexAndTriangleProcessor oldBuffers = (VertexAndTriangleProcessor)iOldBuffers;
                if ((channels & MB_MeshVertexChannelFlags.vertex) == MB_MeshVertexChannelFlags.vertex)
                {
                    Array.Copy(oldBuffers.verticies, dgo.vertIdx, verticies, destStartVertIdx, dgo.numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.normal) == MB_MeshVertexChannelFlags.normal)
                {
                    Array.Copy(oldBuffers.normals, dgo.vertIdx, normals, destStartVertIdx, dgo.numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.tangent) == MB_MeshVertexChannelFlags.tangent)
                {
                    Array.Copy(oldBuffers.tangents, dgo.vertIdx, tangents, destStartVertIdx, dgo.numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv0) == MB_MeshVertexChannelFlags.uv0)
                {
                    Array.Copy(oldBuffers.uv0s, dgo.vertIdx, uv0s, destStartVertIdx, dgo.numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.nuvsSliceIdx) == MB_MeshVertexChannelFlags.nuvsSliceIdx)
                {
                    Array.Copy(oldBuffers.uvsSliceIdx, dgo.vertIdx, uvsSliceIdx, destStartVertIdx, dgo.numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv2) == MB_MeshVertexChannelFlags.uv2)
                {
                    Array.Copy(oldBuffers.uv2s, dgo.vertIdx, uv2s, destStartVertIdx, dgo.numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv3) == MB_MeshVertexChannelFlags.uv3)
                {
                    Array.Copy(oldBuffers.uv3s, dgo.vertIdx, uv3s, destStartVertIdx, dgo.numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv4) == MB_MeshVertexChannelFlags.uv4)
                {
                    Array.Copy(oldBuffers.uv4s, dgo.vertIdx, uv4s, destStartVertIdx, dgo.numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv5) == MB_MeshVertexChannelFlags.uv5)
                {
                    Array.Copy(oldBuffers.uv5s, dgo.vertIdx, uv5s, destStartVertIdx, dgo.numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv6) == MB_MeshVertexChannelFlags.uv6)
                {
                    Array.Copy(oldBuffers.uv6s, dgo.vertIdx, uv6s, destStartVertIdx, dgo.numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv7) == MB_MeshVertexChannelFlags.uv7)
                {
                    Array.Copy(oldBuffers.uv7s, dgo.vertIdx, uv7s, destStartVertIdx, dgo.numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv8) == MB_MeshVertexChannelFlags.uv8)
                {
                    Array.Copy(oldBuffers.uv8s, dgo.vertIdx, uv8s, destStartVertIdx, dgo.numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.colors) == MB_MeshVertexChannelFlags.colors)
                {
                    Array.Copy(oldBuffers.colors, dgo.vertIdx, colors, destStartVertIdx, dgo.numVerts);
                }
                for (int subIdx = 0; subIdx < submeshTris.Length; subIdx++)
                {
                    int[] oldTris = oldBuffers.submeshTris[subIdx].data;
                    int startIdx = dgo.submeshTriIdxs[subIdx];
                    int num = dgo.submeshNumTris[subIdx];
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        MB2_Log.LogDebug("    Adjusting submesh triangles submesh:" + subIdx + " startIdx:" + startIdx + " num:" + num + " nsubmeshTris:" + submeshTris.Length + " targSubmeshTidx:" + targSubmeshTidx.Length, LOG_LEVEL);
                    }
                    for (int i = startIdx; i < startIdx + num; i++)
                    {
                        oldTris[i] -= triangleIdxAdjustment;
                    }
                    Array.Copy(oldTris, startIdx, submeshTris[subIdx].data, targSubmeshTidx[subIdx], num);
                }
            }

            // PORTED_RVA: 0x8d01d78
            public void CopyFromDGOMeshToBuffers(MB_DynamicGameObject dgo, int destStartVertsIdx, MB_MeshVertexChannelFlags channelsToUpdate, bool updateTris, bool updateBWdata, MB_IMeshBakerSettings settings, MB_IMeshCombinerSingle_BoneProcessor boneProcessor, int[] targSubmeshTidx, MB2_TextureBakeResults textureBakeResults, UVAdjuster_Atlas uvAdjuster, MB2_LogLevel LOG_LEVEL, IMeshChannelsCacheTaggingInterface meshChannelCacheParam)
            {
                MeshChannelsCache mcc = (MeshChannelsCache)meshChannelCacheParam;
                bool doVert = (channels & channelsToUpdate & MB_MeshVertexChannelFlags.vertex) == MB_MeshVertexChannelFlags.vertex;
                bool doNorm = (channels & channelsToUpdate & MB_MeshVertexChannelFlags.normal) == MB_MeshVertexChannelFlags.normal;
                bool doTan = (channels & channelsToUpdate & MB_MeshVertexChannelFlags.tangent) == MB_MeshVertexChannelFlags.tangent;
                if (doVert || doNorm || doTan)
                {
                    Vector3[] dgoVerts = doVert ? mcc.GetVertices(dgo._mesh) : null;
                    Vector3[] dgoNorms = doNorm ? mcc.GetNormals(dgo._mesh) : null;
                    Vector4[] dgoTans = doTan ? mcc.GetTangents(dgo._mesh) : null;
                    if (settings.renderType == MB_RenderType.skinnedMeshRenderer)
                    {
                        boneProcessor.CopyVertsNormsTansToBuffers(dgo, settings, destStartVertsIdx, dgoNorms, dgoTans, dgoVerts, normals, tangents, verticies);
                    }
                    else
                    {
                        _LocalToWorld(dgo.gameObject.transform, doNorm, doTan, destStartVertsIdx, dgoVerts, dgoNorms, dgoTans, verticies, normals, tangents);
                    }
                }
                if ((channels & channelsToUpdate & MB_MeshVertexChannelFlags.uv0) == MB_MeshVertexChannelFlags.uv0)
                {
                    _copyAndAdjustUVsFromMesh(textureBakeResults, dgo, dgo._mesh, 0, destStartVertsIdx, uv0s, uvsSliceIdx, mcc, LOG_LEVEL, textureBakeResults);
                }
                if ((channels & channelsToUpdate & MB_MeshVertexChannelFlags.uv2) == MB_MeshVertexChannelFlags.uv2)
                {
                    _CopyAndAdjustUV2FromMesh(settings, mcc, dgo, destStartVertsIdx, LOG_LEVEL);
                }
                if ((channels & channelsToUpdate & MB_MeshVertexChannelFlags.uv3) == MB_MeshVertexChannelFlags.uv3)
                {
                    mcc.GetUVChannel(3, dgo._mesh).CopyTo(uv3s, destStartVertsIdx);
                }
                if ((channels & channelsToUpdate & MB_MeshVertexChannelFlags.uv4) == MB_MeshVertexChannelFlags.uv4)
                {
                    mcc.GetUVChannel(4, dgo._mesh).CopyTo(uv4s, destStartVertsIdx);
                }
                if ((channels & channelsToUpdate & MB_MeshVertexChannelFlags.uv5) == MB_MeshVertexChannelFlags.uv5)
                {
                    mcc.GetUVChannel(5, dgo._mesh).CopyTo(uv5s, destStartVertsIdx);
                }
                if ((channels & channelsToUpdate & MB_MeshVertexChannelFlags.uv6) == MB_MeshVertexChannelFlags.uv6)
                {
                    mcc.GetUVChannel(6, dgo._mesh).CopyTo(uv6s, destStartVertsIdx);
                }
                if ((channels & channelsToUpdate & MB_MeshVertexChannelFlags.uv7) == MB_MeshVertexChannelFlags.uv7)
                {
                    mcc.GetUVChannel(7, dgo._mesh).CopyTo(uv7s, destStartVertsIdx);
                }
                if ((channels & channelsToUpdate & MB_MeshVertexChannelFlags.uv8) == MB_MeshVertexChannelFlags.uv8)
                {
                    mcc.GetUVChannel(8, dgo._mesh).CopyTo(uv8s, destStartVertsIdx);
                }
                if ((channels & channelsToUpdate & MB_MeshVertexChannelFlags.colors) == MB_MeshVertexChannelFlags.colors)
                {
                    mcc.GetColors(dgo._mesh).CopyTo(colors, destStartVertsIdx);
                }
                if (updateBWdata)
                {
                    boneProcessor.UpdateGameObjects_UpdateBWIndexes(dgo);
                }
                if (!updateTris)
                {
                    return;
                }
                for (int i = 0; i < targSubmeshTidx.Length; i++)
                {
                    dgo.submeshTriIdxs[i] = targSubmeshTidx[i];
                }
                for (int i = 0; i < dgo._tmpSubmeshTris.Length; i++)
                {
                    int[] tris = dgo._tmpSubmeshTris[i].data;
                    if (destStartVertsIdx != 0)
                    {
                        for (int j = 0; j < tris.Length; j++)
                        {
                            tris[j] += destStartVertsIdx;
                        }
                    }
                    if (dgo.invertTriangles)
                    {
                        for (int j = 0; j < tris.Length; j += 3)
                        {
                            int tmp = tris[j];
                            tris[j] = tris[j + 1];
                            tris[j + 1] = tmp;
                        }
                    }
                    int targetSubmesh = dgo.targetSubmeshIdxs[i];
                    tris.CopyTo(submeshTris[targetSubmesh].data, targSubmeshTidx[targetSubmesh]);
                    dgo.submeshNumTris[targetSubmesh] += tris.Length;
                    targSubmeshTidx[targetSubmesh] += tris.Length;
                }
            }

            // PORTED_RVA: 0x8d0315c
            public void AssignBuffersToMesh(Mesh mesh, MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, MB_MeshVertexChannelFlags channelsToWriteToMesh, bool doWriteTrisToMesh, IAssignToMeshCustomizer assignToMeshCustomizer, List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, out BufferDataFromPreviousBake serializableBufferData, out SerializableIntArray[] submeshTrisToUse, out int numNonZeroLengthSubmeshes)
            {
                if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.vertex) == MB_MeshVertexChannelFlags.vertex)
                {
                    Vector3[] verts2Write;
                    AdjustVertsToWriteAccordingToPivotPositionIfNecessary(settings.pivotLocationType, settings.renderType, settings.clearBuffersAfterBake, settings.pivotLocation, out serializableBufferData, out verts2Write);
                    mesh.vertices = verts2Write;
                }
                else
                {
                    serializableBufferData = default(BufferDataFromPreviousBake);
                    serializableBufferData.numVertsBaked = mesh.vertexCount;
                    serializableBufferData.meshVerticesShift = Vector3.zero;
                    serializableBufferData.meshVerticiesWereShifted = false;
                }
                if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.normal) == MB_MeshVertexChannelFlags.normal)
                {
                    mesh.normals = normals;
                }
                if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.tangent) == MB_MeshVertexChannelFlags.tangent)
                {
                    mesh.tangents = tangents;
                }
                if (assignToMeshCustomizer == null)
                {
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv0) == MB_MeshVertexChannelFlags.uv0)
                    {
                        MBVersion.MeshAssignUVChannel(0, mesh, uv0s);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv2) == MB_MeshVertexChannelFlags.uv2)
                    {
                        MBVersion.MeshAssignUVChannel(2, mesh, uv2s);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv3) == MB_MeshVertexChannelFlags.uv3)
                    {
                        MBVersion.MeshAssignUVChannel(3, mesh, uv3s);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv4) == MB_MeshVertexChannelFlags.uv4)
                    {
                        MBVersion.MeshAssignUVChannel(4, mesh, uv4s);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv5) == MB_MeshVertexChannelFlags.uv5)
                    {
                        MBVersion.MeshAssignUVChannel(5, mesh, uv5s);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv6) == MB_MeshVertexChannelFlags.uv6)
                    {
                        MBVersion.MeshAssignUVChannel(6, mesh, uv6s);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv7) == MB_MeshVertexChannelFlags.uv7)
                    {
                        MBVersion.MeshAssignUVChannel(7, mesh, uv7s);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv8) == MB_MeshVertexChannelFlags.uv8)
                    {
                        MBVersion.MeshAssignUVChannel(8, mesh, uv8s);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.colors) == MB_MeshVertexChannelFlags.colors)
                    {
                        mesh.colors = colors;
                    }
                }
                else
                {
                    IAssignToMeshCustomizer_SimpleAPI cust = (IAssignToMeshCustomizer_SimpleAPI)assignToMeshCustomizer;
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv0) == MB_MeshVertexChannelFlags.uv0)
                    {
                        cust.meshAssign_UV0(0, settings, textureBakeResults, mesh, uv0s, uvsSliceIdx);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv2) == MB_MeshVertexChannelFlags.uv2)
                    {
                        cust.meshAssign_UV2(2, settings, textureBakeResults, mesh, uv2s, uvsSliceIdx);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv3) == MB_MeshVertexChannelFlags.uv3)
                    {
                        cust.meshAssign_UV3(3, settings, textureBakeResults, mesh, uv3s, uvsSliceIdx);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv4) == MB_MeshVertexChannelFlags.uv4)
                    {
                        cust.meshAssign_UV4(4, settings, textureBakeResults, mesh, uv4s, uvsSliceIdx);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv5) == MB_MeshVertexChannelFlags.uv5)
                    {
                        cust.meshAssign_UV5(5, settings, textureBakeResults, mesh, uv5s, uvsSliceIdx);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv6) == MB_MeshVertexChannelFlags.uv6)
                    {
                        cust.meshAssign_UV6(6, settings, textureBakeResults, mesh, uv6s, uvsSliceIdx);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv7) == MB_MeshVertexChannelFlags.uv7)
                    {
                        cust.meshAssign_UV7(7, settings, textureBakeResults, mesh, uv7s, uvsSliceIdx);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv8) == MB_MeshVertexChannelFlags.uv8)
                    {
                        cust.meshAssign_UV8(8, settings, textureBakeResults, mesh, uv8s, uvsSliceIdx);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.colors) == MB_MeshVertexChannelFlags.colors)
                    {
                        cust.meshAssign_colors(settings, textureBakeResults, mesh, colors, uvsSliceIdx);
                    }
                }
                if (doWriteTrisToMesh)
                {
                    AssignTriangleDataForSubmeshes(mesh, mbDynamicObjectsInCombinedMesh, ref serializableBufferData, out submeshTrisToUse, out numNonZeroLengthSubmeshes);
                }
                else
                {
                    submeshTrisToUse = null;
                    numNonZeroLengthSubmeshes = -1;
                }
            }

            // PORTED_RVA: 0x8d03d44
            public void AssignTriangleDataForSubmeshes(Mesh mesh, List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, ref BufferDataFromPreviousBake serializableBufferData, out SerializableIntArray[] submeshTrisToUse, out int numNonZeroLengthSubmeshes)
            {
                submeshTrisToUse = GetSubmeshTrisWithShowHideApplied(mbDynamicObjectsInCombinedMesh);
                int numIndexes;
                numNonZeroLengthSubmeshes = _NumNonZeroLengthSubmeshTris(submeshTrisToUse, out numIndexes);
                mesh.subMeshCount = numNonZeroLengthSubmeshes;
                int submeshIdx = 0;
                for (int i = 0; i < submeshTrisToUse.Length; i++)
                {
                    if (submeshTrisToUse[i].data.Length != 0)
                    {
                        mesh.SetTriangles(submeshTrisToUse[i].data, submeshIdx);
                        submeshIdx++;
                    }
                }
            }

            // PORTED_RVA: 0x8d0425c
            public void AssignTriangleDataForSubmeshes_ShowHide(Mesh mesh, List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, ref BufferDataFromPreviousBake serializableBufferData, out SerializableIntArray[] submeshTrisToUse, out int numNonZeroLengthSubmeshes)
            {
                AssignTriangleDataForSubmeshes(mesh, mbDynamicObjectsInCombinedMesh, ref serializableBufferData, out submeshTrisToUse, out numNonZeroLengthSubmeshes);
            }

            // PORTED_RVA: 0x8d03a54
            private void AdjustVertsToWriteAccordingToPivotPositionIfNecessary(MB_MeshPivotLocation pivotLocationType, MB_RenderType renderType, bool clearBuffersAfterBake, Vector3 pivotLocation_wld, out BufferDataFromPreviousBake serializableBufferData, out Vector3[] verts2Write)
            {
                verts2Write = verticies;
                serializableBufferData = default(BufferDataFromPreviousBake);
                serializableBufferData.numVertsBaked = verticies.Length;
                if (verticies.Length == 0 || renderType == MB_RenderType.skinnedMeshRenderer)
                {
                    serializableBufferData.meshVerticesShift = Vector3.zero;
                    serializableBufferData.meshVerticiesWereShifted = false;
                    return;
                }
                Vector3 shift;
                if (pivotLocationType == MB_MeshPivotLocation.customLocation)
                {
                    shift = pivotLocation_wld;
                }
                else if (pivotLocationType == MB_MeshPivotLocation.boundsCenter)
                {
                    Vector3 min = verticies[0];
                    Vector3 max = verticies[0];
                    for (int i = 1; i < verticies.Length; i++)
                    {
                        Vector3 v = verticies[i];
                        if (v.x < min.x) min.x = v.x;
                        if (v.y < min.y) min.y = v.y;
                        if (v.z < min.z) min.z = v.z;
                        if (v.x > max.x) max.x = v.x;
                        if (v.y > max.y) max.y = v.y;
                        if (v.z > max.z) max.z = v.z;
                    }
                    shift = (min + max) * 0.5f;
                }
                else if (pivotLocationType == MB_MeshPivotLocation.worldOrigin)
                {
                    serializableBufferData.meshVerticesShift = Vector3.zero;
                    serializableBufferData.meshVerticiesWereShifted = false;
                    return;
                }
                else
                {
                    Debug.LogError("Unsupported Pivot Location Type: " + pivotLocationType);
                    serializableBufferData.numVertsBaked = verticies.Length;
                    serializableBufferData.meshVerticesShift = Vector3.zero;
                    serializableBufferData.meshVerticiesWereShifted = false;
                    return;
                }
                if (!clearBuffersAfterBake)
                {
                    verts2Write = new Vector3[verticies.Length];
                }
                for (int i = 0; i < verticies.Length; i++)
                {
                    verts2Write[i] = verticies[i] - shift;
                }
                serializableBufferData.numVertsBaked = verticies.Length;
                serializableBufferData.meshVerticesShift = shift;
                serializableBufferData.meshVerticiesWereShifted = true;
            }

            // PORTED_RVA: 0x8d041dc
            private static int _NumNonZeroLengthSubmeshTris(SerializableIntArray[] subTris, out int numIndexes)
            {
                numIndexes = 0;
                int count = 0;
                for (int i = 0; i < subTris.Length; i++)
                {
                    if (subTris[i].data.Length > 0)
                    {
                        count++;
                        numIndexes += subTris[i].data.Length;
                    }
                }
                return count;
            }

            // PORTED_RVA: 0x8d0277c
            private void _copyAndAdjustUVsFromMesh(MB2_TextureBakeResults tbr, MB_DynamicGameObject dgo, Mesh mesh, int uvChannel, int vertsIdx, Vector2[] uvsOut, float[] uvsSliceIdx, MeshChannelsCache meshChannelsCache, MB2_LogLevel LOG_LEVEL, MB2_TextureBakeResults textureBakeResults)
            {
                Vector2[] uvs = meshChannelsCache.GetUVChannel(uvChannel, mesh);
                int[] done = new int[uvs.Length];
                for (int i = 0; i < done.Length; i++)
                {
                    done[i] = -1;
                }
                bool hasSharedVerts = false;
                MB2_TextureBakeResults.ResultType resultType = tbr.resultType;
                for (int submeshIdx = 0; submeshIdx < dgo.targetSubmeshIdxs.Length; submeshIdx++)
                {
                    int[] tris = (dgo._tmpSubmeshTris != null) ? dgo._tmpSubmeshTris[submeshIdx].data : mesh.GetTriangles(submeshIdx);
                    int sliceIdx = dgo.textureArraySliceIdx[submeshIdx];
                    int targetSubmeshIdx = dgo.targetSubmeshIdxs[submeshIdx];
                    if (LOG_LEVEL >= MB2_LogLevel.trace)
                    {
                        Debug.Log(string.Format("Build UV transform for mesh {0} submesh {1} encapsulatingRect {2}", dgo.name, submeshIdx, dgo.encapsulatingRect[submeshIdx]));
                    }
                    bool considerMeshUVs = textureBakeResults.GetConsiderMeshUVs(targetSubmeshIdx, dgo.sourceSharedMaterials[submeshIdx]);
                    Rect obUVRect = (dgo.obUVRects != null && dgo.obUVRects.Length != 0) ? dgo.obUVRects[submeshIdx] : new Rect(0f, 0f, 1f, 1f);
                    Rect uvTransform = MB3_TextureCombinerMerging.BuildTransformMeshUV2AtlasRect(considerMeshUVs, dgo.uvRects[submeshIdx], obUVRect, dgo.sourceMaterialTiling[submeshIdx], dgo.encapsulatingRect[submeshIdx]);
                    for (int j = 0; j < tris.Length; j++)
                    {
                        int vidx = tris[j];
                        if (done[vidx] == -1)
                        {
                            done[vidx] = submeshIdx;
                            Vector2 uv = uvs[vidx];
                            uv.x = uvTransform.x + uv.x * uvTransform.width;
                            uv.y = uvTransform.y + uv.y * uvTransform.height;
                            uvsOut[vertsIdx + vidx] = uv;
                            if (resultType == MB2_TextureBakeResults.ResultType.textureArray)
                            {
                                uvsSliceIdx[vertsIdx + vidx] = sliceIdx;
                            }
                        }
                        if (done[vidx] != submeshIdx)
                        {
                            hasSharedVerts = true;
                        }
                    }
                }
                if (hasSharedVerts && LOG_LEVEL >= MB2_LogLevel.warn)
                {
                    Debug.LogWarning(dgo.name + "has submeshes which share verticies. Adjusted uvs may not map correctly in combined atlas.");
                }
                if (LOG_LEVEL >= MB2_LogLevel.trace)
                {
                    Debug.Log(string.Format("_copyAndAdjustUVsFromMesh copied {0} verts", uvs.Length));
                }
            }

            // PORTED_RVA: 0x8d02cd4
            private void _CopyAndAdjustUV2FromMesh(MB_IMeshBakerSettings settings, MeshChannelsCache meshChannelsCache, MB_DynamicGameObject dgo, int vertsIdx, MB2_LogLevel LOG_LEVEL)
            {
                Vector2[] uv2 = meshChannelsCache.GetUVChannel(2, dgo._mesh);
                if (settings.lightmapOption == MB2_LightmapOptions.preserve_current_lightmapping)
                {
                    if (uv2 == null || uv2.Length == 0)
                    {
                        uv2 = meshChannelsCache.GetUVChannel(0, dgo._mesh);
                        if (uv2 == null || uv2.Length == 0)
                        {
                            if (LOG_LEVEL >= MB2_LogLevel.warn)
                            {
                                Debug.LogWarning("Mesh " + dgo._mesh + " didn't have uv2s. Generating uv2s.");
                            }
                            uv2 = meshChannelsCache.GetUv2Modified(dgo._mesh);
                        }
                    }
                    Vector4 lmOffset = dgo.lightmapTilingOffset;
                    for (int i = 0; i < uv2.Length; i++)
                    {
                        Vector2 uv = uv2[i];
                        uv2s[vertsIdx + i] = new Vector2(lmOffset.z + uv.x * lmOffset.x, lmOffset.w + uv.y * lmOffset.y);
                    }
                    if (LOG_LEVEL >= MB2_LogLevel.trace)
                    {
                        Debug.Log("_copyAndAdjustUV2FromMesh copied and modify for preserve current lightmapping " + uv2.Length);
                    }
                }
                else
                {
                    if (uv2 == null || uv2.Length == 0)
                    {
                        if (LOG_LEVEL >= MB2_LogLevel.warn)
                        {
                            Debug.LogWarning("Mesh " + dgo._mesh + " didn't have uv2s. Generating uv2s.");
                        }
                        if (settings.lightmapOption == MB2_LightmapOptions.copy_UV2_unchanged_to_separate_rects && (uv2 == null || uv2.Length == 0))
                        {
                            Debug.LogError("Mesh " + dgo._mesh + " did not have a UV2 channel. Nothing to copy when trying to copy UV2 to separate rects. The combined mesh will not lightmap properly. Try using generate new uv2 layout.");
                        }
                        uv2 = meshChannelsCache.GetUv2Modified(dgo._mesh);
                    }
                    uv2.CopyTo(uv2s, vertsIdx);
                    if (LOG_LEVEL >= MB2_LogLevel.trace)
                    {
                        Debug.Log("_copyAndAdjustUV2FromMesh copied without modifying " + uv2.Length);
                    }
                }
            }

            // PORTED_RVA: 0x8d04260
            public void CopyUV2unchangedToSeparateRects(List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, float uv2UnwrappingParamsPackMargin)
            {
                int padding = Mathf.CeilToInt(uv2UnwrappingParamsPackMargin * 8192f);
                if (padding < 1)
                {
                    padding = 1;
                }
                List<Vector2> uv2Sizes = new List<Vector2>(mbDynamicObjectsInCombinedMesh.Count);
                float[] scales = new float[mbDynamicObjectsInCombinedMesh.Count];
                Rect[] uv2Rects = new Rect[mbDynamicObjectsInCombinedMesh.Count];
                float totalScale = 0f;
                for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
                {
                    MB_DynamicGameObject dgo = mbDynamicObjectsInCombinedMesh[i];
                    float scaleInLightmap = 1f;
                    if (Application.isEditor && dgo._renderer is MeshRenderer)
                    {
                        scaleInLightmap = MBVersion.GetScaleInLightmap((MeshRenderer)dgo._renderer);
                        if (scaleInLightmap <= 0f)
                        {
                            scaleInLightmap = 1f;
                        }
                    }
                    scales[i] = dgo.meshSize.magnitude * scaleInLightmap;
                    totalScale += scales[i];
                }
                for (int i = 0; i < scales.Length; i++)
                {
                    MB_DynamicGameObject dgo = mbDynamicObjectsInCombinedMesh[i];
                    float minX = uv2s[dgo.vertIdx].x;
                    float maxX = minX;
                    float minY = uv2s[dgo.vertIdx].y;
                    float maxY = minY;
                    int endIdx = dgo.vertIdx + dgo.numVerts;
                    for (int j = dgo.vertIdx; j < endIdx; j++)
                    {
                        Vector2 uv = uv2s[j];
                        if (uv.x < minX) minX = uv.x;
                        if (uv.x > maxX) maxX = uv.x;
                        if (uv.y < minY) minY = uv.y;
                        if (uv.y > maxY) maxY = uv.y;
                    }
                    uv2Rects[i] = new Rect(minX, minY, maxX - minX, maxY - minY);
                    scales[i] /= totalScale;
                    uv2Sizes.Add(new Vector2(uv2Rects[i].width * scales[i] * 8192f, uv2Rects[i].height * scales[i] * 8192f));
                }
                MB2_TexturePackerRegular packer = new MB2_TexturePackerRegular();
                packer.atlasMustBePowerOfTwo = false;
                AtlasPackingResult[] rects = packer.GetRects(uv2Sizes, 8192, 8192, padding);
                for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
                {
                    MB_DynamicGameObject dgo = mbDynamicObjectsInCombinedMesh[i];
                    Rect srcRect = uv2Rects[i];
                    Rect dstRect = rects[0].rects[i];
                    int endIdx = dgo.vertIdx + dgo.numVerts;
                    for (int j = dgo.vertIdx; j < endIdx; j++)
                    {
                        uv2s[j] = new Vector2(dstRect.x + (uv2s[j].x - srcRect.x) / srcRect.width * dstRect.width, dstRect.y + (uv2s[j].y - srcRect.y) / srcRect.height * dstRect.height);
                    }
                    if (rects[0].atlasX != rects[0].atlasY)
                    {
                        if (rects[0].atlasX < rects[0].atlasY)
                        {
                            for (int j = dgo.vertIdx; j < endIdx; j++)
                            {
                                uv2s[j].x *= (float)rects[0].atlasX / (float)rects[0].atlasY;
                            }
                        }
                        else
                        {
                            for (int j = dgo.vertIdx; j < endIdx; j++)
                            {
                                uv2s[j].y *= (float)rects[0].atlasY / (float)rects[0].atlasX;
                            }
                        }
                    }
                }
            }

            // PORTED_RVA: 0x8d03e14
            private SerializableIntArray[] GetSubmeshTrisWithShowHideApplied(List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh)
            {
                bool containsHiddenObjects = false;
                for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
                {
                    if (!mbDynamicObjectsInCombinedMesh[i].show)
                    {
                        containsHiddenObjects = true;
                        break;
                    }
                }
                if (!containsHiddenObjects)
                {
                    return submeshTris;
                }
                int[] newSubmeshTrisSize = new int[submeshTris.Length];
                SerializableIntArray[] newSubmeshTris = new SerializableIntArray[submeshTris.Length];
                for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
                {
                    MB_DynamicGameObject dgo = mbDynamicObjectsInCombinedMesh[i];
                    if (dgo.show)
                    {
                        for (int j = 0; j < dgo.submeshNumTris.Length; j++)
                        {
                            newSubmeshTrisSize[j] += dgo.submeshNumTris[j];
                        }
                    }
                }
                for (int i = 0; i < newSubmeshTris.Length; i++)
                {
                    newSubmeshTris[i] = new SerializableIntArray(newSubmeshTrisSize[i]);
                }
                int[] idx = new int[newSubmeshTris.Length];
                for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
                {
                    MB_DynamicGameObject dgo = mbDynamicObjectsInCombinedMesh[i];
                    if (dgo.show)
                    {
                        for (int j = 0; j < submeshTris.Length; j++)
                        {
                            int[] triArr = submeshTris[j].data;
                            int startIdx = dgo.submeshTriIdxs[j];
                            int endIdx = startIdx + dgo.submeshNumTris[j];
                            for (int k = startIdx; k < endIdx; k++)
                            {
                                newSubmeshTris[j].data[idx[j]] = triArr[k];
                                idx[j]++;
                            }
                        }
                    }
                }
                return newSubmeshTris;
            }

            // PORTED_RVA: 0x8d0493c
            public int[] GetTriangleSizes()
            {
                int[] sizes = new int[submeshTris.Length];
                for (int i = 0; i < submeshTris.Length; i++)
                {
                    sizes[i] = submeshTris[i].data.Length;
                }
                return sizes;
            }

            // PORTED_RVA: 0x8d02480
            private void _LocalToWorld(Transform t, bool doNorm, bool doTan, int destStartVertsIdx, Vector3[] dgoMeshVerts, Vector3[] dgoMeshNorms, Vector4[] dgoMeshTans, Vector3[] verticies, Vector3[] normals, Vector4[] tangents)
            {
                Vector3 scale = t.lossyScale;
                if (scale == Vector3.one)
                {
                    _LocalToWorld_TR(t.rotation, t.position, doNorm, doTan, destStartVertsIdx, dgoMeshVerts, dgoMeshNorms, dgoMeshTans, verticies, normals, tangents);
                }
                else if (scale.x > Mathf.Epsilon && scale.y > Mathf.Epsilon && scale.z > Mathf.Epsilon)
                {
                    Matrix4x4 l2w = t.localToWorldMatrix;
                    _LocalToWorldMatrix_TRS(ref l2w, doNorm, doTan, destStartVertsIdx, dgoMeshVerts, dgoMeshNorms, dgoMeshTans, verticies, normals, tangents);
                }
                else
                {
                    _LocalToWorld_TRS(t.rotation, t.position, t.lossyScale, doNorm, doTan, destStartVertsIdx, dgoMeshVerts, dgoMeshNorms, dgoMeshTans, verticies, normals, tangents);
                }
            }

            // PORTED_RVA: 0x8d04c00
            private static void _LocalToWorldMatrix_TRS(ref Matrix4x4 wld_X_local, bool doNorm, bool doTan, int destStartVertsIdx, Vector3[] dgoMeshVerts, Vector3[] dgoMeshNorms, Vector4[] dgoMeshTans, Vector3[] verticies, Vector3[] normals, Vector4[] tangents)
            {
                Matrix4x4 normMat = Matrix4x4.zero;
                if (doNorm || doTan)
                {
                    normMat = wld_X_local;
                    normMat[0, 3] = 0f;
                    normMat[1, 3] = 0f;
                    normMat[2, 3] = 0f;
                    normMat = normMat.inverse.transpose;
                }
                for (int i = 0; i < dgoMeshVerts.Length; i++)
                {
                    int destIdx = destStartVertsIdx + i;
                    verticies[destIdx] = wld_X_local.MultiplyPoint3x4(dgoMeshVerts[i]);
                    if (doNorm)
                    {
                        normals[destIdx] = normMat.MultiplyPoint3x4(dgoMeshNorms[i]).normalized;
                    }
                    if (doTan)
                    {
                        float w = dgoMeshTans[i].w;
                        Vector3 tn = normMat.MultiplyPoint3x4(dgoMeshTans[i]).normalized;
                        tangents[destIdx] = new Vector4(tn.x, tn.y, tn.z, w);
                    }
                }
            }

            // PORTED_RVA: 0x8d049fc
            private static void _LocalToWorld_TR(Quaternion wld_Rot_local, Vector3 position_wld, bool doNorm, bool doTan, int destStartVertsIdx, Vector3[] dgoMeshVerts_local, Vector3[] dgoMeshNorms_local, Vector4[] dgoMeshTans_local, Vector3[] verticies, Vector3[] normals, Vector4[] tangents)
            {
                for (int i = 0; i < dgoMeshVerts_local.Length; i++)
                {
                    int destIdx = destStartVertsIdx + i;
                    verticies[destIdx] = wld_Rot_local * dgoMeshVerts_local[i] + position_wld;
                    if (doNorm)
                    {
                        normals[destIdx] = wld_Rot_local * dgoMeshNorms_local[i];
                    }
                    if (doTan)
                    {
                        Vector4 t = dgoMeshTans_local[i];
                        Vector3 rotT = wld_Rot_local * new Vector3(t.x, t.y, t.z);
                        tangents[destIdx] = new Vector4(rotT.x, rotT.y, rotT.z, t.w);
                    }
                }
            }

            // PORTED_RVA: 0x8d050f8
            private static void _LocalToWorld_TRS(Quaternion wld_Rot_local, Vector3 position_wld, Vector3 scale, bool doNorm, bool doTan, int destStartVertsIdx, Vector3[] dgoMeshVerts_local, Vector3[] dgoMeshNorms_local, Vector4[] dgoMeshTans_local, Vector3[] verticies, Vector3[] normals, Vector4[] tangents)
            {
                Vector3 invScale = Vector3.one;
                if (doNorm || doTan)
                {
                    invScale.x = (scale.x < Mathf.Epsilon) ? 0f : (1f / scale.x);
                    invScale.y = (scale.y < Mathf.Epsilon) ? 0f : (1f / scale.y);
                    invScale.z = (scale.z < Mathf.Epsilon) ? 0f : (1f / scale.z);
                }
                for (int i = 0; i < dgoMeshVerts_local.Length; i++)
                {
                    int destIdx = destStartVertsIdx + i;
                    Vector3 v = dgoMeshVerts_local[i];
                    v.x *= scale.x;
                    v.y *= scale.y;
                    v.z *= scale.z;
                    verticies[destIdx] = wld_Rot_local * v + position_wld;
                    if (doNorm)
                    {
                        Vector3 n = dgoMeshNorms_local[i];
                        n.x *= invScale.x;
                        n.y *= invScale.y;
                        n.z *= invScale.z;
                        n = wld_Rot_local * n;
                        float mag = n.magnitude;
                        normals[destIdx] = (mag > 1e-05f) ? (n / mag) : Vector3.zero;
                    }
                    if (doTan)
                    {
                        Vector4 t = dgoMeshTans_local[i];
                        Vector3 tv = new Vector3(t.x * invScale.x, t.y * invScale.y, t.z * invScale.z);
                        tv = wld_Rot_local * tv;
                        float mag = tv.magnitude;
                        Vector3 tn = (mag > 1e-05f) ? (tv / mag) : Vector3.zero;
                        tangents[destIdx] = new Vector4(tn.x, tn.y, tn.z, t.w);
                    }
                }
            }
        }

        public class MeshChannelsCache_NativeArray : IDisposable, IMeshChannelsCacheTaggingInterface
        {
            private MB2_LogLevel LOG_LEVEL;
            private MB2_LightmapOptions lightmapOption;
            protected Dictionary<int, MeshChannelsNativeArray> meshID2MeshChannels = new Dictionary<int, MeshChannelsNativeArray>();
            private bool _collectedMeshData;
            private bool _disposed;
            private Vector2 _HALF_UV = new Vector2(0.5f, 0.5f);

            // PORTED_RVA: 0x8d05538
            public MeshChannelsCache_NativeArray(MB2_LogLevel ll, MB2_LightmapOptions lo)
            {
                LOG_LEVEL = ll;
                lightmapOption = lo;
            }

            // PORTED_RVA: 0x8d055e0
            public void Dispose()
            {
                Dispose(true);
            }

            // PORTED_RVA: 0x8d055f0
            protected virtual void Dispose(bool disposing)
            {
                if (!_disposed)
                {
                    foreach (MeshChannelsNativeArray value in meshID2MeshChannels.Values)
                    {
                        value.Dispose();
                    }
                    _collectedMeshData = false;
                    _disposed = true;
                }
            }

            // PORTED_RVA: 0x8d05770
            public bool HasCollectedMeshData()
            {
                return _collectedMeshData;
            }

            // PORTED_RVA: 0x8d05778
            public bool hasOutOfBoundsUVs(Mesh m, ref MB_Utility.MeshAnalysisResult mar, int submeshIdx)
            {
                NativeArray<Vector2> uv0RawAsNativeArray = GetUv0RawAsNativeArray(m);
                return MB_Utility.hasOutOfBoundsUVs(uv0RawAsNativeArray, m, ref mar, submeshIdx);
            }

            // PORTED_RVA: 0x8d05838
            internal NativeArray<Vector3> GetVerticiesAsNativeArray(Mesh m)
            {
                MeshChannelsNativeArray value;
                if (!meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out value))
                {
                    Debug.LogError("Could not find mesh in the MeshChannelsCache." + m);
                }
                return value.vertcies_NativeArray;
            }

            // PORTED_RVA: 0x8d05938
            internal NativeArray<Vector3> GetNormalsAsNativeArray(Mesh m)
            {
                MeshChannelsNativeArray value;
                if (!meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out value))
                {
                    Debug.LogError("Could not find mesh in the MeshChannelsCache." + m);
                }
                return value.normals_NativeArray;
            }

            // PORTED_RVA: 0x8d05a38
            internal NativeArray<Vector4> GetTangentsAsNativeArray(Mesh m)
            {
                MeshChannelsNativeArray value;
                if (!meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out value))
                {
                    Debug.LogError("Could not find mesh in the MeshChannelsCache." + m);
                }
                return value.tangents_NativeArray;
            }

            // PORTED_RVA: 0x8d057ac
            internal NativeArray<Vector2> GetUv0RawAsNativeArray(Mesh m)
            {
                MeshChannelsNativeArray value;
                meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out value);
                return value.uv0raw_NativeArray;
            }

            // PORTED_RVA: 0x8d05b38
            internal NativeArray<Vector2> GetUv2ModifiedAsNativeArray(Mesh m)
            {
                MeshChannelsNativeArray value;
                meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out value);
                if (!value.uv2modified_NativeArray.IsCreated)
                {
                    value.uv2modified_NativeArray = new NativeArray<Vector2>(value.vertcies_NativeArray.Length, Allocator.Temp);
                }
                return value.uv2modified_NativeArray;
            }

            // PORTED_RVA: 0x8d05c1c
            internal NativeArray<Vector2> GetUVChannelAsNativeArray(int channel, Mesh m)
            {
                MeshChannelsNativeArray value;
                meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out value);
                switch (channel)
                {
                    case 0:
                        return value.uv0raw_NativeArray;
                    case 2:
                        return value.uv2raw_NativeArray;
                    case 3:
                        return value.uv3_NativeArray;
                    case 4:
                        return value.uv4_NativeArray;
                    case 5:
                        return value.uv5_NativeArray;
                    case 6:
                        return value.uv6_NativeArray;
                    case 7:
                        return value.uv7_NativeArray;
                    case 8:
                        return value.uv8_NativeArray;
                    default:
                        Debug.LogError("Error mesh channel " + channel + " not supported");
                        return default(NativeArray<Vector2>);
                }
            }

            // PORTED_RVA: 0x8d05e10
            internal NativeArray<Color> GetColorsAsNativeArray(Mesh m)
            {
                MeshChannelsNativeArray value;
                meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out value);
                return value.colors_NativeArray;
            }

            // PORTED_RVA: 0x8d05e9c
            public void CollectChannelDataForAllMeshesInList(List<MB_DynamicGameObject> toUpdateDGOs, List<MB_DynamicGameObject> toAddDGOs, MB_MeshVertexChannelFlags newChannels, MB_RenderType renderType, bool doBlendShapes)
            {
                List<MB_DynamicGameObject> list = new List<MB_DynamicGameObject>();
                list.AddRange(toUpdateDGOs);
                list.AddRange(toAddDGOs);
                for (int i = 0; i < list.Count; i++)
                {
                    MB_DynamicGameObject dgo = list[i];
                    Mesh mesh = dgo._mesh;
                    if (!meshID2MeshChannels.ContainsKey(mesh.GetInstanceID()))
                    {
                        MeshChannelsNativeArray mc = new MeshChannelsNativeArray();
                        meshID2MeshChannels.Add(mesh.GetInstanceID(), mc);
                        if ((newChannels & MB_MeshVertexChannelFlags.vertex) == MB_MeshVertexChannelFlags.vertex)
                        {
                            mc.vertcies_NativeArray = new NativeArray<Vector3>(mesh.vertices, Allocator.Temp);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.uv0) == MB_MeshVertexChannelFlags.uv0)
                        {
                            mc.uv0raw_NativeArray = new NativeArray<Vector2>(_getMeshUVs(mesh), Allocator.Temp);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.uv2) == MB_MeshVertexChannelFlags.uv2)
                        {
                            mc.uv2raw_NativeArray = new NativeArray<Vector2>(_getMeshUV2s(mesh, ref mc.uv2modified_NativeArray), Allocator.Temp);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.normal) == MB_MeshVertexChannelFlags.normal)
                        {
                            mc.normals_NativeArray = new NativeArray<Vector3>(_getMeshNormals(mesh), Allocator.Temp);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.tangent) == MB_MeshVertexChannelFlags.tangent)
                        {
                            mc.tangents_NativeArray = new NativeArray<Vector4>(_getMeshTangents(mesh), Allocator.Temp);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.uv3) == MB_MeshVertexChannelFlags.uv3)
                        {
                            mc.uv3_NativeArray = new NativeArray<Vector2>(MBVersion.GetMeshChannel(3, mesh, LOG_LEVEL), Allocator.Temp);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.uv4) == MB_MeshVertexChannelFlags.uv4)
                        {
                            mc.uv4_NativeArray = new NativeArray<Vector2>(MBVersion.GetMeshChannel(4, mesh, LOG_LEVEL), Allocator.Temp);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.uv5) == MB_MeshVertexChannelFlags.uv5)
                        {
                            mc.uv5_NativeArray = new NativeArray<Vector2>(MBVersion.GetMeshChannel(5, mesh, LOG_LEVEL), Allocator.Temp);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.uv6) == MB_MeshVertexChannelFlags.uv6)
                        {
                            mc.uv6_NativeArray = new NativeArray<Vector2>(MBVersion.GetMeshChannel(6, mesh, LOG_LEVEL), Allocator.Temp);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.uv7) == MB_MeshVertexChannelFlags.uv7)
                        {
                            mc.uv7_NativeArray = new NativeArray<Vector2>(MBVersion.GetMeshChannel(7, mesh, LOG_LEVEL), Allocator.Temp);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.uv8) == MB_MeshVertexChannelFlags.uv8)
                        {
                            mc.uv8_NativeArray = new NativeArray<Vector2>(MBVersion.GetMeshChannel(8, mesh, LOG_LEVEL), Allocator.Temp);
                        }
                        if ((newChannels & MB_MeshVertexChannelFlags.colors) == MB_MeshVertexChannelFlags.colors)
                        {
                            mc.colors_NativeArray = new NativeArray<Color>(_getMeshColors(mesh), Allocator.Temp);
                        }
                        if (renderType == MB_RenderType.skinnedMeshRenderer)
                        {
                            bool isSkinnedMeshWithBones = false;
                            Renderer renderer = dgo._renderer;
                            if (mc.bindPoses == null || mc.bindPoses.Count == 0)
                            {
                                _getBindPoses(renderer, mc.bindPoses, out isSkinnedMeshWithBones);
                                _getBoneWeightData(ref mc.boneWeightData, renderer, mc.bindPoses.Count, isSkinnedMeshWithBones);
                            }
                            if (doBlendShapes)
                            {
                                MBBlendShape[] shapes = new MBBlendShape[mesh.blendShapeCount];
                                int vertexCount = mesh.vertexCount;
                                for (int j = 0; j < shapes.Length; j++)
                                {
                                    MBBlendShape shape = shapes[j] = new MBBlendShape();
                                    shape.frames = new MBBlendShapeFrame[MBVersion.GetBlendShapeFrameCount(mesh, j)];
                                    shape.name = mesh.GetBlendShapeName(j);
                                    shape.indexInSource = j;
                                    shape.gameObjectID = dgo.instanceID;
                                    shape.gameObject = dgo.gameObject;
                                    for (int k = 0; k < shape.frames.Length; k++)
                                    {
                                        MBBlendShapeFrame frame = shape.frames[k] = new MBBlendShapeFrame();
                                        frame.frameWeight = MBVersion.GetBlendShapeFrameWeight(mesh, j, k);
                                        frame.vertices = new Vector3[vertexCount];
                                        frame.normals = new Vector3[vertexCount];
                                        frame.tangents = new Vector3[vertexCount];
                                        MBVersion.GetBlendShapeFrameVertices(mesh, j, k, frame.vertices, frame.normals, frame.tangents);
                                    }
                                }
                                mc.blendShapes = shapes;
                            }
                        }
                    }
                }
                _collectedMeshData = true;
            }

            // PORTED_RVA: 0x8d076e0
            internal List<Matrix4x4> GetBindposes(Renderer r, out bool isSkinnedMeshWithBones)
            {
                Mesh mesh = MB_Utility.GetMesh(r.gameObject);
                MeshChannelsNativeArray value;
                meshID2MeshChannels.TryGetValue(mesh.GetInstanceID(), out value);
                if (r is SkinnedMeshRenderer)
                {
                    isSkinnedMeshWithBones = value.bindPoses.Count > 0;
                }
                else
                {
                    isSkinnedMeshWithBones = false;
                }
                return value.bindPoses;
            }

            // PORTED_RVA: 0x8d077fc
            internal BoneWeightDataForMesh GetBoneWeightData(Renderer r, int numbones, bool isSkinnedMeshWithBones)
            {
                Mesh mesh = MB_Utility.GetMesh(r.gameObject);
                MeshChannelsNativeArray value;
                meshID2MeshChannels.TryGetValue(mesh.GetInstanceID(), out value);
                return value.boneWeightData;
            }

            // PORTED_RVA: 0x8d078b4
            public MBBlendShape[] GetBlendShapes(Mesh m, int gameObjectID, GameObject gameObject)
            {
                MeshChannelsNativeArray value;
                meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out value);
                MBBlendShape[] array = new MBBlendShape[value.blendShapes.Length];
                for (int i = 0; i < array.Length; i++)
                {
                    array[i] = new MBBlendShape();
                    array[i].name = value.blendShapes[i].name;
                    array[i].indexInSource = value.blendShapes[i].indexInSource;
                    array[i].frames = value.blendShapes[i].frames;
                    array[i].gameObjectID = gameObjectID;
                    array[i].gameObject = gameObject;
                }
                return array;
            }

            // PORTED_RVA: 0x8d06df0
            private Color[] _getMeshColors(Mesh m)
            {
                Color[] colors = m.colors;
                if (colors.Length == 0)
                {
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        MB2_Log.LogDebug("Mesh " + m + " has no colors. Generating");
                    }
                    if (LOG_LEVEL >= MB2_LogLevel.warn)
                    {
                        Debug.LogWarning("Mesh " + m + " didn't have colors. Generating an array of white colors");
                    }
                    colors = new Color[m.vertexCount];
                    for (int i = 0; i < colors.Length; i++)
                    {
                        colors[i] = Color.white;
                    }
                }
                return colors;
            }

            // PORTED_RVA: 0x8d06938
            private Vector3[] _getMeshNormals(Mesh m)
            {
                Vector3[] normals = m.normals;
                if (normals.Length == 0)
                {
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        MB2_Log.LogDebug("Mesh " + m + " has no normals. Generating");
                    }
                    if (LOG_LEVEL >= MB2_LogLevel.warn)
                    {
                        Debug.LogWarning("Mesh " + m + " didn't have normals. Generating normals.");
                    }
                    Mesh tempMesh = UnityEngine.Object.Instantiate(m);
                    tempMesh.RecalculateNormals();
                    normals = tempMesh.normals;
                    MB_Utility.Destroy(tempMesh);
                }
                return normals;
            }

            // PORTED_RVA: 0x8d06b64
            private Vector4[] _getMeshTangents(Mesh m)
            {
                Vector4[] tangents = m.tangents;
                if (tangents.Length == 0)
                {
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        MB2_Log.LogDebug("Mesh " + m + " has no tangents. Generating");
                    }
                    if (LOG_LEVEL >= MB2_LogLevel.warn)
                    {
                        Debug.LogWarning("Mesh " + m + " didn't have tangents. Generating tangents.");
                    }
                    Vector3[] vertices = m.vertices;
                    NativeArray<Vector2> uv0Raw = GetUv0Raw(m);
                    Vector3[] normals = _getMeshNormals(m);
                    tangents = new Vector4[m.vertexCount];
                    for (int i = 0; i < m.subMeshCount; i++)
                    {
                        int[] triangles = m.GetTriangles(i);
                        _generateTangents(triangles, vertices, uv0Raw, normals, tangents);
                    }
                }
                return tangents;
            }

            // PORTED_RVA: 0x8d0679c
            private Vector2[] _getMeshUVs(Mesh m)
            {
                Vector2[] uv = m.uv;
                if (uv.Length == 0)
                {
                    uv = new Vector2[m.vertexCount];
                    for (int i = 0; i < uv.Length; i++)
                    {
                        uv[i] = _HALF_UV;
                    }
                }
                return uv;
            }

            // PORTED_RVA: 0x8d0685c
            private Vector2[] _getMeshUV2s(Mesh m, ref NativeArray<Vector2> uv2modified)
            {
                Vector2[] uv2 = m.uv2;
                if (uv2.Length == 0)
                {
                    uv2modified = new NativeArray<Vector2>(m.vertexCount, Allocator.TempJob);
                    for (int i = 0; i < uv2modified.Length; i++)
                    {
                        uv2modified[i] = _HALF_UV;
                    }
                }
                return uv2;
            }

            // PORTED_RVA: 0x8d07018
            private static void _getBindPoses(Renderer r, List<Matrix4x4> poses, out bool isSkinnedMeshWithBones)
            {
                poses.Clear();
                isSkinnedMeshWithBones = r is SkinnedMeshRenderer;
                if (r is SkinnedMeshRenderer)
                {
                    Mesh mesh = MB_Utility.GetMesh(r.gameObject);
                    mesh.GetBindposes(poses);
                    if (poses.Count == 0)
                    {
                        if (mesh.blendShapeCount > 0)
                        {
                            isSkinnedMeshWithBones = false;
                        }
                        else
                        {
                            Debug.LogError("Skinned mesh " + r + " had no bindposes AND no blend shapes");
                        }
                    }
                }
                if (r is MeshRenderer || (r is SkinnedMeshRenderer && !isSkinnedMeshWithBones))
                {
                    poses.Clear();
                    poses.Add(Matrix4x4.identity);
                }
                if (poses.Count == 0)
                {
                    Debug.LogError("Could not _getBindPoses. Object does not have a renderer");
                }
            }

            // PORTED_RVA: 0x8d07364
            private static void _getBoneWeightData(ref BoneWeightDataForMesh bwd, Renderer r, int numBones, bool isSkinnedMeshWithBones)
            {
                if (isSkinnedMeshWithBones)
                {
                    Mesh sharedMesh = ((SkinnedMeshRenderer)r).sharedMesh;
                    bwd.initialized = true;
                    bwd.weMustDispose = false;
                    bwd.bonesPerVertex = sharedMesh.GetBonesPerVertex();
                    bwd.boneWeights = sharedMesh.GetAllBoneWeights();
                }
                else if (r is MeshRenderer || r is SkinnedMeshRenderer)
                {
                    Mesh mesh = MB_Utility.GetMesh(r.gameObject);
                    bwd.initialized = true;
                    bwd.weMustDispose = true;
                    bwd.boneWeights = new NativeArray<BoneWeight1>(mesh.vertexCount, Allocator.Temp);
                    bwd.bonesPerVertex = new NativeArray<byte>(mesh.vertexCount, Allocator.Temp);
                    BoneWeight1 bw = default(BoneWeight1);
                    bw.boneIndex = 0;
                    bw.weight = 1f;
                    for (int i = 0; i < mesh.vertexCount; i++)
                    {
                        bwd.bonesPerVertex[i] = 1;
                        bwd.boneWeights[i] = bw;
                    }
                }
                else
                {
                    Debug.LogError("Could not _getBoneWeights. Object does not have a renderer");
                }
                bwd.UsedBoneIdxsInSrcMesh = new bool[numBones];
                for (int i = 0; i < bwd.boneWeights.Length; i++)
                {
                    bwd.UsedBoneIdxsInSrcMesh[bwd.boneWeights[i].boneIndex] = true;
                }
                bwd.numUsedbones = 0;
                for (int i = 0; i < bwd.UsedBoneIdxsInSrcMesh.Length; i++)
                {
                    if (bwd.UsedBoneIdxsInSrcMesh[i])
                    {
                        bwd.numUsedbones++;
                    }
                }
            }

            // PORTED_RVA: 0x8d07ae4
            internal NativeArray<Vector2> GetUv0Raw(Mesh m)
            {
                MeshChannelsNativeArray value;
                meshID2MeshChannels.TryGetValue(m.GetInstanceID(), out value);
                return value.uv0raw_NativeArray;
            }

            // PORTED_RVA: 0x8d07b70
            private void _generateTangents(int[] triangles, Vector3[] verts, NativeArray<Vector2> uvs, Vector3[] normals, Vector4[] outTangents)
            {
                int triangleCount = triangles.Length;
                int vertexCount = verts.Length;
                Vector3[] tan1 = new Vector3[vertexCount];
                Vector3[] tan2 = new Vector3[vertexCount];
                for (int i = 0; i < triangleCount; i += 3)
                {
                    int i1 = triangles[i];
                    int i2 = triangles[i + 1];
                    int i3 = triangles[i + 2];
                    Vector3 v1 = verts[i1];
                    Vector3 v2 = verts[i2];
                    Vector3 v3 = verts[i3];
                    Vector2 w1 = uvs[i1];
                    Vector2 w2 = uvs[i2];
                    Vector2 w3 = uvs[i3];
                    float x1 = v2.x - v1.x;
                    float x2 = v3.x - v1.x;
                    float y1 = v2.y - v1.y;
                    float y2 = v3.y - v1.y;
                    float z1 = v2.z - v1.z;
                    float z2 = v3.z - v1.z;
                    float s1 = w2.x - w1.x;
                    float s2 = w3.x - w1.x;
                    float t1 = w2.y - w1.y;
                    float t2 = w3.y - w1.y;
                    float div = s1 * t2 - s2 * t1;
                    if (div == 0f)
                    {
                        Debug.LogError("Could not compute tangents. All UVs need to form a valid triangles in UV space. If any UV triangles are collapsed, tangents cannot be generated.");
                        return;
                    }
                    float r = 1f / div;
                    Vector3 sdir = new Vector3((t2 * x1 - t1 * x2) * r, (t2 * y1 - t1 * y2) * r, (t2 * z1 - t1 * z2) * r);
                    Vector3 tdir = new Vector3((s1 * x2 - s2 * x1) * r, (s1 * y2 - s2 * y1) * r, (s1 * z2 - s2 * z1) * r);
                    tan1[i1] += sdir;
                    tan1[i2] += sdir;
                    tan1[i3] += sdir;
                    tan2[i1] += tdir;
                    tan2[i2] += tdir;
                    tan2[i3] += tdir;
                }
                for (int i = 0; i < vertexCount; i++)
                {
                    Vector3 n = normals[i];
                    Vector3 t = tan1[i];
                    Vector3 normalized = (t - n * Vector3.Dot(n, t)).normalized;
                    outTangents[i] = new Vector4(normalized.x, normalized.y, normalized.z, 0f);
                    outTangents[i].w = (Vector3.Dot(Vector3.Cross(n, t), tan2[i]) < 0f) ? -1f : 1f;
                }
            }
        }

        public class MeshChannelsNativeArray : IDisposable
        {
            private bool _disposed;
            public NativeArray<Vector3> vertcies_NativeArray;
            public NativeArray<Vector3> normals_NativeArray;
            public NativeArray<Vector4> tangents_NativeArray;
            public NativeArray<Color> colors_NativeArray;
            public NativeArray<Vector2> uv0raw_NativeArray;
            public NativeArray<Vector2> uv0modified_NativeArray;
            public NativeArray<Vector2> uv2raw_NativeArray;
            public NativeArray<Vector2> uv2modified_NativeArray;
            public NativeArray<Vector2> uv3_NativeArray;
            public NativeArray<Vector2> uv4_NativeArray;
            public NativeArray<Vector2> uv5_NativeArray;
            public NativeArray<Vector2> uv6_NativeArray;
            public NativeArray<Vector2> uv7_NativeArray;
            public NativeArray<Vector2> uv8_NativeArray;
            public List<Matrix4x4> bindPoses = new List<Matrix4x4>(128);
            public BoneWeightDataForMesh boneWeightData;
            public MBBlendShape[] blendShapes;

            // PORTED_RVA: 0x8d05760
            public void Dispose()
            {
                Dispose(true);
            }

            // PORTED_RVA: 0x8d08098
            protected virtual void Dispose(bool disposing)
            {
                if (!_disposed)
                {
                    _disposed = true;
                    boneWeightData.Dispose();
                    if (vertcies_NativeArray.IsCreated)
                    {
                        vertcies_NativeArray.Dispose();
                    }
                    if (normals_NativeArray.IsCreated)
                    {
                        normals_NativeArray.Dispose();
                    }
                    if (tangents_NativeArray.IsCreated)
                    {
                        tangents_NativeArray.Dispose();
                    }
                    if (colors_NativeArray.IsCreated)
                    {
                        colors_NativeArray.Dispose();
                    }
                    if (uv0raw_NativeArray.IsCreated)
                    {
                        uv0raw_NativeArray.Dispose();
                    }
                    if (uv0modified_NativeArray.IsCreated)
                    {
                        uv0modified_NativeArray.Dispose();
                    }
                    if (uv2raw_NativeArray.IsCreated)
                    {
                        uv2raw_NativeArray.Dispose();
                    }
                    if (uv2modified_NativeArray.IsCreated)
                    {
                        uv2modified_NativeArray.Dispose();
                    }
                    if (uv3_NativeArray.IsCreated)
                    {
                        uv3_NativeArray.Dispose();
                    }
                    if (uv4_NativeArray.IsCreated)
                    {
                        uv4_NativeArray.Dispose();
                    }
                    if (uv5_NativeArray.IsCreated)
                    {
                        uv5_NativeArray.Dispose();
                    }
                    if (uv6_NativeArray.IsCreated)
                    {
                        uv6_NativeArray.Dispose();
                    }
                    if (uv7_NativeArray.IsCreated)
                    {
                        uv7_NativeArray.Dispose();
                    }
                    if (uv8_NativeArray.IsCreated)
                    {
                        uv8_NativeArray.Dispose();
                    }
                }
            }

            // PORTED_RVA: 0x8d06710
            public MeshChannelsNativeArray()
            {
            }
        }

        public struct MB_MeshCombinerSingle_MeshNativeArrayHelper
        {
            public unsafe struct SIZER_4
            {
                public fixed byte data[4];
            }

            public unsafe struct SIZER_8
            {
                public fixed byte data[8];
            }

            public unsafe struct SIZER_12
            {
                public fixed byte data[12];
            }

            public unsafe struct SIZER_16
            {
                public fixed byte data[16];
            }

            public unsafe struct SIZER_20
            {
                public fixed byte data[20];
            }

            public unsafe struct SIZER_24
            {
                public fixed byte data[24];
            }

            public unsafe struct SIZER_28
            {
                public fixed byte data[28];
            }

            public unsafe struct SIZER_32
            {
                public fixed byte data[32];
            }

            public unsafe struct SIZER_36
            {
                public fixed byte data[36];
            }

            public unsafe struct SIZER_40
            {
                public fixed byte data[40];
            }

            public unsafe struct SIZER_44
            {
                public fixed byte data[44];
            }

            public unsafe struct SIZER_48
            {
                public fixed byte data[48];
            }

            public unsafe struct SIZER_52
            {
                public fixed byte data[52];
            }

            public unsafe struct SIZER_56
            {
                public fixed byte data[56];
            }

            public unsafe struct SIZER_60
            {
                public fixed byte data[60];
            }

            public unsafe struct SIZER_64
            {
                public fixed byte data[64];
            }

            public unsafe struct SIZER_68
            {
                public fixed byte data[68];
            }

            public unsafe struct SIZER_72
            {
                public fixed byte data[72];
            }

            public unsafe struct SIZER_76
            {
                public fixed byte data[72];
            }

            public unsafe struct SIZER_80
            {
                public fixed byte data[80];
            }

            public unsafe struct SIZER_84
            {
                public fixed byte data[84];
            }

            public unsafe struct SIZER_88
            {
                public fixed byte data[88];
            }

            public unsafe struct SIZER_92
            {
                public fixed byte data[92];
            }

            public unsafe struct SIZER_96
            {
                public fixed byte data[96];
            }

            public unsafe struct SIZER_100
            {
                public fixed byte data[100];
            }

            public unsafe struct SIZER_104
            {
                public fixed byte data[104];
            }

            public unsafe struct SIZER_108
            {
                public fixed byte data[108];
            }

            public unsafe struct SIZER_112
            {
                public fixed byte data[112];
            }

            public unsafe struct SIZER_116
            {
                public fixed byte data[116];
            }

            public unsafe struct SIZER_120
            {
                public fixed byte data[120];
            }

            public unsafe struct SIZER_124
            {
                public fixed byte data[124];
            }

            public unsafe struct SIZER_128
            {
                public fixed byte data[128];
            }

            public unsafe struct SIZER_132
            {
                public fixed byte data[132];
            }

            public unsafe struct SIZER_136
            {
                public fixed byte data[136];
            }

            public unsafe struct SIZER_140
            {
                public fixed byte data[140];
            }

            public unsafe struct SIZER_144
            {
                public fixed byte data[144];
            }

            public unsafe struct SIZER_148
            {
                public fixed byte data[148];
            }

            public unsafe struct SIZER_152
            {
                public fixed byte data[152];
            }

            private static Type[] _TypeForStride;

            // PORTED_RVA: 0x8d0db50
            static MB_MeshCombinerSingle_MeshNativeArrayHelper()
            {
                _TypeForStride = new Type[153];
                _TypeForStride[4] = typeof(SIZER_4);
                _TypeForStride[8] = typeof(SIZER_8);
                _TypeForStride[12] = typeof(SIZER_12);
                _TypeForStride[16] = typeof(SIZER_16);
                _TypeForStride[20] = typeof(SIZER_20);
                _TypeForStride[24] = typeof(SIZER_24);
                _TypeForStride[28] = typeof(SIZER_28);
                _TypeForStride[32] = typeof(SIZER_32);
                _TypeForStride[36] = typeof(SIZER_36);
                _TypeForStride[40] = typeof(SIZER_40);
                _TypeForStride[44] = typeof(SIZER_44);
                _TypeForStride[48] = typeof(SIZER_48);
                _TypeForStride[52] = typeof(SIZER_52);
                _TypeForStride[56] = typeof(SIZER_56);
                _TypeForStride[60] = typeof(SIZER_60);
                _TypeForStride[64] = typeof(SIZER_64);
                _TypeForStride[68] = typeof(SIZER_68);
                _TypeForStride[72] = typeof(SIZER_72);
                _TypeForStride[76] = typeof(SIZER_76);
                _TypeForStride[80] = typeof(SIZER_80);
                _TypeForStride[84] = typeof(SIZER_84);
                _TypeForStride[88] = typeof(SIZER_88);
                _TypeForStride[92] = typeof(SIZER_92);
                _TypeForStride[96] = typeof(SIZER_96);
                _TypeForStride[100] = typeof(SIZER_100);
                _TypeForStride[104] = typeof(SIZER_104);
                _TypeForStride[108] = typeof(SIZER_108);
                _TypeForStride[112] = typeof(SIZER_112);
                _TypeForStride[116] = typeof(SIZER_116);
                _TypeForStride[120] = typeof(SIZER_120);
                _TypeForStride[124] = typeof(SIZER_124);
                _TypeForStride[128] = typeof(SIZER_128);
                _TypeForStride[132] = typeof(SIZER_132);
                _TypeForStride[136] = typeof(SIZER_136);
                _TypeForStride[140] = typeof(SIZER_140);
                _TypeForStride[144] = typeof(SIZER_144);
                _TypeForStride[148] = typeof(SIZER_148);
                _TypeForStride[152] = typeof(SIZER_152);
            }

            // PORTED_RVA: 0x8d082d0
            [Preserve]
            public void _ENSURE_IL2CPP_CREATES_NECESSARY_CODE(ref Mesh.MeshData m)
            {
                Debug.LogError("This should never be called directly. It is only here to ensure these methodes are generated by the il2cpp compiler and not stripped so that they can be found by reflection.");
                NativeSlice<SIZER_4> s4 = new NativeSlice<SIZER_4>(m.GetVertexData<SIZER_4>());
                s4.SliceWithStride<Vector2>(0);
                s4.SliceWithStride<Vector3>(0);
                s4.SliceWithStride<Vector4>(0);
                s4.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_8> s8 = new NativeSlice<SIZER_8>(m.GetVertexData<SIZER_8>());
                s8.SliceWithStride<Vector2>(0);
                s8.SliceWithStride<Vector3>(0);
                s8.SliceWithStride<Vector4>(0);
                s8.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_12> s12 = new NativeSlice<SIZER_12>(m.GetVertexData<SIZER_12>());
                s12.SliceWithStride<Vector2>(0);
                s12.SliceWithStride<Vector3>(0);
                s12.SliceWithStride<Vector4>(0);
                s12.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_16> s16 = new NativeSlice<SIZER_16>(m.GetVertexData<SIZER_16>());
                s16.SliceWithStride<Vector2>(0);
                s16.SliceWithStride<Vector3>(0);
                s16.SliceWithStride<Vector4>(0);
                s16.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_20> s20 = new NativeSlice<SIZER_20>(m.GetVertexData<SIZER_20>());
                s20.SliceWithStride<Vector2>(0);
                s20.SliceWithStride<Vector3>(0);
                s20.SliceWithStride<Vector4>(0);
                s20.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_24> s24 = new NativeSlice<SIZER_24>(m.GetVertexData<SIZER_24>());
                s24.SliceWithStride<Vector2>(0);
                s24.SliceWithStride<Vector3>(0);
                s24.SliceWithStride<Vector4>(0);
                s24.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_28> s28 = new NativeSlice<SIZER_28>(m.GetVertexData<SIZER_28>());
                s28.SliceWithStride<Vector2>(0);
                s28.SliceWithStride<Vector3>(0);
                s28.SliceWithStride<Vector4>(0);
                s28.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_32> s32 = new NativeSlice<SIZER_32>(m.GetVertexData<SIZER_32>());
                s32.SliceWithStride<Vector2>(0);
                s32.SliceWithStride<Vector3>(0);
                s32.SliceWithStride<Vector4>(0);
                s32.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_36> s36 = new NativeSlice<SIZER_36>(m.GetVertexData<SIZER_36>());
                s36.SliceWithStride<Vector2>(0);
                s36.SliceWithStride<Vector3>(0);
                s36.SliceWithStride<Vector4>(0);
                s36.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_40> s40 = new NativeSlice<SIZER_40>(m.GetVertexData<SIZER_40>());
                s40.SliceWithStride<Vector2>(0);
                s40.SliceWithStride<Vector3>(0);
                s40.SliceWithStride<Vector4>(0);
                s40.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_44> s44 = new NativeSlice<SIZER_44>(m.GetVertexData<SIZER_44>());
                s44.SliceWithStride<Vector2>(0);
                s44.SliceWithStride<Vector3>(0);
                s44.SliceWithStride<Vector4>(0);
                s44.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_48> s48 = new NativeSlice<SIZER_48>(m.GetVertexData<SIZER_48>());
                s48.SliceWithStride<Vector2>(0);
                s48.SliceWithStride<Vector3>(0);
                s48.SliceWithStride<Vector4>(0);
                s48.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_52> s52 = new NativeSlice<SIZER_52>(m.GetVertexData<SIZER_52>());
                s52.SliceWithStride<Vector2>(0);
                s52.SliceWithStride<Vector3>(0);
                s52.SliceWithStride<Vector4>(0);
                s52.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_56> s56 = new NativeSlice<SIZER_56>(m.GetVertexData<SIZER_56>());
                s56.SliceWithStride<Vector2>(0);
                s56.SliceWithStride<Vector3>(0);
                s56.SliceWithStride<Vector4>(0);
                s56.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_60> s60 = new NativeSlice<SIZER_60>(m.GetVertexData<SIZER_60>());
                s60.SliceWithStride<Vector2>(0);
                s60.SliceWithStride<Vector3>(0);
                s60.SliceWithStride<Vector4>(0);
                s60.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_64> s64 = new NativeSlice<SIZER_64>(m.GetVertexData<SIZER_64>());
                s64.SliceWithStride<Vector2>(0);
                s64.SliceWithStride<Vector3>(0);
                s64.SliceWithStride<Vector4>(0);
                s64.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_68> s68 = new NativeSlice<SIZER_68>(m.GetVertexData<SIZER_68>());
                s68.SliceWithStride<Vector2>(0);
                s68.SliceWithStride<Vector3>(0);
                s68.SliceWithStride<Vector4>(0);
                s68.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_72> s72 = new NativeSlice<SIZER_72>(m.GetVertexData<SIZER_72>());
                s72.SliceWithStride<Vector2>(0);
                s72.SliceWithStride<Vector3>(0);
                s72.SliceWithStride<Vector4>(0);
                s72.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_76> s76 = new NativeSlice<SIZER_76>(m.GetVertexData<SIZER_76>());
                s76.SliceWithStride<Vector2>(0);
                s76.SliceWithStride<Vector3>(0);
                s76.SliceWithStride<Vector4>(0);
                s76.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_80> s80 = new NativeSlice<SIZER_80>(m.GetVertexData<SIZER_80>());
                s80.SliceWithStride<Vector2>(0);
                s80.SliceWithStride<Vector3>(0);
                s80.SliceWithStride<Vector4>(0);
                s80.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_84> s84 = new NativeSlice<SIZER_84>(m.GetVertexData<SIZER_84>());
                s84.SliceWithStride<Vector2>(0);
                s84.SliceWithStride<Vector3>(0);
                s84.SliceWithStride<Vector4>(0);
                s84.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_88> s88 = new NativeSlice<SIZER_88>(m.GetVertexData<SIZER_88>());
                s88.SliceWithStride<Vector2>(0);
                s88.SliceWithStride<Vector3>(0);
                s88.SliceWithStride<Vector4>(0);
                s88.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_92> s92 = new NativeSlice<SIZER_92>(m.GetVertexData<SIZER_92>());
                s92.SliceWithStride<Vector2>(0);
                s92.SliceWithStride<Vector3>(0);
                s92.SliceWithStride<Vector4>(0);
                s92.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_96> s96 = new NativeSlice<SIZER_96>(m.GetVertexData<SIZER_96>());
                s96.SliceWithStride<Vector2>(0);
                s96.SliceWithStride<Vector3>(0);
                s96.SliceWithStride<Vector4>(0);
                s96.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_100> s100 = new NativeSlice<SIZER_100>(m.GetVertexData<SIZER_100>());
                s100.SliceWithStride<Vector2>(0);
                s100.SliceWithStride<Vector3>(0);
                s100.SliceWithStride<Vector4>(0);
                s100.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_104> s104 = new NativeSlice<SIZER_104>(m.GetVertexData<SIZER_104>());
                s104.SliceWithStride<Vector2>(0);
                s104.SliceWithStride<Vector3>(0);
                s104.SliceWithStride<Vector4>(0);
                s104.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_108> s108 = new NativeSlice<SIZER_108>(m.GetVertexData<SIZER_108>());
                s108.SliceWithStride<Vector2>(0);
                s108.SliceWithStride<Vector3>(0);
                s108.SliceWithStride<Vector4>(0);
                s108.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_112> s112 = new NativeSlice<SIZER_112>(m.GetVertexData<SIZER_112>());
                s112.SliceWithStride<Vector2>(0);
                s112.SliceWithStride<Vector3>(0);
                s112.SliceWithStride<Vector4>(0);
                s112.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_116> s116 = new NativeSlice<SIZER_116>(m.GetVertexData<SIZER_116>());
                s116.SliceWithStride<Vector2>(0);
                s116.SliceWithStride<Vector3>(0);
                s116.SliceWithStride<Vector4>(0);
                s116.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_120> s120 = new NativeSlice<SIZER_120>(m.GetVertexData<SIZER_120>());
                s120.SliceWithStride<Vector2>(0);
                s120.SliceWithStride<Vector3>(0);
                s120.SliceWithStride<Vector4>(0);
                s120.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_124> s124 = new NativeSlice<SIZER_124>(m.GetVertexData<SIZER_124>());
                s124.SliceWithStride<Vector2>(0);
                s124.SliceWithStride<Vector3>(0);
                s124.SliceWithStride<Vector4>(0);
                s124.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_128> s128 = new NativeSlice<SIZER_128>(m.GetVertexData<SIZER_128>());
                s128.SliceWithStride<Vector2>(0);
                s128.SliceWithStride<Vector3>(0);
                s128.SliceWithStride<Vector4>(0);
                s128.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_132> s132 = new NativeSlice<SIZER_132>(m.GetVertexData<SIZER_132>());
                s132.SliceWithStride<Vector2>(0);
                s132.SliceWithStride<Vector3>(0);
                s132.SliceWithStride<Vector4>(0);
                s132.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_136> s136 = new NativeSlice<SIZER_136>(m.GetVertexData<SIZER_136>());
                s136.SliceWithStride<Vector2>(0);
                s136.SliceWithStride<Vector3>(0);
                s136.SliceWithStride<Vector4>(0);
                s136.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_140> s140 = new NativeSlice<SIZER_140>(m.GetVertexData<SIZER_140>());
                s140.SliceWithStride<Vector2>(0);
                s140.SliceWithStride<Vector3>(0);
                s140.SliceWithStride<Vector4>(0);
                s140.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_144> s144 = new NativeSlice<SIZER_144>(m.GetVertexData<SIZER_144>());
                s144.SliceWithStride<Vector2>(0);
                s144.SliceWithStride<Vector3>(0);
                s144.SliceWithStride<Vector4>(0);
                s144.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_148> s148 = new NativeSlice<SIZER_148>(m.GetVertexData<SIZER_148>());
                s148.SliceWithStride<Vector2>(0);
                s148.SliceWithStride<Vector3>(0);
                s148.SliceWithStride<Vector4>(0);
                s148.SliceWithStride<Color32>(0);
                NativeSlice<SIZER_152> s152 = new NativeSlice<SIZER_152>(m.GetVertexData<SIZER_152>());
                s152.SliceWithStride<Vector2>(0);
                s152.SliceWithStride<Vector3>(0);
                s152.SliceWithStride<Vector4>(0);
                s152.SliceWithStride<Color32>(0);
            }

            // PORTED_RVA: 0x8d0a5fc
            public static int CalcStride(MB_MeshVertexChannelFlags channels, int uvChannelWithExtraParameter, out int strideVertexBuffer, out int strideUVbuffer)
            {
                strideVertexBuffer = 0;
                strideUVbuffer = 0;
                if ((channels & MB_MeshVertexChannelFlags.vertex) == MB_MeshVertexChannelFlags.vertex)
                {
                    strideVertexBuffer += 12;
                }
                if ((channels & MB_MeshVertexChannelFlags.normal) == MB_MeshVertexChannelFlags.normal)
                {
                    strideVertexBuffer += 12;
                }
                if ((channels & MB_MeshVertexChannelFlags.tangent) == MB_MeshVertexChannelFlags.tangent)
                {
                    strideVertexBuffer += 16;
                }
                if ((channels & MB_MeshVertexChannelFlags.colors) == MB_MeshVertexChannelFlags.colors)
                {
                    strideUVbuffer += 16;
                }
                if ((channels & MB_MeshVertexChannelFlags.uv0) == MB_MeshVertexChannelFlags.uv0)
                {
                    strideUVbuffer += 8;
                }
                if ((channels & MB_MeshVertexChannelFlags.uv2) == MB_MeshVertexChannelFlags.uv2)
                {
                    strideUVbuffer += 8;
                }
                if ((channels & MB_MeshVertexChannelFlags.uv3) == MB_MeshVertexChannelFlags.uv3)
                {
                    strideUVbuffer += 8;
                }
                if ((channels & MB_MeshVertexChannelFlags.uv4) == MB_MeshVertexChannelFlags.uv4)
                {
                    strideUVbuffer += 8;
                }
                if ((channels & MB_MeshVertexChannelFlags.uv5) == MB_MeshVertexChannelFlags.uv5)
                {
                    strideUVbuffer += 8;
                }
                if ((channels & MB_MeshVertexChannelFlags.uv6) == MB_MeshVertexChannelFlags.uv6)
                {
                    strideUVbuffer += 8;
                }
                if ((channels & MB_MeshVertexChannelFlags.uv7) == MB_MeshVertexChannelFlags.uv7)
                {
                    strideUVbuffer += 8;
                }
                if ((channels & MB_MeshVertexChannelFlags.uv8) == MB_MeshVertexChannelFlags.uv8)
                {
                    strideUVbuffer += 8;
                }
                if (uvChannelWithExtraParameter >= 0)
                {
                    strideUVbuffer += 4;
                }
                return strideVertexBuffer + strideUVbuffer;
            }

            // PORTED_RVA: 0x8d0a6dc
            public static void Init(MB_MeshVertexChannelFlags channels, VertexAttributeDescriptor[] vertexAttributes, ref VertexAndTriangleProcessorNativeArray nativeSlices, int vertexCount, int[] submeshCount, int uvChannelWithExtraParameter)
            {
                int strideVertexBuffer;
                int strideUVbuffer;
                CalcStride(channels, uvChannelWithExtraParameter, out strideVertexBuffer, out strideUVbuffer);
                int idx = 0;
                if ((channels & MB_MeshVertexChannelFlags.vertex) == MB_MeshVertexChannelFlags.vertex)
                {
                    vertexAttributes[idx++] = new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3, 0);
                }
                if ((channels & MB_MeshVertexChannelFlags.normal) == MB_MeshVertexChannelFlags.normal)
                {
                    vertexAttributes[idx++] = new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3, 0);
                }
                if ((channels & MB_MeshVertexChannelFlags.tangent) == MB_MeshVertexChannelFlags.tangent)
                {
                    vertexAttributes[idx++] = new VertexAttributeDescriptor(VertexAttribute.Tangent, VertexAttributeFormat.Float32, 4, 0);
                }
                if ((channels & MB_MeshVertexChannelFlags.colors) == MB_MeshVertexChannelFlags.colors)
                {
                    vertexAttributes[idx++] = new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.Float32, 4, 1);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv0) == MB_MeshVertexChannelFlags.uv0)
                {
                    vertexAttributes[idx++] = new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, (uvChannelWithExtraParameter == 0) ? 3 : 2, 1);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv2) == MB_MeshVertexChannelFlags.uv2)
                {
                    vertexAttributes[idx++] = new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, (uvChannelWithExtraParameter == 1) ? 3 : 2, 1);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv3) == MB_MeshVertexChannelFlags.uv3)
                {
                    vertexAttributes[idx++] = new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.Float32, (uvChannelWithExtraParameter == 2) ? 3 : 2, 1);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv4) == MB_MeshVertexChannelFlags.uv4)
                {
                    vertexAttributes[idx++] = new VertexAttributeDescriptor(VertexAttribute.TexCoord3, VertexAttributeFormat.Float32, (uvChannelWithExtraParameter == 3) ? 3 : 2, 1);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv5) == MB_MeshVertexChannelFlags.uv5)
                {
                    vertexAttributes[idx++] = new VertexAttributeDescriptor(VertexAttribute.TexCoord4, VertexAttributeFormat.Float32, (uvChannelWithExtraParameter == 4) ? 3 : 2, 1);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv6) == MB_MeshVertexChannelFlags.uv6)
                {
                    vertexAttributes[idx++] = new VertexAttributeDescriptor(VertexAttribute.TexCoord5, VertexAttributeFormat.Float32, (uvChannelWithExtraParameter == 5) ? 3 : 2, 1);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv7) == MB_MeshVertexChannelFlags.uv7)
                {
                    vertexAttributes[idx++] = new VertexAttributeDescriptor(VertexAttribute.TexCoord6, VertexAttributeFormat.Float32, (uvChannelWithExtraParameter == 6) ? 3 : 2, 1);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv8) == MB_MeshVertexChannelFlags.uv8)
                {
                    vertexAttributes[idx++] = new VertexAttributeDescriptor(VertexAttribute.TexCoord7, VertexAttributeFormat.Float32, (uvChannelWithExtraParameter == 7) ? 3 : 2, 1);
                }
                if ((channels & MB_MeshVertexChannelFlags.blendWeight) == MB_MeshVertexChannelFlags.blendWeight)
                {
                    vertexAttributes[idx++] = new VertexAttributeDescriptor(VertexAttribute.BlendWeight, VertexAttributeFormat.UNorm16, 4, 2);
                    vertexAttributes[idx++] = new VertexAttributeDescriptor(VertexAttribute.BlendIndices, VertexAttributeFormat.UInt16, 4, 2);
                }
                AllocateWriteableMeshData(ref nativeSlices, vertexAttributes, vertexCount, 1);
                SetupNativeSlices(ref nativeSlices, strideVertexBuffer, strideUVbuffer, uvChannelWithExtraParameter);
                nativeSlices.triangleBuffer = nativeSlices.data.GetIndexData<ushort>();
            }

            // PORTED_RVA: 0x8d0abf4
            public static void AllocateWriteableMeshData(ref VertexAndTriangleProcessorNativeArray nativeSlices, VertexAttributeDescriptor[] channels, int vertexCount, int numBuffers)
            {
                nativeSlices.dataArray = Mesh.AllocateWritableMeshData(1);
                nativeSlices.dataArrayAllocated = true;
                nativeSlices.data = nativeSlices.dataArray[0];
                if (nativeSlices.LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    string s = "Allocating VertexChannels for combined mesh: ";
                    for (int i = 0; i < channels.Length; i++)
                    {
                        s = s + "\n   " + channels[i].ToString();
                    }
                    Debug.Log(s);
                }
                nativeSlices.data.SetVertexBufferParams(vertexCount, channels);
            }

            // PORTED_RVA: 0x8d0ad5c
            public static void SetupNativeSlices(ref VertexAndTriangleProcessorNativeArray nativeSlices, int strideVertexData, int strideUVdata, int uvChannelWithExtraParameter)
            {
                nativeSlices.bufferStride_0 = strideVertexData;
                nativeSlices.bufferStride_1 = strideUVdata;
                Type sizerType0 = _TypeForStride[strideVertexData];
                nativeSlices.rawSliceSizerType_0 = sizerType0;
                MethodInfo getVertexData0 = nativeSlices.data.GetType().GetMethod("GetVertexData", new Type[] { typeof(int) }).MakeGenericMethod(sizerType0);
                object vertexData0 = getVertexData0.Invoke(nativeSlices.data, new object[] { 0 });
                Type sliceType0 = typeof(NativeSlice<>).MakeGenericType(sizerType0);
                nativeSlices.rawSliceVertexStream_0 = Activator.CreateInstance(sliceType0, vertexData0);
                nativeSlices.vertexCount = (int)nativeSlices.rawSliceVertexStream_0.GetType().GetProperty("Length").GetValue(nativeSlices.rawSliceVertexStream_0, null);
                MethodInfo sliceWithStride0 = nativeSlices.rawSliceVertexStream_0.GetType().GetMethod("SliceWithStride", new Type[] { typeof(int) });
                int offset0 = 0;
                if ((nativeSlices.channels & MB_MeshVertexChannelFlags.vertex) == MB_MeshVertexChannelFlags.vertex)
                {
                    nativeSlices.verticies = (NativeSlice<Vector3>)sliceWithStride0.MakeGenericMethod(typeof(Vector3)).Invoke(nativeSlices.rawSliceVertexStream_0, new object[] { offset0 });
                    offset0 += 12;
                }
                if ((nativeSlices.channels & MB_MeshVertexChannelFlags.normal) == MB_MeshVertexChannelFlags.normal)
                {
                    nativeSlices.normals = (NativeSlice<Vector3>)sliceWithStride0.MakeGenericMethod(typeof(Vector3)).Invoke(nativeSlices.rawSliceVertexStream_0, new object[] { offset0 });
                    offset0 += 12;
                }
                if ((nativeSlices.channels & MB_MeshVertexChannelFlags.tangent) == MB_MeshVertexChannelFlags.tangent)
                {
                    nativeSlices.tangents = (NativeSlice<Vector4>)sliceWithStride0.MakeGenericMethod(typeof(Vector4)).Invoke(nativeSlices.rawSliceVertexStream_0, new object[] { offset0 });
                }
                if (strideUVdata <= 0)
                {
                    return;
                }
                Type sizerType1 = _TypeForStride[strideUVdata];
                nativeSlices.rawSliceSizerType_1 = sizerType1;
                MethodInfo getVertexData1 = nativeSlices.data.GetType().GetMethod("GetVertexData", new Type[] { typeof(int) }).MakeGenericMethod(sizerType1);
                object vertexData1 = getVertexData1.Invoke(nativeSlices.data, new object[] { 1 });
                Type sliceType1 = typeof(NativeSlice<>).MakeGenericType(sizerType1);
                nativeSlices.rawSliceVertexStream_1 = Activator.CreateInstance(sliceType1, vertexData1);
                MethodInfo sliceWithStride1 = nativeSlices.rawSliceVertexStream_1.GetType().GetMethod("SliceWithStride", new Type[] { typeof(int) });
                int offset1 = 0;
                if ((nativeSlices.channels & MB_MeshVertexChannelFlags.colors) == MB_MeshVertexChannelFlags.colors)
                {
                    nativeSlices.colors = (NativeSlice<Color>)sliceWithStride1.MakeGenericMethod(typeof(Color)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 });
                    offset1 += 16;
                }
                if ((nativeSlices.channels & MB_MeshVertexChannelFlags.uv0) == MB_MeshVertexChannelFlags.uv0)
                {
                    nativeSlices.uv0s = (NativeSlice<Vector2>)sliceWithStride1.MakeGenericMethod(typeof(Vector2)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 });
                    if (uvChannelWithExtraParameter == 0)
                    {
                        nativeSlices.uvsWithExtraIndex = (NativeSlice<Vector3>)sliceWithStride1.MakeGenericMethod(typeof(Vector3)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 });
                        nativeSlices.uvsSliceIdx = (NativeSlice<float>)sliceWithStride1.MakeGenericMethod(typeof(float)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 + 8 });
                        offset1 += 12;
                    }
                    else
                    {
                        offset1 += 8;
                    }
                }
                if ((nativeSlices.channels & MB_MeshVertexChannelFlags.uv2) == MB_MeshVertexChannelFlags.uv2)
                {
                    nativeSlices.uv2s = (NativeSlice<Vector2>)sliceWithStride1.MakeGenericMethod(typeof(Vector2)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 });
                    if (uvChannelWithExtraParameter == 1)
                    {
                        nativeSlices.uvsWithExtraIndex = (NativeSlice<Vector3>)sliceWithStride1.MakeGenericMethod(typeof(Vector3)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 });
                        nativeSlices.uvsSliceIdx = (NativeSlice<float>)sliceWithStride1.MakeGenericMethod(typeof(float)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 + 8 });
                        offset1 += 12;
                    }
                    else
                    {
                        offset1 += 8;
                    }
                }
                if ((nativeSlices.channels & MB_MeshVertexChannelFlags.uv3) == MB_MeshVertexChannelFlags.uv3)
                {
                    nativeSlices.uv3s = (NativeSlice<Vector2>)sliceWithStride1.MakeGenericMethod(typeof(Vector2)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 });
                    if (uvChannelWithExtraParameter == 2)
                    {
                        nativeSlices.uvsWithExtraIndex = (NativeSlice<Vector3>)sliceWithStride1.MakeGenericMethod(typeof(Vector3)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 });
                        nativeSlices.uvsSliceIdx = (NativeSlice<float>)sliceWithStride1.MakeGenericMethod(typeof(float)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 + 8 });
                        offset1 += 12;
                    }
                    else
                    {
                        offset1 += 8;
                    }
                }
                if ((nativeSlices.channels & MB_MeshVertexChannelFlags.uv4) == MB_MeshVertexChannelFlags.uv4)
                {
                    nativeSlices.uv4s = (NativeSlice<Vector2>)sliceWithStride1.MakeGenericMethod(typeof(Vector2)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 });
                    if (uvChannelWithExtraParameter == 3)
                    {
                        nativeSlices.uvsWithExtraIndex = (NativeSlice<Vector3>)sliceWithStride1.MakeGenericMethod(typeof(Vector3)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 });
                        nativeSlices.uvsSliceIdx = (NativeSlice<float>)sliceWithStride1.MakeGenericMethod(typeof(float)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 + 8 });
                        offset1 += 12;
                    }
                    else
                    {
                        offset1 += 8;
                    }
                }
                if ((nativeSlices.channels & MB_MeshVertexChannelFlags.uv5) == MB_MeshVertexChannelFlags.uv5)
                {
                    nativeSlices.uv5s = (NativeSlice<Vector2>)sliceWithStride1.MakeGenericMethod(typeof(Vector2)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 });
                    if (uvChannelWithExtraParameter == 4)
                    {
                        nativeSlices.uvsWithExtraIndex = (NativeSlice<Vector3>)sliceWithStride1.MakeGenericMethod(typeof(Vector3)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 });
                        nativeSlices.uvsSliceIdx = (NativeSlice<float>)sliceWithStride1.MakeGenericMethod(typeof(float)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 + 8 });
                        offset1 += 12;
                    }
                    else
                    {
                        offset1 += 8;
                    }
                }
                if ((nativeSlices.channels & MB_MeshVertexChannelFlags.uv6) == MB_MeshVertexChannelFlags.uv6)
                {
                    nativeSlices.uv6s = (NativeSlice<Vector2>)sliceWithStride1.MakeGenericMethod(typeof(Vector2)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 });
                    if (uvChannelWithExtraParameter == 5)
                    {
                        nativeSlices.uvsWithExtraIndex = (NativeSlice<Vector3>)sliceWithStride1.MakeGenericMethod(typeof(Vector3)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 });
                        nativeSlices.uvsSliceIdx = (NativeSlice<float>)sliceWithStride1.MakeGenericMethod(typeof(float)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 + 8 });
                        offset1 += 12;
                    }
                    else
                    {
                        offset1 += 8;
                    }
                }
                if ((nativeSlices.channels & MB_MeshVertexChannelFlags.uv7) == MB_MeshVertexChannelFlags.uv7)
                {
                    nativeSlices.uv7s = (NativeSlice<Vector2>)sliceWithStride1.MakeGenericMethod(typeof(Vector2)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 });
                    if (uvChannelWithExtraParameter == 6)
                    {
                        nativeSlices.uvsWithExtraIndex = (NativeSlice<Vector3>)sliceWithStride1.MakeGenericMethod(typeof(Vector3)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 });
                        nativeSlices.uvsSliceIdx = (NativeSlice<float>)sliceWithStride1.MakeGenericMethod(typeof(float)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 + 8 });
                        offset1 += 12;
                    }
                    else
                    {
                        offset1 += 8;
                    }
                }
                if ((nativeSlices.channels & MB_MeshVertexChannelFlags.uv8) == MB_MeshVertexChannelFlags.uv8)
                {
                    nativeSlices.uv8s = (NativeSlice<Vector2>)sliceWithStride1.MakeGenericMethod(typeof(Vector2)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 });
                    if (uvChannelWithExtraParameter == 7)
                    {
                        nativeSlices.uvsWithExtraIndex = (NativeSlice<Vector3>)sliceWithStride1.MakeGenericMethod(typeof(Vector3)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 });
                        nativeSlices.uvsSliceIdx = (NativeSlice<float>)sliceWithStride1.MakeGenericMethod(typeof(float)).Invoke(nativeSlices.rawSliceVertexStream_1, new object[] { offset1 + 8 });
                    }
                }
            }

            // PORTED_RVA: 0x8d0d954
            public static void NativeSliceCopyFrom(object toHereSlice, Type toHereSizerType, object fromHereSlice, Type fromHereSizerType)
            {
                Type type = typeof(NativeSlice<>).MakeGenericType(fromHereSizerType);
                MethodInfo method = type.GetMethod("CopyFrom", new Type[] { type });
                method.Invoke(toHereSlice, new object[] { fromHereSlice });
            }

            // PORTED_RVA: 0x6930b38
            public static void NativeSliceCopy<T>(NativeSlice<T> srcArray, int srcStartIdx, NativeSlice<T> destArray, int destStartIdx, int length) where T : struct
            {
                NativeSlice<T> slice = srcArray.Slice(srcStartIdx, length);
                destArray.Slice(destStartIdx, length).CopyFrom(slice);
            }

            // PORTED_RVA: 0x6930fdc
            public static void NativeSliceCopyTo<T>(NativeSlice<T> srcArray, NativeSlice<T> destArray, int destStartIdx) where T : struct
            {
                destArray.Slice(destStartIdx, srcArray.Length).CopyFrom(srcArray);
            }
        }

        public struct VertexAndTriangleProcessorNativeArray : IVertexAndTriangleProcessor, IDisposable
        {
            private bool _disposed;
            private bool _isInitialized;
            internal MB2_LogLevel LOG_LEVEL;
            // PORTED_RVA: 0x8d0e910
            // PORTED_RVA: 0x8d0e918
            public MB_MeshVertexChannelFlags channels { get; private set; }
            internal VertexAttributeDescriptor[] vertexAttributes;
            internal bool dataArrayAllocated;
            internal Mesh.MeshDataArray dataArray;
            internal Mesh.MeshData data;
            internal int vertexCount;
            internal NativeArray<Vector3> verticiesModified;
            internal NativeSlice<Vector3> verticies;
            internal NativeSlice<Vector3> normals;
            internal NativeSlice<Vector4> tangents;
            internal NativeSlice<Color> colors;
            internal NativeSlice<Vector2> uv0s;
            internal NativeSlice<Vector2> uv2s;
            internal NativeSlice<Vector2> uv3s;
            internal NativeSlice<Vector2> uv4s;
            internal NativeSlice<Vector2> uv5s;
            internal NativeSlice<Vector2> uv6s;
            internal NativeSlice<Vector2> uv7s;
            internal NativeSlice<Vector2> uv8s;
            internal NativeSlice<float> uvsSliceIdx;
            internal NativeSlice<Vector3> uvsWithExtraIndex;
            private SerializableIntArray[] submeshTris;
            internal NativeArray<ushort> triangleBuffer;
            internal int bufferStride_0;
            internal int bufferStride_1;
            internal int bufferStride_2;
            internal Type rawSliceSizerType_0;
            internal Type rawSliceSizerType_1;
            internal object rawSliceVertexStream_0;
            internal object rawSliceVertexStream_1;

            // PORTED_RVA: 0x8d0e920
            public void Dispose()
            {
                if (!_disposed)
                {
                    _isInitialized = false;
                    channels = MB_MeshVertexChannelFlags.none;
                    if (dataArrayAllocated)
                    {
                        dataArray.Dispose();
                        dataArrayAllocated = false;
                    }
                    if (verticiesModified.IsCreated)
                    {
                        verticiesModified.Dispose();
                    }
                    submeshTris = null;
                    _disposed = true;
                }
            }

            // PORTED_RVA: 0x8d0e9c0
            public bool IsInitialized()
            {
                return _isInitialized;
            }

            // PORTED_RVA: 0x8d0e9c8
            public bool IsDisposed()
            {
                return _disposed;
            }

            // PORTED_RVA: 0x8d0e9d0
            public void Init(MB3_MeshCombinerSingle combiner, MB_MeshVertexChannelFlags newChannels, int vertexCount, int[] newSubmeshTrisSize, int uvChannelWithExtraParameter, IMeshChannelsCacheTaggingInterface meshChannelsCache, bool loadDataFromCombinedMesh, MB2_LogLevel logLevel)
            {
                LOG_LEVEL = logLevel;
                channels = newChannels;
                int numAttrs = 0;
                if ((newChannels & MB_MeshVertexChannelFlags.vertex) == MB_MeshVertexChannelFlags.vertex)
                {
                    numAttrs++;
                }
                if ((newChannels & MB_MeshVertexChannelFlags.normal) == MB_MeshVertexChannelFlags.normal)
                {
                    numAttrs++;
                }
                if ((newChannels & MB_MeshVertexChannelFlags.tangent) == MB_MeshVertexChannelFlags.tangent)
                {
                    numAttrs++;
                }
                if ((newChannels & MB_MeshVertexChannelFlags.colors) == MB_MeshVertexChannelFlags.colors)
                {
                    numAttrs++;
                }
                if ((newChannels & MB_MeshVertexChannelFlags.uv0) == MB_MeshVertexChannelFlags.uv0)
                {
                    numAttrs++;
                }
                if ((newChannels & MB_MeshVertexChannelFlags.uv2) == MB_MeshVertexChannelFlags.uv2)
                {
                    numAttrs++;
                }
                if ((newChannels & MB_MeshVertexChannelFlags.uv3) == MB_MeshVertexChannelFlags.uv3)
                {
                    numAttrs++;
                }
                if ((newChannels & MB_MeshVertexChannelFlags.uv4) == MB_MeshVertexChannelFlags.uv4)
                {
                    numAttrs++;
                }
                if ((newChannels & MB_MeshVertexChannelFlags.uv5) == MB_MeshVertexChannelFlags.uv5)
                {
                    numAttrs++;
                }
                if ((newChannels & MB_MeshVertexChannelFlags.uv6) == MB_MeshVertexChannelFlags.uv6)
                {
                    numAttrs++;
                }
                if ((newChannels & MB_MeshVertexChannelFlags.uv7) == MB_MeshVertexChannelFlags.uv7)
                {
                    numAttrs++;
                }
                if ((newChannels & MB_MeshVertexChannelFlags.uv8) == MB_MeshVertexChannelFlags.uv8)
                {
                    numAttrs++;
                }
                if ((newChannels & MB_MeshVertexChannelFlags.blendWeight) == MB_MeshVertexChannelFlags.blendWeight)
                {
                    numAttrs++;
                }
                if ((newChannels & MB_MeshVertexChannelFlags.blendIndices) == MB_MeshVertexChannelFlags.blendIndices)
                {
                    numAttrs++;
                }
                vertexAttributes = new VertexAttributeDescriptor[numAttrs];
                MB_MeshCombinerSingle_MeshNativeArrayHelper.Init(channels, vertexAttributes, ref this, vertexCount, newSubmeshTrisSize, uvChannelWithExtraParameter);
                if (!loadDataFromCombinedMesh)
                {
                    submeshTris = new SerializableIntArray[newSubmeshTrisSize.Length];
                    for (int i = 0; i < newSubmeshTrisSize.Length; i++)
                    {
                        submeshTris[i] = new SerializableIntArray(newSubmeshTrisSize[i]);
                    }
                }
                else
                {
                    submeshTris = combiner.submeshTris;
                    VertexAndTriangleProcessorNativeArray old = default(VertexAndTriangleProcessorNativeArray);
                    old.InitFromMeshCombiner(combiner, channels, -1);
                    if (old.bufferStride_0 > 0)
                    {
                        MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopyFrom(rawSliceVertexStream_0, rawSliceSizerType_0, old.rawSliceVertexStream_0, old.rawSliceSizerType_0);
                    }
                    if (old.bufferStride_1 > 0)
                    {
                        MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopyFrom(rawSliceVertexStream_1, rawSliceSizerType_1, old.rawSliceVertexStream_1, old.rawSliceSizerType_1);
                    }
                    if (old.data.indexFormat == IndexFormat.UInt16)
                    {
                        NativeArray<ushort> srcIdx = old.data.GetIndexData<ushort>();
                        data.SetIndexBufferParams(srcIdx.Length, IndexFormat.UInt16);
                        data.GetIndexData<ushort>().CopyFrom(srcIdx);
                        data.subMeshCount = old.data.subMeshCount;
                        for (int i = 0; i < data.subMeshCount; i++)
                        {
                            data.SetSubMesh(i, old.data.GetSubMesh(i), MeshUpdateFlags.Default);
                        }
                    }
                    else
                    {
                        NativeArray<uint> srcIdx = old.data.GetIndexData<uint>();
                        data.SetIndexBufferParams(srcIdx.Length, IndexFormat.UInt32);
                        data.GetIndexData<uint>().CopyFrom(srcIdx);
                        data.subMeshCount = old.data.subMeshCount;
                        for (int i = 0; i < data.subMeshCount; i++)
                        {
                            data.SetSubMesh(i, old.data.GetSubMesh(i), MeshUpdateFlags.Default);
                        }
                    }
                    old.Dispose();
                }
                _isInitialized = true;
            }

            // PORTED_RVA: 0x8d0f3d0
            public void InitShowHide(MB3_MeshCombinerSingle combiner)
            {
                channels = combiner.channelsLastBake;
                submeshTris = combiner.submeshTris;
                _isInitialized = true;
            }

            // PORTED_RVA: 0x8d0ef0c
            public void InitFromMeshCombiner(MB3_MeshCombinerSingle combiner, MB_MeshVertexChannelFlags newChannels, int uvChannelWithExtraParameter)
            {
                if (combiner.channelsLastBake != newChannels)
                {
                    if (combiner.channelsLastBake == MB_MeshVertexChannelFlags.none && combiner.verts.Length != 0)
                    {
                        combiner.channelsLastBake = newChannels;
                    }
                    else
                    {
                        Debug.LogError("Shouldn't change channels between bakes. \n" + combiner.channelsLastBake.ToString() + " \n" + newChannels.ToString());
                        newChannels = combiner.channelsLastBake;
                    }
                }
                channels = newChannels;
                dataArray = Mesh.AcquireReadOnlyMeshData(combiner._mesh);
                dataArrayAllocated = true;
                data = dataArray[0];
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    string s = "Vertex attributes in combined mesh: ";
                    for (int i = 0; i < combiner._mesh.vertexAttributeCount; i++)
                    {
                        VertexAttributeDescriptor attr = combiner._mesh.GetVertexAttribute(i);
                        s = s + "\n    " + i + "  VertexAttribute: " + attr.ToString();
                    }
                    Debug.Log(s);
                }
                int strideVertexBuffer;
                int strideUVbuffer;
                MB_MeshCombinerSingle_MeshNativeArrayHelper.CalcStride(channels, uvChannelWithExtraParameter, out strideVertexBuffer, out strideUVbuffer);
                MB_MeshCombinerSingle_MeshNativeArrayHelper.SetupNativeSlices(ref this, strideVertexBuffer, strideUVbuffer, uvChannelWithExtraParameter);
                if (combiner.bufferDataFromPrevious.meshVerticiesWereShifted)
                {
                    verticiesModified = new NativeArray<Vector3>(verticies.Length, Allocator.Temp);
                    Vector3 pivotLocation_wld = combiner.bufferDataFromPrevious.meshVerticesShift;
                    for (int i = 0; i < verticies.Length; i++)
                    {
                        verticiesModified[i] = verticies[i] + pivotLocation_wld;
                    }
                    verticies = verticiesModified.Slice();
                }
                submeshTris = combiner.submeshTris;
                _isInitialized = true;
            }

            // PORTED_RVA: 0x8d0f408
            public int GetVertexCount()
            {
                return verticies.Length;
            }

            // PORTED_RVA: 0x8d0f450
            public int GetSubmeshCount()
            {
                return submeshTris.Length;
            }

            // PORTED_RVA: 0x8d0f468
            public void TransferOwnershipOfSerializableBuffersToCombiner(MB3_MeshCombinerSingle c, MB_MeshVertexChannelFlags channelsToTransfer, BufferDataFromPreviousBake serializableBufferData)
            {
                c.channelsLastBake = channels;
                c.bufferDataFromPrevious = serializableBufferData;
                c.submeshTris = submeshTris;
                submeshTris = null;
                _isInitialized = false;
            }

            // PORTED_RVA: 0x8d0f4c4
            public void CopyArraysFromPreviousBakeBuffersToNewBuffers(MB_DynamicGameObject dgo, ref IVertexAndTriangleProcessor iOldBuffers, int destStartVertIdx, int triangleIdxAdjustment, int[] targSubmeshTidx, MB2_LogLevel LOG_LEVEL)
            {
                VertexAndTriangleProcessorNativeArray old = (VertexAndTriangleProcessorNativeArray)iOldBuffers;
                int numVerts = dgo.numVerts;
                int vertIdx = dgo.vertIdx;
                if ((channels & MB_MeshVertexChannelFlags.vertex) == MB_MeshVertexChannelFlags.vertex)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopy(old.verticies, vertIdx, verticies, destStartVertIdx, numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.normal) == MB_MeshVertexChannelFlags.normal)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopy(old.normals, vertIdx, normals, destStartVertIdx, numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.tangent) == MB_MeshVertexChannelFlags.tangent)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopy(old.tangents, vertIdx, tangents, destStartVertIdx, numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv0) == MB_MeshVertexChannelFlags.uv0)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopy(old.uv0s, vertIdx, uv0s, destStartVertIdx, numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.nuvsSliceIdx) == MB_MeshVertexChannelFlags.nuvsSliceIdx)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopy(old.uvsSliceIdx, vertIdx, uvsSliceIdx, destStartVertIdx, numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv2) == MB_MeshVertexChannelFlags.uv2)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopy(old.uv2s, vertIdx, uv2s, destStartVertIdx, numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv3) == MB_MeshVertexChannelFlags.uv3)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopy(old.uv3s, vertIdx, uv3s, destStartVertIdx, numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv4) == MB_MeshVertexChannelFlags.uv4)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopy(old.uv4s, vertIdx, uv4s, destStartVertIdx, numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv5) == MB_MeshVertexChannelFlags.uv5)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopy(old.uv5s, vertIdx, uv5s, destStartVertIdx, numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv6) == MB_MeshVertexChannelFlags.uv6)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopy(old.uv6s, vertIdx, uv6s, destStartVertIdx, numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv7) == MB_MeshVertexChannelFlags.uv7)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopy(old.uv7s, vertIdx, uv7s, destStartVertIdx, numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.uv8) == MB_MeshVertexChannelFlags.uv8)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopy(old.uv8s, vertIdx, uv8s, destStartVertIdx, numVerts);
                }
                if ((channels & MB_MeshVertexChannelFlags.colors) == MB_MeshVertexChannelFlags.colors)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopy(old.colors, vertIdx, colors, destStartVertIdx, numVerts);
                }
                for (int i = 0; i < submeshTris.Length; i++)
                {
                    int[] srcTris = old.submeshTris[i].data;
                    int startIdx = dgo.submeshTriIdxs[i];
                    int num = dgo.submeshNumTris[i];
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        MB2_Log.LogDebug("    Adjusting submesh triangles submesh:" + i + " startIdx:" + startIdx + " num:" + num + " nsubmeshTris:" + submeshTris.Length + " targSubmeshTidx:" + targSubmeshTidx.Length, LOG_LEVEL);
                    }
                    for (int j = startIdx; j < startIdx + num; j++)
                    {
                        srcTris[j] -= triangleIdxAdjustment;
                    }
                    Array.Copy(srcTris, startIdx, submeshTris[i].data, targSubmeshTidx[i], num);
                }
            }

            // PORTED_RVA: 0x8d0fe8c
            public void CopyFromDGOMeshToBuffers(MB_DynamicGameObject dgo, int destStartVertsIdx, MB_MeshVertexChannelFlags channelsToUpdate, bool updateTris, bool updateBWdata, MB_IMeshBakerSettings settings, MB_IMeshCombinerSingle_BoneProcessor boneProcessor, int[] targSubmeshTidx, MB2_TextureBakeResults textureBakeResults, UVAdjuster_Atlas uvAdjuster, MB2_LogLevel LOG_LEVEL, IMeshChannelsCacheTaggingInterface meshChannelCacheParam)
            {
                MeshChannelsCache_NativeArray meshChannelsCache = (MeshChannelsCache_NativeArray)meshChannelCacheParam;
                bool doVert = (channelsToUpdate & channels & MB_MeshVertexChannelFlags.vertex) == MB_MeshVertexChannelFlags.vertex;
                bool doNorm = (channelsToUpdate & channels & MB_MeshVertexChannelFlags.normal) == MB_MeshVertexChannelFlags.normal;
                bool doTan = (channelsToUpdate & channels & MB_MeshVertexChannelFlags.tangent) == MB_MeshVertexChannelFlags.tangent;
                if (doVert || doNorm || doTan)
                {
                    NativeArray<Vector3> dgoMeshVerts = doVert ? meshChannelsCache.GetVerticiesAsNativeArray(dgo._mesh) : default(NativeArray<Vector3>);
                    NativeArray<Vector3> dgoMeshNorms = doNorm ? meshChannelsCache.GetNormalsAsNativeArray(dgo._mesh) : default(NativeArray<Vector3>);
                    NativeArray<Vector4> dgoMeshTans = doTan ? meshChannelsCache.GetTangentsAsNativeArray(dgo._mesh) : default(NativeArray<Vector4>);
                    if (settings.renderType == MB_RenderType.skinnedMeshRenderer)
                    {
                        boneProcessor.CopyVertsNormsTansToBuffers(dgo, settings, destStartVertsIdx, dgoMeshNorms, dgoMeshTans, dgoMeshVerts, normals, tangents, verticies);
                    }
                    else
                    {
                        _LocalToWorld(dgo.gameObject.transform, doNorm, doTan, destStartVertsIdx, dgoMeshVerts, dgoMeshNorms, dgoMeshTans, verticies, normals, tangents);
                    }
                }
                if ((channelsToUpdate & channels & MB_MeshVertexChannelFlags.uv0) == MB_MeshVertexChannelFlags.uv0)
                {
                    _copyAndAdjustUVsFromMesh(textureBakeResults, dgo, dgo._mesh, 0, destStartVertsIdx, uv0s, uvsSliceIdx, meshChannelsCache, LOG_LEVEL, textureBakeResults);
                }
                if ((channelsToUpdate & channels & MB_MeshVertexChannelFlags.uv2) == MB_MeshVertexChannelFlags.uv2)
                {
                    _CopyAndAdjustUV2FromMesh(settings, meshChannelsCache, dgo, destStartVertsIdx, LOG_LEVEL);
                }
                if ((channelsToUpdate & channels & MB_MeshVertexChannelFlags.uv3) == MB_MeshVertexChannelFlags.uv3)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopyTo<Vector2>(meshChannelsCache.GetUVChannelAsNativeArray(3, dgo._mesh), uv3s, destStartVertsIdx);
                }
                if ((channelsToUpdate & channels & MB_MeshVertexChannelFlags.uv4) == MB_MeshVertexChannelFlags.uv4)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopyTo<Vector2>(meshChannelsCache.GetUVChannelAsNativeArray(4, dgo._mesh), uv4s, destStartVertsIdx);
                }
                if ((channelsToUpdate & channels & MB_MeshVertexChannelFlags.uv5) == MB_MeshVertexChannelFlags.uv5)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopyTo<Vector2>(meshChannelsCache.GetUVChannelAsNativeArray(5, dgo._mesh), uv5s, destStartVertsIdx);
                }
                if ((channelsToUpdate & channels & MB_MeshVertexChannelFlags.uv6) == MB_MeshVertexChannelFlags.uv6)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopyTo<Vector2>(meshChannelsCache.GetUVChannelAsNativeArray(6, dgo._mesh), uv6s, destStartVertsIdx);
                }
                if ((channelsToUpdate & channels & MB_MeshVertexChannelFlags.uv7) == MB_MeshVertexChannelFlags.uv7)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopyTo<Vector2>(meshChannelsCache.GetUVChannelAsNativeArray(7, dgo._mesh), uv7s, destStartVertsIdx);
                }
                if ((channelsToUpdate & channels & MB_MeshVertexChannelFlags.uv8) == MB_MeshVertexChannelFlags.uv8)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopyTo<Vector2>(meshChannelsCache.GetUVChannelAsNativeArray(8, dgo._mesh), uv8s, destStartVertsIdx);
                }
                if ((channelsToUpdate & channels & MB_MeshVertexChannelFlags.colors) == MB_MeshVertexChannelFlags.colors)
                {
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopyTo<Color>(meshChannelsCache.GetColorsAsNativeArray(dgo._mesh), colors, destStartVertsIdx);
                }
                if (updateBWdata)
                {
                    boneProcessor.UpdateGameObjects_UpdateBWIndexes(dgo);
                }
                if (updateTris)
                {
                    for (int i = 0; i < targSubmeshTidx.Length; i++)
                    {
                        dgo.submeshTriIdxs[i] = targSubmeshTidx[i];
                    }
                    for (int i = 0; i < dgo._tmpSubmeshTris.Length; i++)
                    {
                        int[] tris = dgo._tmpSubmeshTris[i].data;
                        if (destStartVertsIdx != 0)
                        {
                            for (int j = 0; j < tris.Length; j++)
                            {
                                tris[j] += destStartVertsIdx;
                            }
                        }
                        if (dgo.invertTriangles)
                        {
                            for (int j = 0; j < tris.Length; j += 3)
                            {
                                int tmp = tris[j];
                                tris[j] = tris[j + 1];
                                tris[j + 1] = tmp;
                            }
                        }
                        int targetSubmesh = dgo.targetSubmeshIdxs[i];
                        tris.CopyTo(submeshTris[targetSubmesh].data, targSubmeshTidx[targetSubmesh]);
                        dgo.submeshNumTris[targetSubmesh] += tris.Length;
                        targSubmeshTidx[targetSubmesh] += tris.Length;
                    }
                }
            }

            // PORTED_RVA: 0x8d11738
            public void AssignBuffersToMesh(Mesh mesh, MB_IMeshBakerSettings settings, MB2_TextureBakeResults textureBakeResults, MB_MeshVertexChannelFlags channelsToWriteToMesh, bool doWriteTrisToMesh, IAssignToMeshCustomizer assignToMeshCustomizer, List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, out BufferDataFromPreviousBake serializableBufferData, out SerializableIntArray[] submeshTrisToUse, out int numNonZeroLengthSubmeshes)
            {
                if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.vertex) == MB_MeshVertexChannelFlags.vertex)
                {
                    AdjustVertsToWriteAccordingToPivotPositionIfNecessary(settings.pivotLocationType, settings.renderType, settings.clearBuffersAfterBake, settings.pivotLocation, out serializableBufferData);
                }
                else
                {
                    serializableBufferData = default(BufferDataFromPreviousBake);
                    serializableBufferData.numVertsBaked = data.vertexCount;
                    serializableBufferData.meshVerticesShift = Vector3.zero;
                    serializableBufferData.meshVerticiesWereShifted = false;
                }
                if (assignToMeshCustomizer != null)
                {
                    IAssignToMeshCustomizer_NativeArrays customizer = (IAssignToMeshCustomizer_NativeArrays)assignToMeshCustomizer;
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv0) == MB_MeshVertexChannelFlags.uv0)
                    {
                        customizer.meshAssign_UV(0, settings, textureBakeResults, uvsWithExtraIndex, uvsSliceIdx);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv2) == MB_MeshVertexChannelFlags.uv2)
                    {
                        customizer.meshAssign_UV(1, settings, textureBakeResults, uvsWithExtraIndex, uvsSliceIdx);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv3) == MB_MeshVertexChannelFlags.uv3)
                    {
                        customizer.meshAssign_UV(2, settings, textureBakeResults, uvsWithExtraIndex, uvsSliceIdx);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv4) == MB_MeshVertexChannelFlags.uv4)
                    {
                        customizer.meshAssign_UV(3, settings, textureBakeResults, uvsWithExtraIndex, uvsSliceIdx);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv5) == MB_MeshVertexChannelFlags.uv5)
                    {
                        customizer.meshAssign_UV(4, settings, textureBakeResults, uvsWithExtraIndex, uvsSliceIdx);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv6) == MB_MeshVertexChannelFlags.uv6)
                    {
                        customizer.meshAssign_UV(5, settings, textureBakeResults, uvsWithExtraIndex, uvsSliceIdx);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv7) == MB_MeshVertexChannelFlags.uv7)
                    {
                        customizer.meshAssign_UV(6, settings, textureBakeResults, uvsWithExtraIndex, uvsSliceIdx);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.uv8) == MB_MeshVertexChannelFlags.uv8)
                    {
                        customizer.meshAssign_UV(7, settings, textureBakeResults, uvsWithExtraIndex, uvsSliceIdx);
                    }
                    if ((channelsToWriteToMesh & MB_MeshVertexChannelFlags.colors) == MB_MeshVertexChannelFlags.colors)
                    {
                        customizer.meshAssign_colors(settings, textureBakeResults, colors, uvsSliceIdx);
                    }
                }
                if (doWriteTrisToMesh)
                {
                    AssignTriangleDataForSubmeshes(mesh, mbDynamicObjectsInCombinedMesh, ref serializableBufferData, out submeshTrisToUse, out numNonZeroLengthSubmeshes);
                }
                else
                {
                    submeshTrisToUse = null;
                    numNonZeroLengthSubmeshes = -1;
                }
                Mesh.ApplyAndDisposeWritableMeshData(dataArray, mesh, MeshUpdateFlags.Default);
                dataArrayAllocated = false;
            }

            // PORTED_RVA: 0x8d12230
            public void AssignTriangleDataForSubmeshes(Mesh mmesh, List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, ref BufferDataFromPreviousBake serializableBufferData, out SerializableIntArray[] submeshTrisToUse, out int numNonZeroLengthSubmeshes)
            {
                submeshTrisToUse = GetSubmeshTrisWithShowHideApplied(mbDynamicObjectsInCombinedMesh);
                int numIndexes;
                numNonZeroLengthSubmeshes = _NumNonZeroLengthSubmeshTris(submeshTrisToUse, out numIndexes);
                data.SetIndexBufferParams(numIndexes, (numIndexes > 65535) ? IndexFormat.UInt32 : IndexFormat.UInt16);
                if (numIndexes < 65536)
                {
                    NativeArray<ushort> indexData = data.GetIndexData<ushort>();
                    int idx = 0;
                    for (int i = 0; i < submeshTrisToUse.Length; i++)
                    {
                        int[] tris = submeshTrisToUse[i].data;
                        if (tris.Length != 0)
                        {
                            for (int j = 0; j < tris.Length; j++)
                            {
                                indexData[idx + j] = (ushort)tris[j];
                            }
                            idx += tris.Length;
                        }
                    }
                }
                else
                {
                    NativeArray<uint> indexData = data.GetIndexData<uint>();
                    int idx = 0;
                    for (int i = 0; i < submeshTrisToUse.Length; i++)
                    {
                        int[] tris = submeshTrisToUse[i].data;
                        if (tris.Length != 0)
                        {
                            for (int j = 0; j < tris.Length; j++)
                            {
                                indexData[idx + j] = (uint)tris[j];
                            }
                            idx += tris.Length;
                        }
                    }
                }
                data.subMeshCount = numNonZeroLengthSubmeshes;
                int submeshIdx = 0;
                int startIdx = 0;
                for (int i = 0; i < submeshTrisToUse.Length; i++)
                {
                    int len = submeshTrisToUse[i].data.Length;
                    if (len != 0)
                    {
                        SubMeshDescriptor desc = new SubMeshDescriptor(startIdx, len, MeshTopology.Triangles);
                        data.SetSubMesh(submeshIdx, desc, MeshUpdateFlags.Default);
                        submeshIdx++;
                        startIdx += submeshTrisToUse[i].data.Length;
                    }
                }
            }

            // PORTED_RVA: 0x8d1291c
            public void AssignTriangleDataForSubmeshes_ShowHide(Mesh mesh, List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, ref BufferDataFromPreviousBake serializableBufferData, out SerializableIntArray[] submeshTrisToUse, out int numNonZeroLengthSubmeshes)
            {
                submeshTrisToUse = GetSubmeshTrisWithShowHideApplied(mbDynamicObjectsInCombinedMesh);
                int numIndexes;
                numNonZeroLengthSubmeshes = _NumNonZeroLengthSubmeshTris(submeshTrisToUse, out numIndexes);
                bool use32Bit = numIndexes > 65535;
                mesh.subMeshCount = 1;
                mesh.SetIndexBufferParams(numIndexes, use32Bit ? IndexFormat.UInt32 : IndexFormat.UInt16);
                if (numIndexes < 65536)
                {
                    NativeArray<ushort> indexData = new NativeArray<ushort>(numIndexes, Allocator.Temp);
                    int idx = 0;
                    for (int i = 0; i < submeshTrisToUse.Length; i++)
                    {
                        int[] tris = submeshTrisToUse[i].data;
                        if (tris.Length != 0)
                        {
                            for (int j = 0; j < tris.Length; j++)
                            {
                                indexData[idx + j] = (ushort)tris[j];
                            }
                            idx += tris.Length;
                        }
                    }
                    mesh.SetIndexBufferData(indexData, 0, 0, indexData.Length, MeshUpdateFlags.DontValidateIndices);
                    if (indexData.IsCreated)
                    {
                        indexData.Dispose();
                    }
                }
                else
                {
                    NativeArray<uint> indexData = new NativeArray<uint>(numIndexes, Allocator.Temp);
                    int idx = 0;
                    for (int i = 0; i < submeshTrisToUse.Length; i++)
                    {
                        int[] tris = submeshTrisToUse[i].data;
                        if (tris.Length != 0)
                        {
                            for (int j = 0; j < tris.Length; j++)
                            {
                                indexData[idx + j] = (uint)tris[j];
                            }
                            idx += tris.Length;
                        }
                    }
                    mesh.SetIndexBufferData(indexData, 0, 0, indexData.Length, MeshUpdateFlags.DontValidateIndices);
                    if (indexData.IsCreated)
                    {
                        indexData.Dispose();
                    }
                }
                mesh.subMeshCount = numNonZeroLengthSubmeshes;
                int submeshIdx = 0;
                int startIdx = 0;
                for (int i = 0; i < submeshTrisToUse.Length; i++)
                {
                    int len = submeshTrisToUse[i].data.Length;
                    if (len != 0)
                    {
                        SubMeshDescriptor desc = new SubMeshDescriptor(startIdx, len, MeshTopology.Triangles);
                        mesh.SetSubMesh(submeshIdx, desc, MeshUpdateFlags.Default);
                        submeshIdx++;
                        startIdx += submeshTrisToUse[i].data.Length;
                    }
                }
            }

            // PORTED_RVA: 0x8d11f2c
            private void AdjustVertsToWriteAccordingToPivotPositionIfNecessary(MB_MeshPivotLocation pivotLocationType, MB_RenderType renderType, bool clearBuffersAfterBake, Vector3 pivotLocation_wld, out BufferDataFromPreviousBake serializableBufferData)
            {
                serializableBufferData = default(BufferDataFromPreviousBake);
                serializableBufferData.numVertsBaked = data.vertexCount;
                if (verticies.Length <= 0 || renderType == MB_RenderType.skinnedMeshRenderer)
                {
                    serializableBufferData.meshVerticesShift = Vector3.zero;
                    serializableBufferData.meshVerticiesWereShifted = false;
                    return;
                }
                if (pivotLocationType != MB_MeshPivotLocation.customLocation)
                {
                    if (pivotLocationType != MB_MeshPivotLocation.boundsCenter)
                    {
                        if (pivotLocationType != MB_MeshPivotLocation.worldOrigin)
                        {
                            Debug.LogError("Unsupported Pivot Location Type: " + pivotLocationType.ToString());
                        }
                        serializableBufferData.meshVerticesShift = Vector3.zero;
                        serializableBufferData.meshVerticiesWereShifted = false;
                        return;
                    }
                    Vector3 max = verticies[0];
                    Vector3 min = verticies[0];
                    for (int i = 1; i < verticies.Length; i++)
                    {
                        Vector3 v = verticies[i];
                        if (v.x > max.x) max.x = v.x;
                        if (v.y > max.y) max.y = v.y;
                        if (v.z > max.z) max.z = v.z;
                        if (v.x < min.x) min.x = v.x;
                        if (v.y < min.y) min.y = v.y;
                        if (v.z < min.z) min.z = v.z;
                    }
                    pivotLocation_wld = (min + max) * 0.5f;
                }
                for (int i = 0; i < verticies.Length; i++)
                {
                    verticies[i] -= pivotLocation_wld;
                }
                serializableBufferData.meshVerticesShift = pivotLocation_wld;
                serializableBufferData.meshVerticiesWereShifted = true;
            }

            // PORTED_RVA: 0x8d1289c
            private static int _NumNonZeroLengthSubmeshTris(SerializableIntArray[] subTris, out int numIndexes)
            {
                numIndexes = 0;
                int count = 0;
                for (int i = 0; i < subTris.Length; i++)
                {
                    int len = subTris[i].data.Length;
                    if (len != 0)
                    {
                        numIndexes += len;
                        count++;
                    }
                }
                return count;
            }

            // PORTED_RVA: 0x8d10ce0
            private void _copyAndAdjustUVsFromMesh(MB2_TextureBakeResults tbr, MB_DynamicGameObject dgo, Mesh mesh, int uvChannel, int vertsIdx, NativeSlice<Vector2> uvsOut, NativeSlice<float> uvsSliceIdx, MeshChannelsCache_NativeArray meshChannelsCache, MB2_LogLevel LOG_LEVEL, MB2_TextureBakeResults textureBakeResults)
            {
                NativeArray<Vector2> rawUVs = meshChannelsCache.GetUVChannelAsNativeArray(uvChannel, mesh);
                int[] assignedSubmesh = new int[rawUVs.Length];
                for (int i = 0; i < assignedSubmesh.Length; i++)
                {
                    assignedSubmesh[i] = -1;
                }
                bool sharedVerts = false;
                for (int i = 0; i < dgo.targetSubmeshIdxs.Length; i++)
                {
                    int[] tris = (dgo._tmpSubmeshTris != null) ? dgo._tmpSubmeshTris[i].data : mesh.GetTriangles(i);
                    float sliceIdx = dgo.textureArraySliceIdx[i];
                    int targetSubmeshIdx = dgo.targetSubmeshIdxs[i];
                    if (LOG_LEVEL >= MB2_LogLevel.trace)
                    {
                        Debug.Log(string.Format("Build UV transform for mesh {0} submesh {1} encapsulatingRect {2}", dgo.name, i, dgo.encapsulatingRect[i]));
                    }
                    bool considerMeshUVs = textureBakeResults.GetConsiderMeshUVs(targetSubmeshIdx, dgo.sourceSharedMaterials[i]);
                    Rect obUVRect = (dgo.obUVRects != null && dgo.obUVRects.Length != 0) ? dgo.obUVRects[i] : new Rect(0f, 0f, 1f, 1f);
                    Rect uvTransform = MB3_TextureCombinerMerging.BuildTransformMeshUV2AtlasRect(considerMeshUVs, dgo.uvRects[i], obUVRect, dgo.sourceMaterialTiling[i], dgo.encapsulatingRect[i]);
                    for (int j = 0; j < tris.Length; j++)
                    {
                        int vIdx = tris[j];
                        if (assignedSubmesh[vIdx] == -1)
                        {
                            assignedSubmesh[vIdx] = i;
                            Vector2 uv = rawUVs[vIdx];
                            uv.x = uvTransform.x + uv.x * uvTransform.width;
                            uv.y = uvTransform.y + uv.y * uvTransform.height;
                            uvsOut[vertsIdx + vIdx] = uv;
                            if (tbr.resultType == MB2_TextureBakeResults.ResultType.textureArray)
                            {
                                uvsSliceIdx[vertsIdx + vIdx] = sliceIdx;
                            }
                        }
                        if (assignedSubmesh[vIdx] != i)
                        {
                            sharedVerts = true;
                        }
                    }
                }
                if (sharedVerts && LOG_LEVEL >= MB2_LogLevel.warn)
                {
                    Debug.LogWarning(dgo.name + "has submeshes which share verticies. Adjusted uvs may not map correctly in combined atlas.");
                }
                if (LOG_LEVEL >= MB2_LogLevel.trace)
                {
                    Debug.Log(string.Format("_copyAndAdjustUVsFromMesh copied {0} verts", rawUVs.Length));
                }
            }

            // PORTED_RVA: 0x8d11258
            private void _CopyAndAdjustUV2FromMesh(MB_IMeshBakerSettings settings, MeshChannelsCache_NativeArray meshChannelsCache, MB_DynamicGameObject dgo, int vertsIdx, MB2_LogLevel LOG_LEVEL)
            {
                NativeArray<Vector2> uv2 = meshChannelsCache.GetUVChannelAsNativeArray(2, dgo._mesh);
                if (settings.lightmapOption == MB2_LightmapOptions.preserve_current_lightmapping)
                {
                    if (uv2.Length == 0)
                    {
                        uv2 = meshChannelsCache.GetUVChannelAsNativeArray(0, dgo._mesh);
                        if (uv2.Length <= 0)
                        {
                            if (LOG_LEVEL >= MB2_LogLevel.warn)
                            {
                                Debug.LogWarning("Mesh " + dgo._mesh + " didn't have uv2s. Generating uv2s.");
                            }
                            uv2 = meshChannelsCache.GetUv2ModifiedAsNativeArray(dgo._mesh);
                        }
                    }
                    Vector2 scale = new Vector2(dgo.lightmapTilingOffset.x, dgo.lightmapTilingOffset.y);
                    Vector2 offset = new Vector2(dgo.lightmapTilingOffset.z, dgo.lightmapTilingOffset.w);
                    for (int i = 0; i < uv2.Length; i++)
                    {
                        Vector2 v;
                        v.x = scale.x * uv2[i].x + offset.x;
                        v.y = scale.y * uv2[i].y + offset.y;
                        uv2s[vertsIdx + i] = v;
                    }
                    if (LOG_LEVEL >= MB2_LogLevel.trace)
                    {
                        Debug.Log("_copyAndAdjustUV2FromMesh copied and modify for preserve current lightmapping " + uv2.Length);
                    }
                }
                else
                {
                    if (uv2.Length == 0)
                    {
                        if (LOG_LEVEL >= MB2_LogLevel.warn)
                        {
                            Debug.LogWarning("Mesh " + dgo._mesh + " didn't have uv2s. Generating uv2s.");
                        }
                        if (settings.lightmapOption == MB2_LightmapOptions.copy_UV2_unchanged_to_separate_rects)
                        {
                            Debug.LogError("Mesh " + dgo._mesh + " did not have a UV2 channel. Nothing to copy when trying to copy UV2 to separate rects. The combined mesh will not lightmap properly. Try using generate new uv2 layout.");
                        }
                        uv2 = meshChannelsCache.GetUv2ModifiedAsNativeArray(dgo._mesh);
                    }
                    MB_MeshCombinerSingle_MeshNativeArrayHelper.NativeSliceCopyTo<Vector2>(uv2, uv2s, vertsIdx);
                    if (LOG_LEVEL >= MB2_LogLevel.trace)
                    {
                        Debug.Log("_copyAndAdjustUV2FromMesh copied without modifying " + uv2.Length);
                    }
                }
            }

            // PORTED_RVA: 0x8d12cd0
            public void CopyUV2unchangedToSeparateRects(List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh, float uv2UnwrappingParamsPackMargin)
            {
                int padding = Mathf.CeilToInt(uv2UnwrappingParamsPackMargin * 8192f);
                if (padding < 1)
                {
                    padding = 1;
                }
                List<Vector2> uv2Sizes = new List<Vector2>(mbDynamicObjectsInCombinedMesh.Count);
                float[] uv2ScaleInLightmap = new float[mbDynamicObjectsInCombinedMesh.Count];
                Rect[] uv2BoundingRects = new Rect[mbDynamicObjectsInCombinedMesh.Count];
                float totalScale = 0f;
                for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
                {
                    MB_DynamicGameObject dgo = mbDynamicObjectsInCombinedMesh[i];
                    float scaleInLightmap = 1f;
                    if (Application.isEditor && dgo._renderer is MeshRenderer)
                    {
                        scaleInLightmap = MBVersion.GetScaleInLightmap((MeshRenderer)dgo._renderer);
                        if (scaleInLightmap <= 0f)
                        {
                            scaleInLightmap = 1f;
                        }
                    }
                    uv2ScaleInLightmap[i] = dgo.meshSize.magnitude * scaleInLightmap;
                    totalScale += uv2ScaleInLightmap[i];
                }
                for (int i = 0; i < uv2ScaleInLightmap.Length; i++)
                {
                    MB_DynamicGameObject dgo = mbDynamicObjectsInCombinedMesh[i];
                    int end = dgo.vertIdx + dgo.numVerts;
                    float minX = uv2s[dgo.vertIdx].x;
                    float maxX = minX;
                    float minY = uv2s[dgo.vertIdx].y;
                    float maxY = minY;
                    for (int j = dgo.vertIdx; j < end; j++)
                    {
                        if (uv2s[j].x < minX) minX = uv2s[j].x;
                        if (uv2s[j].x > maxX) maxX = uv2s[j].x;
                        if (uv2s[j].y < minY) minY = uv2s[j].y;
                        if (uv2s[j].y > maxY) maxY = uv2s[j].y;
                    }
                    uv2BoundingRects[i] = new Rect(minX, minY, maxX - minX, maxY - minY);
                    uv2ScaleInLightmap[i] /= totalScale;
                    uv2Sizes.Add(new Vector2(uv2BoundingRects[i].width * uv2ScaleInLightmap[i] * 8192f, uv2BoundingRects[i].height * uv2ScaleInLightmap[i] * 8192f));
                }
                MB2_TexturePackerRegular packer = new MB2_TexturePackerRegular();
                packer.atlasMustBePowerOfTwo = false;
                AtlasPackingResult[] rects = packer.GetRects(uv2Sizes, 8192, 8192, padding);
                AtlasPackingResult res = rects[0];
                for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
                {
                    MB_DynamicGameObject dgo = mbDynamicObjectsInCombinedMesh[i];
                    Rect origRect = uv2BoundingRects[i];
                    Rect packedRect = res.rects[i];
                    int end = dgo.vertIdx + dgo.numVerts;
                    for (int j = dgo.vertIdx; j < end; j++)
                    {
                        float x = packedRect.x + (uv2s[j].x - origRect.x) / origRect.width * packedRect.width;
                        float y = packedRect.y + (uv2s[j].y - origRect.y) / origRect.height * packedRect.height;
                        uv2s[j] = new Vector2(x, y);
                    }
                    if (res.atlasX != res.atlasY)
                    {
                        if (res.atlasX < res.atlasY)
                        {
                            float ratio = (float)res.atlasX / (float)res.atlasY;
                            for (int j = dgo.vertIdx; j < end; j++)
                            {
                                Vector2 uv = uv2s[j];
                                uv.x *= ratio;
                                uv2s[j] = uv;
                            }
                        }
                        else
                        {
                            float ratio = (float)res.atlasY / (float)res.atlasX;
                            for (int j = dgo.vertIdx; j < end; j++)
                            {
                                Vector2 uv = uv2s[j];
                                uv.y *= ratio;
                                uv2s[j] = uv;
                            }
                        }
                    }
                }
            }

            // PORTED_RVA: 0x8d124d0
            private SerializableIntArray[] GetSubmeshTrisWithShowHideApplied(List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh)
            {
                bool anyHidden = false;
                for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
                {
                    if (!mbDynamicObjectsInCombinedMesh[i].show)
                    {
                        anyHidden = true;
                        break;
                    }
                }
                if (!anyHidden)
                {
                    return submeshTris;
                }
                int[] newLengths = new int[submeshTris.Length];
                SerializableIntArray[] newTris = new SerializableIntArray[submeshTris.Length];
                for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
                {
                    MB_DynamicGameObject dgo = mbDynamicObjectsInCombinedMesh[i];
                    if (dgo.show)
                    {
                        for (int j = 0; j < dgo.submeshNumTris.Length; j++)
                        {
                            newLengths[j] += dgo.submeshNumTris[j];
                        }
                    }
                }
                for (int i = 0; i < newTris.Length; i++)
                {
                    newTris[i] = new SerializableIntArray(newLengths[i]);
                }
                int[] idxs = new int[newTris.Length];
                for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
                {
                    MB_DynamicGameObject dgo = mbDynamicObjectsInCombinedMesh[i];
                    if (dgo.show)
                    {
                        for (int j = 0; j < submeshTris.Length; j++)
                        {
                            int[] src = submeshTris[j].data;
                            int start = dgo.submeshTriIdxs[j];
                            int end = start + dgo.submeshNumTris[j];
                            for (int k = start; k < end; k++)
                            {
                                newTris[j].data[idxs[j]] = src[k];
                                idxs[j]++;
                            }
                        }
                    }
                }
                return newTris;
            }

            // PORTED_RVA: 0x8d13468
            public int[] GetTriangleSizes()
            {
                int[] sizes = new int[submeshTris.Length];
                for (int i = 0; i < submeshTris.Length; i++)
                {
                    sizes[i] = submeshTris[i].data.Length;
                }
                return sizes;
            }

            // PORTED_RVA: 0x8d1086c
            private void _LocalToWorld(Transform t, bool doNorm, bool doTan, int destStartVertsIdx, NativeArray<Vector3> dgoMeshVerts, NativeArray<Vector3> dgoMeshNorms, NativeArray<Vector4> dgoMeshTans, NativeSlice<Vector3> verticies, NativeSlice<Vector3> normals, NativeSlice<Vector4> tangents)
            {
                if (t.lossyScale == Vector3.one)
                {
                    _LocalToWorld_TR(t.rotation, t.position, doNorm, doTan, destStartVertsIdx, dgoMeshVerts, dgoMeshNorms, dgoMeshTans, verticies, normals, tangents);
                }
                else if (t.lossyScale.x > Mathf.Epsilon && t.lossyScale.y > Mathf.Epsilon && t.lossyScale.z > Mathf.Epsilon)
                {
                    Matrix4x4 wld_X_local = t.localToWorldMatrix;
                    _LocalToWorldMatrix_TRS(ref wld_X_local, doNorm, doTan, destStartVertsIdx, dgoMeshVerts, dgoMeshNorms, dgoMeshTans, verticies, normals, tangents);
                }
                else
                {
                    _LocalToWorld_TRS(t.rotation, t.position, t.lossyScale, doNorm, doTan, destStartVertsIdx, dgoMeshVerts, dgoMeshNorms, dgoMeshTans, verticies, normals, tangents);
                }
            }

            // PORTED_RVA: 0x8d1378c
            private static void _LocalToWorldMatrix_TRS(ref Matrix4x4 wld_X_local, bool doNorm, bool doTan, int destStartVertsIdx, NativeSlice<Vector3> dgoMeshVerts, NativeSlice<Vector3> dgoMeshNorms, NativeSlice<Vector4> dgoMeshTans, NativeSlice<Vector3> verticies, NativeSlice<Vector3> normals, NativeSlice<Vector4> tangents)
            {
                Matrix4x4 normMatrix = Matrix4x4.identity;
                if (doNorm || doTan)
                {
                    normMatrix = wld_X_local;
                    normMatrix[0, 3] = 0f;
                    normMatrix[1, 3] = 0f;
                    normMatrix[2, 3] = 0f;
                    normMatrix = normMatrix.inverse.transpose;
                }
                for (int i = 0; i < dgoMeshVerts.Length; i++)
                {
                    verticies[destStartVertsIdx + i] = wld_X_local.MultiplyPoint3x4(dgoMeshVerts[i]);
                    if (doNorm)
                    {
                        normals[destStartVertsIdx + i] = normMatrix.MultiplyPoint3x4(dgoMeshNorms[i]).normalized;
                    }
                    if (doTan)
                    {
                        float w = dgoMeshTans[i].w;
                        Vector3 tan = normMatrix.MultiplyPoint3x4(dgoMeshTans[i]).normalized;
                        tangents[destStartVertsIdx + i] = new Vector4(tan.x, tan.y, tan.z, w);
                    }
                }
            }

            // PORTED_RVA: 0x8d13528
            private static void _LocalToWorld_TR(Quaternion wld_Rot_local, Vector3 position_wld, bool doNorm, bool doTan, int destStartVertsIdx, NativeSlice<Vector3> dgoMeshVerts_local, NativeSlice<Vector3> dgoMeshNorms_local, NativeSlice<Vector4> dgoMeshTans_local, NativeSlice<Vector3> verticies, NativeSlice<Vector3> normals, NativeSlice<Vector4> tangents)
            {
                for (int i = 0; i < dgoMeshVerts_local.Length; i++)
                {
                    verticies[destStartVertsIdx + i] = wld_Rot_local * dgoMeshVerts_local[i] + position_wld;
                    if (doNorm)
                    {
                        normals[destStartVertsIdx + i] = wld_Rot_local * dgoMeshNorms_local[i];
                    }
                    if (doTan)
                    {
                        float w = dgoMeshTans_local[i].w;
                        Vector3 tan = wld_Rot_local * dgoMeshTans_local[i];
                        tangents[destStartVertsIdx + i] = new Vector4(tan.x, tan.y, tan.z, w);
                    }
                }
            }

            // PORTED_RVA: 0x8d13c84
            private static void _LocalToWorld_TRS(Quaternion wld_Rot_local, Vector3 position_wld, Vector3 scale, bool doNorm, bool doTan, int destStartVertsIdx, NativeSlice<Vector3> dgoMeshVerts_local, NativeSlice<Vector3> dgoMeshNorms_local, NativeSlice<Vector4> dgoMeshTans_local, NativeSlice<Vector3> verticies, NativeSlice<Vector3> normals, NativeSlice<Vector4> tangents)
            {
                Vector3 invScale = Vector3.one;
                if (doNorm || doTan)
                {
                    invScale.x = (scale.x < Mathf.Epsilon) ? 0f : (1f / scale.x);
                    invScale.y = (scale.y < Mathf.Epsilon) ? 0f : (1f / scale.y);
                    invScale.z = (scale.z < Mathf.Epsilon) ? 0f : (1f / scale.z);
                }
                for (int i = 0; i < dgoMeshVerts_local.Length; i++)
                {
                    Vector3 v = dgoMeshVerts_local[i];
                    v.x *= scale.x;
                    v.y *= scale.y;
                    v.z *= scale.z;
                    verticies[destStartVertsIdx + i] = wld_Rot_local * v + position_wld;
                    if (doNorm)
                    {
                        Vector3 n = dgoMeshNorms_local[i];
                        n.x *= invScale.x;
                        n.y *= invScale.y;
                        n.z *= invScale.z;
                        normals[destStartVertsIdx + i] = (wld_Rot_local * n).normalized;
                    }
                    if (doTan)
                    {
                        Vector4 t = dgoMeshTans_local[i];
                        float w = t.w;
                        Vector3 tan = new Vector3(t.x * invScale.x, t.y * invScale.y, t.z * invScale.z);
                        tan = (wld_Rot_local * tan).normalized;
                        tangents[destStartVertsIdx + i] = new Vector4(tan.x, tan.y, tan.z, w);
                    }
                }
            }
        }

        public Stopwatch db_showHideGameObjects = new Stopwatch();
        public Stopwatch db_addDeleteGameObjects = new Stopwatch();
        public Stopwatch db_addDeleteGameObjects_CollectMeshData = new Stopwatch();
        public Stopwatch db_addDeleteGameObjects_CollectMeshData_a = new Stopwatch();
        public Stopwatch db_addDeleteGameObjects_CollectMeshData_b = new Stopwatch();
        public Stopwatch db_addDeleteGameObjects_CollectMeshData_c = new Stopwatch();
        public Stopwatch db_addDeleteGameObjects_InitFromMeshCombiner = new Stopwatch();
        public Stopwatch db_addDeleteGameObjects_Init = new Stopwatch();
        public Stopwatch db_addDeleteGameObjects_CopyArraysFromPreviousBakeBuffersToNewBuffers = new Stopwatch();
        public Stopwatch db_addDeleteGameObjects_CopyFromDGOMeshToBuffers = new Stopwatch();
        public Stopwatch db_apply = new Stopwatch();
        public Stopwatch db_applyShowHide = new Stopwatch();
        public Stopwatch db_updateGameObjects = new Stopwatch();
        [SerializeField]
        protected List<GameObject> objectsInCombinedMesh = new List<GameObject>();
        [SerializeField]
        private int lightmapIndex = -1;
        [SerializeField]
        private List<MB_DynamicGameObject> mbDynamicObjectsInCombinedMesh = new List<MB_DynamicGameObject>();
        private Dictionary<GameObject, MB_DynamicGameObject> _instance2combined_map = new Dictionary<GameObject, MB_DynamicGameObject>();
        [SerializeField]
        private MB_MeshVertexChannelFlags channelsLastBake;
        [SerializeField]
        private Vector3[] verts = new Vector3[0];
        [SerializeField]
        private Vector3[] normals = new Vector3[0];
        [SerializeField]
        private Vector4[] tangents = new Vector4[0];
        [SerializeField]
        private Vector2[] uvs = new Vector2[0];
        [SerializeField]
        private float[] uvsSliceIdx = new float[0];
        [SerializeField]
        private Vector2[] uv2s = new Vector2[0];
        [SerializeField]
        private Vector2[] uv3s = new Vector2[0];
        [SerializeField]
        private Vector2[] uv4s = new Vector2[0];
        [SerializeField]
        private Vector2[] uv5s = new Vector2[0];
        [SerializeField]
        private Vector2[] uv6s = new Vector2[0];
        [SerializeField]
        private Vector2[] uv7s = new Vector2[0];
        [SerializeField]
        private Vector2[] uv8s = new Vector2[0];
        [SerializeField]
        private Color[] colors = new Color[0];
        [SerializeField]
        private SerializableIntArray[] submeshTris = new SerializableIntArray[0];
        [SerializeField]
        private Matrix4x4[] bindPoses = new Matrix4x4[0];
        [SerializeField]
        private Transform[] bones = new Transform[0];
        [SerializeField]
        internal MBBlendShape[] blendShapes = new MBBlendShape[0];
        internal BufferDataFromPreviousBake bufferDataFromPrevious;
        [SerializeField]
        private MeshCreationConditions _meshBirth;
        [SerializeField]
        private Mesh _mesh;
        internal IVertexAndTriangleProcessor _vertexAndTriProcessor;
        protected MB_IMeshCombinerSingle_BoneProcessor _boneProcessor;
        internal MB_MeshCombinerSingle_BlendShapeProcessor _blendShapeProcessor;
        protected IMeshChannelsCacheTaggingInterface _meshChannelsCache;
        private GameObject[] empty = new GameObject[0];
        private int[] emptyIDs = new int[0];

        public override MB2_TextureBakeResults textureBakeResults
        {
            // PORTED_RVA: 0x8ce477c
            set
            {
                if (verts.Length > 0 && _textureBakeResults != value && _textureBakeResults != null && LOG_LEVEL >= MB2_LogLevel.warn)
                {
                    Debug.LogWarning("If Texture Bake Result is changed then objects currently in combined mesh may be invalid.");
                }
                _textureBakeResults = value;
            }
        }

        public override MB_RenderType renderType
        {
            // PORTED_RVA: 0x8ce48b4
            set
            {
                if (value == MB_RenderType.skinnedMeshRenderer && _renderType == MB_RenderType.meshRenderer && verts.Length > 0 && (bones == null || bones.Length == 0))
                {
                    Debug.LogError("Can't set the render type to SkinnedMeshRenderer without clearing the mesh first. Try deleting the CombinedMesh scene object.");
                }
                _renderType = value;
            }
        }

        public override GameObject resultSceneObject
        {
            // PORTED_RVA: 0x8ce4968
            set
            {
                if (_resultSceneObject != value && _resultSceneObject != null)
                {
                    _targetRenderer = null;
                    if (_mesh != null && LOG_LEVEL >= MB2_LogLevel.warn)
                    {
                        Debug.LogWarning("Result Scene Object was changed when this mesh baker component had a reference to a mesh. If mesh is being used by another object make sure to reset the mesh to none before baking to avoid overwriting the other mesh.");
                    }
                }
                _resultSceneObject = value;
            }
        }

        // PORTED_RVA: 0x8ce4510
        protected override void Dispose(bool disposing)
        {
            if (!IsDisposed())
            {
                base.Dispose(disposing);
                if (_boneProcessor != null)
                {
                    _boneProcessor.DisposeOfTemporarySMRData();
                    _boneProcessor.Dispose();
                    _boneProcessor = null;
                }
                if (_blendShapeProcessor != null)
                {
                    _blendShapeProcessor.Dispose();
                    _blendShapeProcessor = null;
                }
                if (_meshChannelsCache != null)
                {
                    _meshChannelsCache.Dispose();
                    _meshChannelsCache = null;
                }
                if (_vertexAndTriProcessor != null)
                {
                    _vertexAndTriProcessor.Dispose();
                }
            }
        }

        // PORTED_RVA: 0x8ce489c
        public int GetVertexCount()
        {
            return verts.Length;
        }

        // PORTED_RVA: 0x8ce4ab0
        private MB_DynamicGameObject instance2Combined_MapGet(GameObject gameObjectID)
        {
            return _instance2combined_map[gameObjectID];
        }

        // PORTED_RVA: 0x8ce4b08
        private void instance2Combined_MapAdd(GameObject gameObjectID, MB_DynamicGameObject dgo)
        {
            _instance2combined_map.Add(gameObjectID, dgo);
        }

        // PORTED_RVA: 0x8ce4b70
        private int instance2Combined_MapCount()
        {
            return _instance2combined_map.Count;
        }

        // PORTED_RVA: 0x8ce4bc0
        private void instance2Combined_MapClear()
        {
            _instance2combined_map.Clear();
        }

        // PORTED_RVA: 0x8ce4c10
        private bool instance2Combined_MapContainsKey(GameObject gameObjectID)
        {
            return _instance2combined_map.ContainsKey(gameObjectID);
        }

        // PORTED_RVA: 0x8ce4c68
        private bool InstanceID2DGO(int instanceID, out MB_DynamicGameObject dgoGameObject)
        {
            for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
            {
                if (mbDynamicObjectsInCombinedMesh[i].instanceID == instanceID)
                {
                    dgoGameObject = mbDynamicObjectsInCombinedMesh[i];
                    return true;
                }
            }
            dgoGameObject = null;
            return false;
        }

        // PORTED_RVA: 0x8ce4d48
        public override int GetNumObjectsInCombined()
        {
            return mbDynamicObjectsInCombinedMesh.Count;
        }

        // PORTED_RVA: 0x8ce4d90
        public override List<GameObject> GetObjectsInCombined()
        {
            List<GameObject> list = new List<GameObject>();
            list.AddRange(objectsInCombinedMesh);
            return list;
        }

        // PORTED_RVA: 0x8ce4e30
        public Mesh GetMesh()
        {
            if (_mesh == null)
            {
                _mesh = _NewMesh();
            }
            return _mesh;
        }

        // PORTED_RVA: 0x8ce4f48
        public MeshCreationConditions SetMesh(Mesh m)
        {
            if (m == null)
            {
                _meshBirth = MeshCreationConditions.NoMesh;
            }
            else
            {
                _meshBirth = MeshCreationConditions.AssignedByUser;
            }
            _mesh = m;
            return _meshBirth;
        }

        // PORTED_RVA: 0x8ce4fd8
        public Transform[] GetBones()
        {
            return bones;
        }

        // PORTED_RVA: 0x8ce4fe0
        public override int GetLightmapIndex()
        {
            if (settings.lightmapOption == MB2_LightmapOptions.generate_new_UV2_layout || settings.lightmapOption == MB2_LightmapOptions.preserve_current_lightmapping)
            {
                return lightmapIndex;
            }
            return -1;
        }

        // PORTED_RVA: 0x8ce5114
        public override int GetNumVerticesFor(GameObject go)
        {
            return GetNumVerticesFor(go.GetInstanceID());
        }

        // PORTED_RVA: 0x8ce514c
        public override int GetNumVerticesFor(int instanceID)
        {
            MB_DynamicGameObject dgo = null;
            InstanceID2DGO(instanceID, out dgo);
            if (dgo != null)
            {
                return dgo.numVerts;
            }
            return -1;
        }

        // PORTED_RVA: 0x8ce5174
        private bool _Initialize(int numResultMats)
        {
            if (mbDynamicObjectsInCombinedMesh.Count == 0)
            {
                lightmapIndex = -1;
            }
            if (_mesh == null)
            {
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    MB2_Log.LogDebug("_initialize Creating new Mesh");
                }
                _mesh = GetMesh();
            }
            if (instance2Combined_MapCount() != mbDynamicObjectsInCombinedMesh.Count)
            {
                instance2Combined_MapClear();
                for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
                {
                    if (mbDynamicObjectsInCombinedMesh[i] != null)
                    {
                        if (mbDynamicObjectsInCombinedMesh[i].gameObject == null)
                        {
                            Debug.LogError("This MeshBaker contains information from a previous bake that is incomlete. It may have been baked by a previous version of Mesh Baker. If you are trying to update/modify a previously baked combined mesh. Try doing the original bake.");
                            return false;
                        }
                        instance2Combined_MapAdd(mbDynamicObjectsInCombinedMesh[i].gameObject, mbDynamicObjectsInCombinedMesh[i]);
                    }
                }
            }
            if (LOG_LEVEL >= MB2_LogLevel.trace)
            {
                Debug.Log(string.Format("_initialize numObjsInCombined={0}", mbDynamicObjectsInCombinedMesh.Count));
            }
            return true;
        }

        // PORTED_RVA: 0x8ce54a8
        private bool _collectMaterialTriangles(Mesh m, MB_DynamicGameObject dgo, Material[] sharedMaterials, OrderedDictionary sourceMats2submeshIdx_map)
        {
            int numSubmeshes = m.subMeshCount;
            if (sharedMaterials.Length < numSubmeshes)
            {
                numSubmeshes = sharedMaterials.Length;
            }
            dgo._tmpSubmeshTris = new SerializableIntArray[numSubmeshes];
            dgo.targetSubmeshIdxs = new int[numSubmeshes];
            for (int i = 0; i < numSubmeshes; i++)
            {
                if (_textureBakeResults.doMultiMaterial || _textureBakeResults.resultType == MB2_TextureBakeResults.ResultType.textureArray)
                {
                    if (!sourceMats2submeshIdx_map.Contains(sharedMaterials[i]))
                    {
                        Debug.LogError("Object " + dgo.name + " has a material that was not found in the result materials maping. " + sharedMaterials[i]);
                        return false;
                    }
                    dgo.targetSubmeshIdxs[i] = (int)sourceMats2submeshIdx_map[sharedMaterials[i]];
                }
                else
                {
                    dgo.targetSubmeshIdxs[i] = 0;
                }
                dgo._tmpSubmeshTris[i] = new SerializableIntArray();
                dgo._tmpSubmeshTris[i].data = m.GetTriangles(i);
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    MB2_Log.LogDebug("Collecting triangles for: " + dgo.name + " submesh:" + i + " maps to submesh:" + dgo.targetSubmeshIdxs[i] + " added:" + dgo._tmpSubmeshTris[i].data.Length, LOG_LEVEL);
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8ce5ac4
        private bool _collectOutOfBoundsUVRects2(Mesh m, MB_DynamicGameObject dgo, Material[] sharedMaterials, OrderedDictionary sourceMats2submeshIdx_map, Dictionary<int, MB_Utility.MeshAnalysisResult[]> meshAnalysisResults)
        {
            if (_textureBakeResults == null)
            {
                Debug.LogError("Need to bake textures into combined material");
                return false;
            }
            MB_Utility.MeshAnalysisResult[] results;
            if (!meshAnalysisResults.TryGetValue(m.GetInstanceID(), out results))
            {
                int subMeshCount = m.subMeshCount;
                results = new MB_Utility.MeshAnalysisResult[subMeshCount];
                for (int i = 0; i < subMeshCount; i++)
                {
                    _meshChannelsCache.hasOutOfBoundsUVs(m, ref results[i], i);
                }
                meshAnalysisResults.Add(m.GetInstanceID(), results);
            }
            int numMats = sharedMaterials.Length;
            if (numMats > m.subMeshCount)
            {
                numMats = m.subMeshCount;
            }
            dgo.obUVRects = new Rect[numMats];
            for (int i = 0; i < numMats; i++)
            {
                if (_textureBakeResults.GetConsiderMeshUVs(dgo.targetSubmeshIdxs[i], sharedMaterials[i]))
                {
                    dgo.obUVRects[i] = results[i].uvRect;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8ce5e34
        private bool _validateTextureBakeResults()
        {
            if (_textureBakeResults == null)
            {
                Debug.LogError("Texture Bake Results is null. Can't combine meshes.");
                return false;
            }
            if (_textureBakeResults.materialsAndUVRects == null || _textureBakeResults.materialsAndUVRects.Length == 0)
            {
                Debug.LogError("Texture Bake Results has no materials in material to sourceUVRect map. Try baking materials. Can't combine meshes. If you are trying to combine meshes without combining materials, try removing the Texture Bake Result.");
                return false;
            }
            if (_textureBakeResults.NumResultMaterials() == 0)
            {
                Debug.LogError("Texture Bake Results has no result materials. Try baking materials. Can't combine meshes.");
                return false;
            }
            return true;
        }

        // PORTED_RVA: 0x8ce5f5c
        internal bool _AddToCombined(GameObject[] goToAdd, int[] goToDelete, bool disableRendererInSource)
        {
            Stopwatch sw = null;
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                sw = new Stopwatch();
                sw.Start();
            }
            if (!_validateTextureBakeResults())
            {
                return false;
            }
            if (!ValidateTargRendererAndMeshAndResultSceneObj())
            {
                return false;
            }
            if (outputOption != MB2_OutputOptions.bakeMeshAssetsInPlace && settings.renderType == MB_RenderType.skinnedMeshRenderer && (_targetRenderer == null || !(_targetRenderer is SkinnedMeshRenderer)))
            {
                Debug.LogError("Target renderer must be set and must be a SkinnedMeshRenderer");
                return false;
            }
            if (settings.doBlendShapes && settings.renderType != MB_RenderType.skinnedMeshRenderer)
            {
                Debug.LogError("If doBlendShapes is set then RenderType must be skinnedMeshRenderer.");
                return false;
            }
            GameObject[] _goToAdd = (goToAdd == null) ? empty : (GameObject[])goToAdd.Clone();
            int[] _goToDelete = (goToDelete == null) ? emptyIDs : (int[])goToDelete.Clone();
            if (_mesh == null)
            {
                DestroyMesh();
            }
            int numResultMats = _textureBakeResults.NumResultMaterials();
            if (!_Initialize(numResultMats))
            {
                return false;
            }
            if (_mesh.vertexCount > 0 && _instance2combined_map.Count == 0)
            {
                Debug.LogWarning("There were vertices in the combined mesh but nothing in the MeshBaker buffers. If you are trying to bake in the editor and modify at runtime, make sure 'Clear Buffers After Bake' is unchecked.");
            }
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("==== Calling _addToCombined objs adding:" + _goToAdd.Length + " objs deleting:" + _goToDelete.Length + " fixOutOfBounds:" + textureBakeResults.DoAnyResultMatsUseConsiderMeshUVs() + " doMultiMaterial:" + textureBakeResults.doMultiMaterial + " disableRenderersInSource:" + disableRendererInSource);
                if (LOG_LEVEL >= MB2_LogLevel.trace)
                {
                    for (int i = 0; i < _goToAdd.Length; i++)
                    {
                        sb.AppendLine("    adding obj[" + i + "]=" + _goToAdd[i]);
                    }
                    HashSet<int> delSet = new HashSet<int>(_goToDelete);
                    for (int i = 0; i < objectsInCombinedMesh.Count; i++)
                    {
                        if (delSet.Contains(objectsInCombinedMesh[i].gameObject.GetInstanceID()))
                        {
                            sb.AppendLine("    deleting in combined:" + objectsInCombinedMesh[i]);
                        }
                        else
                        {
                            sb.AppendLine("    keeping in combined:" + objectsInCombinedMesh[i]);
                        }
                    }
                }
                Debug.Log(sb);
            }
            if (_textureBakeResults.NumResultMaterials() == 0)
            {
                Debug.LogError("No resultMaterials in this TextureBakeResults. Try baking textures.");
                return false;
            }
            if (!settings.clearBuffersAfterBake && mbDynamicObjectsInCombinedMesh.Count > 0)
            {
                if (_mesh == null)
                {
                    Debug.LogError("Trying to add and delete to a combined mesh that was previously baked but the mesh is null.");
                    return false;
                }
                if (_mesh.vertexCount != bufferDataFromPrevious.numVertsBaked)
                {
                    Debug.LogError("Trying to add and delete to a combined mesh that was previously baked but the mesh vertex count is different. " + _mesh.vertexCount + " != " + bufferDataFromPrevious.numVertsBaked);
                    return false;
                }
            }
            OrderedDictionary sourceMats2submeshIdx_map = BuildSourceMatsToSubmeshIdxMap(numResultMats);
            if (sourceMats2submeshIdx_map == null)
            {
                return false;
            }
            bool uvsSliceIdx_w = settings.doUV && textureBakeResults.resultType == MB2_TextureBakeResults.ResultType.textureArray;
            MB_MeshVertexChannelFlags newChannels = MeshBakerSettingsUtility.GetMeshChannelsAsFlags(settings, true, uvsSliceIdx_w);
            if (!settings.clearBuffersAfterBake && channelsLastBake != MB_MeshVertexChannelFlags.none && mbDynamicObjectsInCombinedMesh.Count > 0 && channelsLastBake != newChannels)
            {
                Debug.LogError("There is data in the combined mesh and channels have changed since previous bake. Can't bake:\n channelsLastBake:" + channelsLastBake.ToString() + "\n channels current bake: " + newChannels.ToString());
                return false;
            }
            if (_vertexAndTriProcessor != null && !_vertexAndTriProcessor.IsDisposed())
            {
                _vertexAndTriProcessor.Dispose();
            }
            bool doNativeArrays = _UseNativeArrayAPIorNot();
            _meshChannelsCache = Create_MeshChannelsCache(doNativeArrays, LOG_LEVEL, settings.lightmapOption);
            _vertexAndTriProcessor = Create_VertexAndTriangleProcessor(doNativeArrays);
            IVertexAndTriangleProcessor oldMeshData = Create_VertexAndTriangleProcessor(doNativeArrays);
            _blendShapeProcessor = new MB_MeshCombinerSingle_BlendShapeProcessor(this);
            _boneProcessor = Create_BoneProcessor(doNativeArrays);
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log(doNativeArrays ? "using NativeArray mesh API" : "using simple mesh API");
            }
            try
            {
                return __AddToCombined(_goToAdd, _goToDelete, disableRendererInSource, numResultMats, sourceMats2submeshIdx_map, ref oldMeshData, newChannels, sw);
            }
            finally
            {
                _meshChannelsCache.Dispose();
                _boneProcessor.DisposeOfTemporarySMRData();
                oldMeshData.Dispose();
                for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
                {
                    mbDynamicObjectsInCombinedMesh[i].UnInitialize();
                }
            }
        }

        // PORTED_RVA: 0x8ce7930
        internal bool __AddToCombined(GameObject[] _goToAdd, int[] _goToDelete, bool disableRendererInSource, int numResultMats, OrderedDictionary sourceMats2submeshIdx_map, ref IVertexAndTriangleProcessor oldMeshData, MB_MeshVertexChannelFlags newChannels, Stopwatch sw)
        {
            UVAdjuster_Atlas uvAdjuster = new UVAdjuster_Atlas(textureBakeResults, LOG_LEVEL);
            List<MB_DynamicGameObject> toAddDGOs = new List<MB_DynamicGameObject>();
            for (int i = 0; i < _goToAdd.Length; i++)
            {
                if (instance2Combined_MapContainsKey(_goToAdd[i]) && Array.FindIndex(_goToDelete, o => o == _goToAdd[i].GetInstanceID()) == -1)
                {
                    if (LOG_LEVEL >= MB2_LogLevel.warn)
                    {
                        Debug.LogWarning("Object " + _goToAdd[i].name + " has already been added. This MeshBaker may have been baked previously with 'Clear Buffers After Bake' unchecked. You can clear the buffers by checking 'Clear Buffers After Bake' and baking. If you want to update a combined mesh by baking several times, you should uncheck 'Clear Buffers After Bake'.");
                    }
                    _goToAdd[i] = null;
                    continue;
                }
                MB_DynamicGameObject dgo = new MB_DynamicGameObject();
                dgo.InitializeNew(false, _goToAdd[i]);
                if (dgo._renderer == null)
                {
                    Debug.LogError("Object " + dgo.gameObject.name + " does not have a Renderer");
                    _goToAdd[i] = null;
                    return false;
                }
                Material[] sharedMaterials = dgo._renderer.sharedMaterials;
                if (LOG_LEVEL >= MB2_LogLevel.trace)
                {
                    Debug.Log(string.Format("Getting {0} shared materials for {1}", sharedMaterials.Length, dgo.gameObject));
                }
                if (sharedMaterials == null)
                {
                    Debug.LogError("Object " + dgo.name + " does not have a Renderer");
                    _goToAdd[i] = null;
                    return false;
                }
                Mesh mesh = dgo._mesh;
                if (mesh == null)
                {
                    Debug.LogError("Object " + dgo.gameObject.name + " MeshFilter or SkinnedMeshRenderer had no mesh");
                    _goToAdd[i] = null;
                    return false;
                }
                if (MBVersion.IsRunningAndMeshNotReadWriteable(mesh))
                {
                    Debug.LogError("Object " + dgo.gameObject.name + " Mesh Importer has read/write flag set to 'false'. This needs to be set to 'true' in order to read data from this mesh.");
                    _goToAdd[i] = null;
                    return false;
                }
                if (sharedMaterials.Length > mesh.subMeshCount)
                {
                    Array.Resize(ref sharedMaterials, mesh.subMeshCount);
                }
                if (_goToAdd[i] != null)
                {
                    toAddDGOs.Add(dgo);
                    dgo.name = string.Format("{0} {1}", _goToAdd[i].ToString(), _goToAdd[i].GetInstanceID());
                    dgo.instanceID = _goToAdd[i].GetInstanceID();
                    dgo.gameObject = _goToAdd[i];
                    dgo.numVerts = mesh.vertexCount;
                    dgo.sourceSharedMaterials = sharedMaterials;
                }
            }
            for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
            {
                if (!mbDynamicObjectsInCombinedMesh[i]._initialized)
                {
                    if (!mbDynamicObjectsInCombinedMesh[i].Initialize(false))
                    {
                        Debug.LogError("Object " + mbDynamicObjectsInCombinedMesh[i].gameObject.name + " does not have a Renderer");
                        return false;
                    }
                }
            }
            db_addDeleteGameObjects_CollectMeshData.Start();
            db_addDeleteGameObjects_CollectMeshData_a.Start();
            _meshChannelsCache.CollectChannelDataForAllMeshesInList(mbDynamicObjectsInCombinedMesh, toAddDGOs, newChannels, settings.renderType, settings.doBlendShapes);
            db_addDeleteGameObjects_CollectMeshData_a.Stop();
            int[] totalDeleteSubmeshTris = new int[numResultMats];
            _boneProcessor.BuildBoneIdx2DGOMapIfNecessary(_goToDelete);
            int totalDeleteVerts = 0;
            int totalDeleteBlendShapes = 0;
            for (int i = 0; i < _goToDelete.Length; i++)
            {
                MB_DynamicGameObject dgo = null;
                InstanceID2DGO(_goToDelete[i], out dgo);
                if (dgo != null)
                {
                    dgo.Initialize(true);
                    totalDeleteVerts += dgo.numVerts;
                    totalDeleteBlendShapes += dgo.numBlendShapes;
                    if (settings.renderType == MB_RenderType.skinnedMeshRenderer)
                    {
                        _boneProcessor.RemoveBonesForDgosWeAreDeleting(dgo);
                    }
                    for (int j = 0; j < dgo.submeshNumTris.Length; j++)
                    {
                        totalDeleteSubmeshTris[j] += dgo.submeshNumTris[j];
                    }
                }
                else if (LOG_LEVEL >= MB2_LogLevel.warn)
                {
                    Debug.LogWarning("Trying to delete an object that is not in combined mesh");
                }
            }
            db_addDeleteGameObjects_CollectMeshData_b.Start();
            for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
            {
                if (!mbDynamicObjectsInCombinedMesh[i]._beingDeleted)
                {
                    MB_DynamicGameObject dgo = mbDynamicObjectsInCombinedMesh[i];
                    if (settings.renderType == MB_RenderType.skinnedMeshRenderer && !_boneProcessor.GetCachedSMRMeshData(dgo))
                    {
                        Debug.LogError("Object " + dgo.gameObject.name + " could not retrieve skinning data");
                        return false;
                    }
                }
            }
            db_addDeleteGameObjects_CollectMeshData_b.Stop();
            db_addDeleteGameObjects_CollectMeshData.Stop();
            Dictionary<int, MB_Utility.MeshAnalysisResult[]> meshAnalysisResultsCache = new Dictionary<int, MB_Utility.MeshAnalysisResult[]>();
            int[] totalAddSubmeshTris = new int[numResultMats];
            int totalAddVerts = 0;
            int totalAddBlendShapes = 0;
            for (int i = 0; i < toAddDGOs.Count; i++)
            {
                MB_DynamicGameObject dgo = toAddDGOs[i];
                Material[] sharedMaterials = dgo.sourceSharedMaterials;
                Mesh mesh = dgo._mesh;
                if (!uvAdjuster.MapSharedMaterialsToAtlasRects(sharedMaterials, false, mesh, _meshChannelsCache, meshAnalysisResultsCache, sourceMats2submeshIdx_map, dgo.gameObject, dgo))
                {
                    _goToAdd[i] = null;
                    return false;
                }
                if (_goToAdd[i] != null)
                {
                    if (settings.doBlendShapes)
                    {
                        dgo.numBlendShapes = mesh.blendShapeCount;
                    }
                    Renderer r = dgo._renderer;
                    if (lightmapIndex == -1)
                    {
                        lightmapIndex = r.lightmapIndex;
                    }
                    if (settings.lightmapOption == MB2_LightmapOptions.preserve_current_lightmapping)
                    {
                        if (lightmapIndex != r.lightmapIndex && LOG_LEVEL >= MB2_LogLevel.warn)
                        {
                            Debug.LogWarning("Object " + dgo.gameObject.name + " has a different lightmap index. Lightmapping will not work.");
                        }
                        if (!MBVersion.GetActive(dgo.gameObject) && LOG_LEVEL >= MB2_LogLevel.warn)
                        {
                            Debug.LogWarning("Object " + dgo.gameObject.name + " is inactive. Can only get lightmap index of active objects.");
                        }
                        if (r.lightmapIndex == -1 && LOG_LEVEL >= MB2_LogLevel.warn)
                        {
                            Debug.LogWarning("Object " + dgo.gameObject.name + " does not have an index to a lightmap.");
                        }
                    }
                    dgo.lightmapIndex = r.lightmapIndex;
                    dgo.lightmapTilingOffset = MBVersion.GetLightmapTilingOffset(r);
                    if (!_collectMaterialTriangles(mesh, dgo, sharedMaterials, sourceMats2submeshIdx_map))
                    {
                        return false;
                    }
                    dgo.meshSize = r.bounds.size;
                    dgo.submeshNumTris = new int[numResultMats];
                    dgo.submeshTriIdxs = new int[numResultMats];
                    dgo.sourceSharedMaterials = sharedMaterials;
                    if (textureBakeResults.DoAnyResultMatsUseConsiderMeshUVs() && !_collectOutOfBoundsUVRects2(mesh, dgo, sharedMaterials, sourceMats2submeshIdx_map, meshAnalysisResultsCache))
                    {
                        return false;
                    }
                    if (settings.renderType == MB_RenderType.skinnedMeshRenderer)
                    {
                        db_addDeleteGameObjects_CollectMeshData.Start();
                        db_addDeleteGameObjects_CollectMeshData_c.Start();
                        if (!_boneProcessor.GetCachedSMRMeshData(dgo))
                        {
                            return false;
                        }
                        db_addDeleteGameObjects_CollectMeshData_c.Stop();
                        db_addDeleteGameObjects_CollectMeshData.Stop();
                    }
                    if (settings.assignToMeshCustomizer != null)
                    {
                        if (_UseNativeArrayAPIorNot())
                        {
                            if (!(settings.assignToMeshCustomizer is IAssignToMeshCustomizer_NativeArrays))
                            {
                                Debug.LogError("Assign To Mesh Customizer must implement IAssignToMeshCustomizer_NativeArrays");
                                return false;
                            }
                        }
                        else if (!(settings.assignToMeshCustomizer is IAssignToMeshCustomizer_SimpleAPI))
                        {
                            Debug.LogError("Assign To Mesh Customizer must implemennt IAssignToMeshCustomizer_SimpleAPI");
                            return false;
                        }
                    }
                    totalAddVerts += dgo.numVerts;
                    totalAddBlendShapes += dgo.numBlendShapes;
                    for (int j = 0; j < dgo._tmpSubmeshTris.Length; j++)
                    {
                        totalAddSubmeshTris[dgo.targetSubmeshIdxs[j]] += dgo._tmpSubmeshTris[j].data.Length;
                    }
                    dgo.invertTriangles = IsMirrored(dgo.gameObject.transform.localToWorldMatrix);
                }
            }
            for (int i = 0; i < _goToAdd.Length; i++)
            {
                if (_goToAdd[i] != null && disableRendererInSource)
                {
                    MB_Utility.DisableRendererInSource(_goToAdd[i]);
                    if (LOG_LEVEL == MB2_LogLevel.trace)
                    {
                        Debug.Log("Disabling renderer on " + _goToAdd[i].name + " id=" + _goToAdd[i].GetInstanceID());
                    }
                }
            }
            if (!MB_MeshCombinerSingle_SubCombiner._AddToCombined(this, newChannels, totalAddVerts, totalDeleteVerts, numResultMats, totalAddBlendShapes, totalDeleteBlendShapes, totalAddSubmeshTris, totalDeleteSubmeshTris, _goToDelete, toAddDGOs, _goToAdd, uvAdjuster, ref oldMeshData, sw))
            {
                return false;
            }
            _bakeStatus = MeshCombiningStatus.readyForApply;
            return true;
        }

        // PORTED_RVA: 0x8ce95bc
        private Transform[] _getBones(Renderer r, bool isSkinnedMeshWithBones)
        {
            return MBVersion.GetBones(r, isSkinnedMeshWithBones);
        }

        // PORTED_RVA: 0x8ce95c8
        public override bool Apply(GenerateUV2Delegate uv2GenerationMethod)
        {
            db_apply.Start();
            bool res = MB_MeshCombinerSingle_SubCombiner.Apply(this, uv2GenerationMethod);
            db_apply.Stop();
            return res;
        }

        // PORTED_RVA: 0x8ce9624
        public virtual void ApplyShowHide()
        {
            db_applyShowHide.Start();
            if (_validationLevel > MB2_ValidationLevel.none && !ValidateTargRendererAndMeshAndResultSceneObj())
            {
                return;
            }
            MB_MeshCombinerSingle_SubCombiner.ApplyShowHide(this);
            db_applyShowHide.Stop();
        }

        // PORTED_RVA: 0x8ce9680
        public override bool Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool uv2, bool uv3, bool uv4, bool colors, bool bones = false, bool blendShapesFlag = false, GenerateUV2Delegate uv2GenerationMethod = null)
        {
            db_apply.Start();
            bool res = MB_MeshCombinerSingle_SubCombiner.Apply(this, triangles, vertices, normals, tangents, uvs, uv2, uv3, uv4, colors, bones, blendShapesFlag, uv2GenerationMethod);
            db_apply.Stop();
            return res;
        }

        // PORTED_RVA: 0x8ce9768
        public override bool Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool uv2, bool uv3, bool uv4, bool uv5, bool uv6, bool uv7, bool uv8, bool colors, bool bones = false, bool blendShapesFlag = false, GenerateUV2Delegate uv2GenerationMethod = null)
        {
            db_apply.Start();
            bool res = MB_MeshCombinerSingle_SubCombiner.Apply(this, triangles, vertices, normals, tangents, uvs, uv2, uv3, uv4, uv5, uv6, uv7, uv8, colors, bones, blendShapesFlag, false, uv2GenerationMethod);
            db_apply.Stop();
            return res;
        }

        // PORTED_RVA: 0x8ce9884
        public override bool UpdateGameObjects(GameObject[] gos, bool recalcBounds, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateColors, bool updateSkinningInfo)
        {
            db_updateGameObjects.Start();
            bool res = _UpdateGameObjects(gos, recalcBounds, updateVertices, updateNormals, updateTangents, updateUV, updateUV2, updateUV3, updateUV4, false, false, false, false, updateColors, updateSkinningInfo);
            db_updateGameObjects.Stop();
            return res;
        }

        // PORTED_RVA: 0x8cea3d8
        public override bool UpdateGameObjects(GameObject[] gos, bool recalcBounds, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateUV5, bool updateUV6, bool updateUV7, bool updateUV8, bool updateColors, bool updateSkinningInfo)
        {
            db_updateGameObjects.Start();
            bool res = _UpdateGameObjects(gos, recalcBounds, updateVertices, updateNormals, updateTangents, updateUV, updateUV2, updateUV3, updateUV4, updateUV5, updateUV6, updateUV7, updateUV8, updateColors, updateSkinningInfo);
            db_updateGameObjects.Stop();
            return res;
        }

        // PORTED_RVA: 0x8ce9978
        internal bool _UpdateGameObjects(GameObject[] gos, bool recalcBounds, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateUV5, bool updateUV6, bool updateUV7, bool updateUV8, bool updateColors, bool updateSkinningInfo)
        {
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log("UpdateGameObjects called on " + gos.Length + " objects.");
            }
            int numResultMats = 1;
            if (textureBakeResults.doMultiMaterial)
            {
                numResultMats = textureBakeResults.NumResultMaterials();
            }
            if (!_Initialize(numResultMats))
            {
                return false;
            }
            bool uvsSliceIdx_w = settings.doUV && textureBakeResults.resultType == MB2_TextureBakeResults.ResultType.textureArray;
            MB_MeshVertexChannelFlags newChannels = MeshBakerSettingsUtility.GetMeshChannelsAsFlags(settings, true, uvsSliceIdx_w);
            if (channelsLastBake != newChannels)
            {
                Debug.LogError("Channels changed since previous bake. Can't Update GameObjects.");
                return false;
            }
            if (_bakeStatus != MeshCombiningStatus.preAddDeleteOrUpdate)
            {
                Debug.LogError("Bake Status of combiner was not 'preAddDeleteOrUpdate'. This can happen if AddDeleteGameObjects or UpdateGameObjects is called twice without calling Apply. You can call 'ClearBuffers' to reset the combiner.");
                return false;
            }
            if (_mesh.vertexCount > 0 && _instance2combined_map.Count == 0)
            {
                Debug.LogWarning("There were vertices in the combined mesh but nothing in the MeshBaker buffers. If you are trying to bake in the editor and modify at runtime, make sure 'Clear Buffers After Bake' is unchecked.");
            }
            if (settings.assignToMeshCustomizer != null)
            {
                if (_UseNativeArrayAPIorNot())
                {
                    if (!(settings.assignToMeshCustomizer is IAssignToMeshCustomizer_NativeArrays))
                    {
                        Debug.LogError("Assign To Mesh Customizer must implement IAssignToMeshCustomizer_NativeArrays");
                        return false;
                    }
                }
                else if (!(settings.assignToMeshCustomizer is IAssignToMeshCustomizer_SimpleAPI))
                {
                    Debug.LogError("Assign To Mesh Customizer must implemennt IAssignToMeshCustomizer_SimpleAPI");
                    return false;
                }
            }
            Dictionary<int, MB_Utility.MeshAnalysisResult[]> meshAnalysisResultsCache = null;
            OrderedDictionary sourceMats2submeshIdx_map = null;
            UVAdjuster_Atlas uVAdjuster = null;
            if (updateUV)
            {
                sourceMats2submeshIdx_map = BuildSourceMatsToSubmeshIdxMap(numResultMats);
                if (sourceMats2submeshIdx_map == null)
                {
                    return false;
                }
                uVAdjuster = new UVAdjuster_Atlas(textureBakeResults, LOG_LEVEL);
                meshAnalysisResultsCache = new Dictionary<int, MB_Utility.MeshAnalysisResult[]>();
            }
            if (_vertexAndTriProcessor != null && !_vertexAndTriProcessor.IsDisposed())
            {
                _vertexAndTriProcessor.Dispose();
            }
            _blendShapeProcessor = new MB_MeshCombinerSingle_BlendShapeProcessor(this);
            bool doNativeArrays = _UseNativeArrayAPIorNot();
            _meshChannelsCache = Create_MeshChannelsCache(doNativeArrays, LOG_LEVEL, settings.lightmapOption);
            _vertexAndTriProcessor = Create_VertexAndTriangleProcessor(doNativeArrays);
            _boneProcessor = Create_BoneProcessor(doNativeArrays);
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                Debug.Log(doNativeArrays ? "using NativeArray mesh API" : "using simple mesh API");
            }
            try
            {
                return __UpdateGameObjects(gos, recalcBounds, newChannels, updateVertices, updateNormals, updateTangents, updateUV, updateUV2, updateUV3, updateUV4, updateUV5, updateUV6, updateUV7, updateUV8, updateColors, updateSkinningInfo, meshAnalysisResultsCache, sourceMats2submeshIdx_map, uVAdjuster);
            }
            finally
            {
                _meshChannelsCache.Dispose();
                _boneProcessor.DisposeOfTemporarySMRData();
                for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
                {
                    MB_DynamicGameObject dgo = mbDynamicObjectsInCombinedMesh[i];
                    if (dgo._initialized)
                    {
                        dgo.UnInitialize();
                    }
                }
            }
        }

        // PORTED_RVA: 0x8cea4f0
        private bool __UpdateGameObjects(GameObject[] gos, bool recalcBounds, MB_MeshVertexChannelFlags newChannels, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateUV5, bool updateUV6, bool updateUV7, bool updateUV8, bool updateColors, bool updateSkinningInfo, Dictionary<int, MB_Utility.MeshAnalysisResult[]> meshAnalysisResultsCache, OrderedDictionary sourceMats2submeshIdx_map, UVAdjuster_Atlas uVAdjuster)
        {
            List<MB_DynamicGameObject> dgosToUpdate = new List<MB_DynamicGameObject>();
            for (int i = 0; i < gos.Length; i++)
            {
                MB_DynamicGameObject dgo = _instance2combined_map[gos[i]];
                if (!dgo.Initialize(false))
                {
                    Debug.LogError("Object " + dgo.name + " could not be initialized");
                    return false;
                }
                dgosToUpdate.Add(dgo);
                if (dgo._mesh == null || dgo._renderer == null)
                {
                    Debug.LogError("Object " + dgo.name + " had no renderer");
                    return false;
                }
                if (dgo.numVerts != dgo._mesh.vertexCount)
                {
                    Debug.LogError("Object " + dgo.gameObject.name + " source mesh has been modified since being added. To update it must have the same number of verts");
                    return false;
                }
            }
            for (int i = 0; i < mbDynamicObjectsInCombinedMesh.Count; i++)
            {
                if (!mbDynamicObjectsInCombinedMesh[i]._initialized)
                {
                    if (!mbDynamicObjectsInCombinedMesh[i].Initialize(false))
                    {
                        Debug.LogError("Object " + mbDynamicObjectsInCombinedMesh[i].gameObject.name + " does not have a Renderer");
                        return false;
                    }
                }
            }
            _meshChannelsCache.CollectChannelDataForAllMeshesInList(mbDynamicObjectsInCombinedMesh, dgosToUpdate, newChannels, settings.renderType, settings.doBlendShapes);
            for (int i = 0; i < gos.Length; i++)
            {
                MB_DynamicGameObject dgo = _instance2combined_map[gos[i]];
                if (settings.doUV && updateUV)
                {
                    Material[] sharedMaterials = dgo._renderer.sharedMaterials;
                    if (!uVAdjuster.MapSharedMaterialsToAtlasRects(sharedMaterials, true, dgo._mesh, _meshChannelsCache, meshAnalysisResultsCache, sourceMats2submeshIdx_map, dgo.gameObject, dgo))
                    {
                        return false;
                    }
                }
            }
            _boneProcessor.BuildBoneIdx2DGOMapIfNecessary(null);
            bool res = MB_MeshCombinerSingle_SubCombiner._UpdateGameObjects(this, dgosToUpdate, newChannels, updateVertices, updateNormals, updateTangents, updateUV, updateUV2, updateUV3, updateUV4, updateUV5, updateUV6, updateUV7, updateUV8, updateColors, updateSkinningInfo, uVAdjuster, LOG_LEVEL);
            if (res && recalcBounds)
            {
                _mesh.RecalculateBounds();
            }
            return res;
        }

        // PORTED_RVA: 0x8ceaca4
        public override bool AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs, bool disableRendererInSource = true)
        {
            db_addDeleteGameObjects.Start();
            int[] deleteGOinstanceIDs;
            if (deleteGOs != null)
            {
                deleteGOinstanceIDs = new int[deleteGOs.Length];
                for (int i = 0; i < deleteGOs.Length; i++)
                {
                    if (deleteGOs[i] == null)
                    {
                        Debug.LogError("The " + i + "th object on the list of objects to delete is 'Null'");
                    }
                    else
                    {
                        deleteGOinstanceIDs[i] = deleteGOs[i].GetInstanceID();
                    }
                }
            }
            else
            {
                deleteGOinstanceIDs = null;
            }
            bool res = AddDeleteGameObjectsByID(gos, deleteGOinstanceIDs, disableRendererInSource);
            db_addDeleteGameObjects.Stop();
            return res;
        }

        // PORTED_RVA: 0x8ceaebc
        public override bool AddDeleteGameObjectsByID(GameObject[] gos, int[] deleteGOinstanceIDs, bool disableRendererInSource)
        {
            db_addDeleteGameObjects.Start();
            if (validationLevel > MB2_ValidationLevel.none)
            {
                if (gos != null)
                {
                    for (int i = 0; i < gos.Length; i++)
                    {
                        if (gos[i] == null)
                        {
                            Debug.LogError("The " + i + "th object on the list of objects to combine is 'None'. Use Command-Delete on Mac OS X; Delete or Shift-Delete on Windows to remove this one element.");
                            return false;
                        }
                        if (validationLevel >= MB2_ValidationLevel.robust)
                        {
                            for (int j = i + 1; j < gos.Length; j++)
                            {
                                if (gos[i] == gos[j])
                                {
                                    Debug.LogError("GameObject " + gos[i] + " appears twice in list of game objects to add");
                                    return false;
                                }
                            }
                        }
                    }
                }
                if (deleteGOinstanceIDs != null && validationLevel >= MB2_ValidationLevel.robust)
                {
                    for (int i = 0; i < deleteGOinstanceIDs.Length; i++)
                    {
                        for (int j = i + 1; j < deleteGOinstanceIDs.Length; j++)
                        {
                            if (deleteGOinstanceIDs[i] == deleteGOinstanceIDs[j])
                            {
                                Debug.LogError("GameObject " + deleteGOinstanceIDs[i] + "appears twice in list of game objects to delete");
                                return false;
                            }
                        }
                    }
                }
            }
            if (_bakeStatus != MeshCombiningStatus.preAddDeleteOrUpdate)
            {
                Debug.LogError("Bake Status of combiner was not 'preAddDeleteOrUpdate'. This can happen if AddDeleteGameObjects or UpdateGameObjects is called twice without calling Apply. You can call 'ClearBuffers' to reset the combiner.");
                return false;
            }
            if (_usingTemporaryTextureBakeResult && gos != null && gos.Length > 0)
            {
                MB_Utility.Destroy(_textureBakeResults);
                _textureBakeResults = null;
                _usingTemporaryTextureBakeResult = false;
            }
            if (_textureBakeResults == null && gos != null && gos.Length > 0 && gos[0] != null)
            {
                if (!_CreateTemporaryTextrueBakeResult(gos, GetMaterialsOnTargetRenderer()))
                {
                    return false;
                }
            }
            BuildSceneMeshObject(gos);
            if (!_AddToCombined(gos, deleteGOinstanceIDs, disableRendererInSource))
            {
                Debug.LogError("Failed to add/delete objects to combined mesh");
                return false;
            }
            db_addDeleteGameObjects.Stop();
            return true;
        }

        // PORTED_RVA: 0x8ceb49c
        public override bool CombinedMeshContains(GameObject go)
        {
            return objectsInCombinedMesh.Contains(go);
        }

        // PORTED_RVA: 0x8ceb4f4
        public override void ClearBuffers()
        {
            bones = new Transform[0];
            bindPoses = new Matrix4x4[0];
            blendShapes = new MBBlendShape[0];
            mbDynamicObjectsInCombinedMesh.Clear();
            objectsInCombinedMesh.Clear();
            if (_vertexAndTriProcessor != null && !_vertexAndTriProcessor.IsDisposed())
            {
                _vertexAndTriProcessor.Dispose();
            }
            _vertexAndTriProcessor = Create_VertexAndTriangleProcessor(_UseNativeArrayAPIorNot());
            verts = new Vector3[0];
            normals = new Vector3[0];
            tangents = new Vector4[0];
            uvs = new Vector2[0];
            uvsSliceIdx = new float[0];
            uv2s = new Vector2[0];
            uv3s = new Vector2[0];
            uv4s = new Vector2[0];
            uv5s = new Vector2[0];
            uv6s = new Vector2[0];
            uv7s = new Vector2[0];
            uv8s = new Vector2[0];
            colors = new Color[0];
            submeshTris = new SerializableIntArray[0];
            if (submeshTris != null)
            {
                for (int i = 0; i < submeshTris.Length; i++)
                {
                    if (submeshTris[i].data == null || submeshTris[i].data.Length != 0)
                    {
                        submeshTris[i].data = new int[0];
                    }
                }
                submeshTris = null;
            }
            instance2Combined_MapClear();
            if (_usingTemporaryTextureBakeResult)
            {
                MB_Utility.Destroy(_textureBakeResults);
                _textureBakeResults = null;
                _usingTemporaryTextureBakeResult = false;
            }
            _bakeStatus = MeshCombiningStatus.preAddDeleteOrUpdate;
            if (LOG_LEVEL >= MB2_LogLevel.trace)
            {
                MB2_Log.LogDebug("ClearBuffers called");
            }
        }

        // PORTED_RVA: 0x8ce4eb4
        private Mesh _NewMesh()
        {
            if (Application.isPlaying)
            {
                _meshBirth = MeshCreationConditions.CreatedAtRuntime;
            }
            else
            {
                _meshBirth = MeshCreationConditions.CreatedInEditor;
            }
            return new Mesh();
        }

        // PORTED_RVA: 0x8cebab8
        public override void ClearMesh()
        {
            if (_mesh != null)
            {
                MBVersion.MeshClear(_mesh, false);
            }
            else
            {
                _mesh = _NewMesh();
            }
            ClearBuffers();
        }

        // PORTED_RVA: 0x8cebb58
        public override void ClearMesh(MB2_EditorMethodsInterface editorMethods)
        {
            ClearMesh();
        }

        // PORTED_RVA: 0x8cebb68
        internal override void _DisposeRuntimeCreated()
        {
            if (!Application.isPlaying)
            {
                return;
            }
            if (_meshBirth == MeshCreationConditions.AssignedByUser)
            {
                _mesh = null;
            }
            else if (_meshBirth == MeshCreationConditions.CreatedAtRuntime && !MBVersion.IsAssetInProject(_mesh))
            {
                UnityEngine.Object.Destroy(_mesh);
            }
            ClearBuffers();
        }

        // PORTED_RVA: 0x8cebc48
        public override void DestroyMesh()
        {
            if (_mesh != null)
            {
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    MB2_Log.LogDebug("Destroying Mesh");
                }
                MB_Utility.Destroy(_mesh);
                _meshBirth = MeshCreationConditions.NoMesh;
            }
            ClearBuffers();
        }

        // PORTED_RVA: 0x8cebd74
        public override void DestroyMeshEditor(MB2_EditorMethodsInterface editorMethods)
        {
            if (_mesh != null && editorMethods != null && !Application.isPlaying)
            {
                if (LOG_LEVEL >= MB2_LogLevel.debug)
                {
                    MB2_Log.LogDebug("Destroying Mesh");
                }
                editorMethods.Destroy(_mesh);
            }
            ClearBuffers();
        }

        // PORTED_RVA: 0x8ce6fd0
        public bool ValidateTargRendererAndMeshAndResultSceneObj()
        {
            if (_resultSceneObject == null)
            {
                if (_LOG_LEVEL >= MB2_LogLevel.error)
                {
                    Debug.LogError("Result Scene Object was not set.");
                }
                return false;
            }
            if (_targetRenderer == null)
            {
                if (_LOG_LEVEL >= MB2_LogLevel.error)
                {
                    Debug.LogError("Target Renderer was not set.");
                }
                return false;
            }
            if (_resultSceneObject != null && _targetRenderer.transform.parent != _resultSceneObject.transform)
            {
                if (_LOG_LEVEL >= MB2_LogLevel.error)
                {
                    Debug.LogError("Target Renderer game object is not a child of Result Scene Object.");
                }
                return false;
            }
            if (settings.renderType == MB_RenderType.skinnedMeshRenderer && !(_targetRenderer is SkinnedMeshRenderer))
            {
                if (_LOG_LEVEL >= MB2_LogLevel.error)
                {
                    Debug.LogError("Render Type is skinned mesh renderer but Target Renderer is not.");
                }
                return false;
            }
            if (settings.renderType == MB_RenderType.meshRenderer)
            {
                if (!(_targetRenderer is MeshRenderer))
                {
                    if (_LOG_LEVEL >= MB2_LogLevel.error)
                    {
                        Debug.LogError("Render Type is mesh renderer but Target Renderer is not.");
                    }
                    return false;
                }
                MeshFilter mf = _targetRenderer.GetComponent<MeshFilter>();
                if (_mesh != mf.sharedMesh)
                {
                    if (_LOG_LEVEL >= MB2_LogLevel.error)
                    {
                        Debug.LogError("Target renderer mesh is not equal to mesh.");
                    }
                    return false;
                }
            }
            return true;
        }

        // PORTED_RVA: 0x8ce7448
        private OrderedDictionary BuildSourceMatsToSubmeshIdxMap(int numResultMats)
        {
            OrderedDictionary map = new OrderedDictionary();
            for (int i = 0; i < numResultMats; i++)
            {
                List<Material> srcMats = _textureBakeResults.GetSourceMaterialsUsedByResultMaterial(i);
                for (int j = 0; j < srcMats.Count; j++)
                {
                    if (srcMats[j] == null)
                    {
                        Debug.LogError("Found null material in source materials for combined mesh materials " + i);
                        return null;
                    }
                    if (!map.Contains(srcMats[j]))
                    {
                        map.Add(srcMats[j], i);
                    }
                }
            }
            return map;
        }

        // PORTED_RVA: 0x8cebf48
        internal Renderer BuildSceneHierarchPreBake(MB3_MeshCombinerSingle mom, GameObject root, Mesh m, bool createNewChild = false, GameObject[] objsToBeAdded = null)
        {
            if (mom._LOG_LEVEL >= MB2_LogLevel.trace)
            {
                Debug.Log("Building Scene Hierarchy createNewChild=" + createNewChild);
            }
            if (root == null)
            {
                Debug.LogError("root was null.");
                return null;
            }
            if (mom.textureBakeResults == null)
            {
                Debug.LogError("textureBakeResults must be set.");
                return null;
            }
            if (root.GetComponent<Renderer>() != null)
            {
                Debug.LogError("root game object cannot have a renderer component");
                return null;
            }
            Transform child = null;
            if (!createNewChild)
            {
                if (mom.targetRenderer != null && mom.targetRenderer.transform.parent == root.transform)
                {
                    child = mom.targetRenderer.transform;
                }
                else
                {
                    Renderer[] children = root.GetComponentsInChildren<Renderer>(true);
                    if (children.Length == 1)
                    {
                        if (children[0].transform.parent != root.transform)
                        {
                            Debug.LogError("Target Renderer is not an immediate child of Result Scene Object. Try using a game object with no children as the Result Scene Object..");
                        }
                        child = children[0].transform;
                    }
                }
            }
            if (child != null && child.parent != root.transform)
            {
                child = null;
            }
            if (child == null)
            {
                GameObject meshGo = new GameObject(mom.name + "-mesh");
                meshGo.transform.parent = root.transform;
                child = meshGo.transform;
            }
            child.parent = root.transform;
            GameObject childGo = child.gameObject;
            MeshFilter mf = null;
            MeshRenderer mr = null;
            SkinnedMeshRenderer smr = null;
            if (settings.renderType == MB_RenderType.skinnedMeshRenderer)
            {
                MeshRenderer oldMr = childGo.GetComponent<MeshRenderer>();
                if (oldMr != null)
                {
                    MB_Utility.Destroy(oldMr);
                }
                MeshFilter oldMf = childGo.GetComponent<MeshFilter>();
                if (oldMf != null)
                {
                    MB_Utility.Destroy(oldMf);
                }
                smr = childGo.GetComponent<SkinnedMeshRenderer>();
                if (smr == null)
                {
                    smr = childGo.AddComponent<SkinnedMeshRenderer>();
                }
            }
            else
            {
                SkinnedMeshRenderer oldSmr = childGo.GetComponent<SkinnedMeshRenderer>();
                if (oldSmr != null)
                {
                    MB_Utility.Destroy(oldSmr);
                }
                mf = childGo.GetComponent<MeshFilter>();
                if (mf == null)
                {
                    mf = childGo.AddComponent<MeshFilter>();
                }
                mr = childGo.GetComponent<MeshRenderer>();
                if (mr == null)
                {
                    mr = childGo.AddComponent<MeshRenderer>();
                }
            }
            if (settings.renderType == MB_RenderType.skinnedMeshRenderer)
            {
                smr.bones = mom.GetBones();
                bool uwo = smr.updateWhenOffscreen;
                smr.updateWhenOffscreen = true;
                smr.updateWhenOffscreen = uwo;
            }
            _ConfigureSceneHierarch(mom, root, mr, mf, smr, m, objsToBeAdded);
            if (settings.renderType == MB_RenderType.skinnedMeshRenderer)
            {
                return smr;
            }
            return mr;
        }

        // PORTED_RVA: 0x8cec8f8
        private static void _ConfigureSceneHierarch(MB3_MeshCombinerSingle mom, GameObject root, MeshRenderer mr, MeshFilter mf, SkinnedMeshRenderer smr, Mesh m, GameObject[] objsToBeAdded = null)
        {
            GameObject meshGo;
            if (mom.settings.renderType == MB_RenderType.skinnedMeshRenderer)
            {
                meshGo = smr.gameObject;
                smr.lightmapIndex = mom.GetLightmapIndex();
            }
            else
            {
                meshGo = mr.gameObject;
                mf.sharedMesh = m;
                mom._SetLightmapIndexIfPreserveLightmapping(mr);
            }
            if (mom.settings.lightmapOption == MB2_LightmapOptions.preserve_current_lightmapping || mom.settings.lightmapOption == MB2_LightmapOptions.generate_new_UV2_layout)
            {
                meshGo.isStatic = true;
            }
            if (objsToBeAdded != null && objsToBeAdded.Length > 0 && objsToBeAdded[0] != null)
            {
                bool sameTag = true;
                bool sameLayer = true;
                string tag = objsToBeAdded[0].tag;
                int layer = objsToBeAdded[0].layer;
                for (int i = 0; i < objsToBeAdded.Length; i++)
                {
                    if (objsToBeAdded[i] != null)
                    {
                        if (!objsToBeAdded[i].tag.Equals(tag))
                        {
                            sameTag = false;
                        }
                        if (objsToBeAdded[i].layer != layer)
                        {
                            sameLayer = false;
                        }
                    }
                }
                if (sameTag)
                {
                    root.tag = tag;
                    meshGo.tag = tag;
                }
                if (sameLayer)
                {
                    root.layer = layer;
                    meshGo.layer = layer;
                }
            }
        }

        // PORTED_RVA: 0x8cecd24
        private void _SetLightmapIndexIfPreserveLightmapping(Renderer tr)
        {
            tr.lightmapIndex = GetLightmapIndex();
            tr.lightmapScaleOffset = new Vector4(1f, 1f, 0f, 0f);
            if (settings.lightmapOption == MB2_LightmapOptions.preserve_current_lightmapping)
            {
                MB_PreserveLightmapData pld = tr.gameObject.GetComponent<MB_PreserveLightmapData>();
                if (pld == null)
                {
                    pld = tr.gameObject.AddComponent<MB_PreserveLightmapData>();
                }
                pld.lightmapIndex = GetLightmapIndex();
                pld.lightmapScaleOffset = new Vector4(1f, 1f, 0f, 0f);
            }
        }

        // PORTED_RVA: 0x8ceb37c
        public void BuildSceneMeshObject(GameObject[] gos = null, bool createNewChild = false)
        {
            if (_resultSceneObject == null)
            {
                _resultSceneObject = new GameObject("CombinedMesh-" + name);
            }
            _targetRenderer = BuildSceneHierarchPreBake(this, _resultSceneObject, GetMesh(), createNewChild, gos);
        }

        // PORTED_RVA: 0x8ce93b4
        private bool IsMirrored(Matrix4x4 tm)
        {
            Vector3 xAxis = tm.GetRow(0);
            Vector3 yAxis = tm.GetRow(1);
            Vector3 zAxis = tm.GetRow(2);
            xAxis.Normalize();
            yAxis.Normalize();
            zAxis.Normalize();
            float dot = Vector3.Dot(Vector3.Cross(xAxis, yAxis), zAxis);
            return dot < 0f;
        }

        // PORTED_RVA: 0x8cecee4
        public override void CheckIntegrity()
        {
            if (MB_Utility.DO_INTEGRITY_CHECKS)
            {
                if (_boneProcessor != null)
                {
                    _boneProcessor.DB_CheckIntegrity();
                }
                if (settings.doBlendShapes && settings.renderType != MB_RenderType.skinnedMeshRenderer)
                {
                    Debug.LogError("Blend shapes can only be used with skinned meshes.");
                }
            }
        }

        // PORTED_RVA: 0x8ced0f0
        public override List<Material> GetMaterialsOnTargetRenderer()
        {
            List<Material> list = new List<Material>();
            if (_targetRenderer != null)
            {
                list.AddRange(_targetRenderer.sharedMaterials);
            }
            return list;
        }

        // PORTED_RVA: 0x8ce767c
        private bool _UseNativeArrayAPIorNot()
        {
            return settings.meshAPI == MB_MeshCombineAPIType.betaNativeArrayAPI;
        }

        // PORTED_RVA: 0x8ce78a4
        public MB_IMeshCombinerSingle_BoneProcessor Create_BoneProcessor(bool doNativeArrays)
        {
            if (doNativeArrays)
            {
                return new MB_MeshCombinerSingle_BoneProcessorNewAPI(this);
            }
            return new MB_MeshCombinerSingle_BoneProcessor(this);
        }

        // PORTED_RVA: 0x8ce77dc
        public static IVertexAndTriangleProcessor Create_VertexAndTriangleProcessor(bool doNativeArrays)
        {
            if (doNativeArrays)
            {
                return default(VertexAndTriangleProcessorNativeArray);
            }
            return default(VertexAndTriangleProcessor);
        }

        // PORTED_RVA: 0x8ce7734
        public static IMeshChannelsCacheTaggingInterface Create_MeshChannelsCache(bool doNativeArrays, MB2_LogLevel LOG_LEVEL, MB2_LightmapOptions lightmapOption)
        {
            if (doNativeArrays)
            {
                return new MeshChannelsCache_NativeArray(LOG_LEVEL, lightmapOption);
            }
            return new MeshChannelsCache(LOG_LEVEL, lightmapOption);
        }

        // PORTED_RVA: 0x8ced500
        public override void UpdateSkinnedMeshApproximateBounds()
        {
            UpdateSkinnedMeshApproximateBoundsFromBounds();
        }

        // PORTED_RVA: 0x8ced510
        public override void UpdateSkinnedMeshApproximateBoundsFromBones()
        {
            if (outputOption == MB2_OutputOptions.bakeMeshAssetsInPlace)
            {
                if (LOG_LEVEL >= MB2_LogLevel.warn)
                {
                    Debug.LogWarning("Can't UpdateSkinnedMeshApproximateBounds when output type is bakeMeshAssetsInPlace");
                }
                return;
            }
            if (bones.Length == 0)
            {
                if (verts.Length > 0 && LOG_LEVEL >= MB2_LogLevel.warn)
                {
                    Debug.LogWarning("No bones in SkinnedMeshRenderer. Could not UpdateSkinnedMeshApproximateBounds.");
                }
                return;
            }
            if (_targetRenderer == null)
            {
                if (LOG_LEVEL >= MB2_LogLevel.warn)
                {
                    Debug.LogWarning("Target Renderer is not set. No point in calling UpdateSkinnedMeshApproximateBounds.");
                }
                return;
            }
            if (!_targetRenderer.GetType().Equals(typeof(SkinnedMeshRenderer)))
            {
                if (LOG_LEVEL >= MB2_LogLevel.warn)
                {
                    Debug.LogWarning("Target Renderer is not a SkinnedMeshRenderer. No point in calling UpdateSkinnedMeshApproximateBounds.");
                }
                return;
            }
            UpdateSkinnedMeshApproximateBoundsFromBonesStatic(bones, (SkinnedMeshRenderer)targetRenderer);
        }

        // PORTED_RVA: 0x8ced7f8
        public override void UpdateSkinnedMeshApproximateBoundsFromBounds()
        {
            if (outputOption == MB2_OutputOptions.bakeMeshAssetsInPlace)
            {
                if (LOG_LEVEL >= MB2_LogLevel.warn)
                {
                    Debug.LogWarning("Can't UpdateSkinnedMeshApproximateBoundsFromBounds when output type is bakeMeshAssetsInPlace");
                }
                return;
            }
            if (verts.Length == 0)
            {
                return;
            }
            if (mbDynamicObjectsInCombinedMesh.Count == 0)
            {
                if (verts.Length > 0 && LOG_LEVEL >= MB2_LogLevel.warn)
                {
                    Debug.LogWarning("Nothing in SkinnedMeshRenderer. CoulddoBlendShapes not UpdateSkinnedMeshApproximateBoundsFromBounds.");
                }
                return;
            }
            if (_targetRenderer == null)
            {
                if (LOG_LEVEL >= MB2_LogLevel.warn)
                {
                    Debug.LogWarning("Target Renderer is not set. No point in calling UpdateSkinnedMeshApproximateBoundsFromBounds.");
                }
                return;
            }
            if (!_targetRenderer.GetType().Equals(typeof(SkinnedMeshRenderer)))
            {
                if (LOG_LEVEL >= MB2_LogLevel.warn)
                {
                    Debug.LogWarning("Target Renderer is not a SkinnedMeshRenderer. No point in calling UpdateSkinnedMeshApproximateBoundsFromBounds.");
                }
                return;
            }
            UpdateSkinnedMeshApproximateBoundsFromBoundsStatic(objectsInCombinedMesh, (SkinnedMeshRenderer)targetRenderer);
        }

        // PORTED_RVA: 0x8cedaf0
        private static void _UpdateMaterialsOnTargetRenderer(MB2_TextureBakeResults textureBakeResults, Renderer targetRenderer, SerializableIntArray[] subTris, int numNonZeroLengthSubmeshTris)
        {
            if (subTris.Length != textureBakeResults.NumResultMaterials())
            {
                Debug.LogError("Mismatch between number of submeshes and number of result materials " + subTris.Length + " " + textureBakeResults.NumResultMaterials());
            }
            Material[] mats = new Material[numNonZeroLengthSubmeshTris];
            int idx = 0;
            for (int i = 0; i < subTris.Length; i++)
            {
                if (subTris[i].data.Length > 0)
                {
                    mats[idx] = textureBakeResults.GetCombinedMaterialForSubmesh(i);
                    idx++;
                }
            }
            targetRenderer.materials = mats;
        }

        // PORTED_RVA: 0x8cedd04
        public MB3_MeshCombinerSingle()
        {
        }
    }
}
