#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    [Serializable]
    public class MB3_MultiMeshCombiner : MB3_MeshCombiner
    {
        [Serializable]
        public class CombinedMesh
        {
            public MB3_MeshCombinerSingle combinedMesh;
            public int extraSpace = -1;
            public int numVertsInListToDelete;
            public int numVertsInListToAdd;
            public List<GameObject> gosToAdd;
            public List<int> gosToDelete;
            public List<GameObject> gosToUpdate;
            public bool isDirty;

            // PORTED_RVA: 0x8d17a40
            public CombinedMesh(int maxNumVertsInMesh, GameObject resultSceneObject, MB2_LogLevel ll)
            {
                combinedMesh = new MB3_MeshCombinerSingle();
                combinedMesh.resultSceneObject = resultSceneObject;
                combinedMesh.LOG_LEVEL = ll;
                extraSpace = maxNumVertsInMesh;
                numVertsInListToDelete = 0;
                numVertsInListToAdd = 0;
                gosToAdd = new List<GameObject>();
                gosToDelete = new List<int>();
                gosToUpdate = new List<GameObject>();
            }
        }

        // PORTED_RVA: 0x8d1874c
        private static GameObject[] empty = new GameObject[0];
        private static int[] emptyIDs = new int[0];

        public Dictionary<int, CombinedMesh> obj2MeshCombinerMap = new Dictionary<int, CombinedMesh>();
        [SerializeField]
        public List<CombinedMesh> meshCombiners = new List<CombinedMesh>();
        [SerializeField]
        private int _maxVertsInMesh = 65535;

        // PORTED_RVA: 0x8d18668
        public MB3_MultiMeshCombiner()
        {
        }

        // PORTED_RVA: 0x8d14148, 0x8d14150
        public override MB2_LogLevel LOG_LEVEL
        {
            get { return _LOG_LEVEL; }
            set
            {
                _LOG_LEVEL = value;
                for (int idx = 0; idx < meshCombiners.Count; idx++)
                {
                    meshCombiners[idx].combinedMesh.LOG_LEVEL = value;
                }
            }
        }

        // PORTED_RVA: 0x8d142a8, 0x8d14200
        public override MB2_ValidationLevel validationLevel
        {
            get { return _validationLevel; }
            set
            {
                _validationLevel = value;
                for (int idx = 0; idx < meshCombiners.Count; idx++)
                {
                    meshCombiners[idx].combinedMesh.validationLevel = _validationLevel;
                }
            }
        }

        // PORTED_RVA: 0x8d142b0, 0x8d142b8
        public int maxVertsInMesh
        {
            get { return _maxVertsInMesh; }
            set
            {
                if (obj2MeshCombinerMap.Count > 0)
                {
                    return;
                }
                if (value < 3)
                {
                    Debug.LogError("Max verts in mesh must be greater than three.");
                }
                else if (value > MBVersion.MaxMeshVertexCount())
                {
                    Debug.LogError("MultiMeshCombiner error in maxVertsInMesh. Meshes in unity cannot have more than " + MBVersion.MaxMeshVertexCount() + " vertices. " + value);
                }
                else
                {
                    _maxVertsInMesh = value;
                }
            }
        }

        // PORTED_RVA: 0x8d14434
        public override int GetNumObjectsInCombined()
        {
            return obj2MeshCombinerMap.Count;
        }

        // PORTED_RVA: 0x8d14484
        public override int GetNumVerticesFor(GameObject go)
        {
            CombinedMesh entry;
            if (obj2MeshCombinerMap.TryGetValue(go.GetInstanceID(), out entry))
            {
                return entry.combinedMesh.GetNumVerticesFor(go);
            }
            return -1;
        }

        // PORTED_RVA: 0x8d14534
        public override int GetNumVerticesFor(int gameObjectID)
        {
            CombinedMesh entry;
            if (obj2MeshCombinerMap.TryGetValue(gameObjectID, out entry))
            {
                return entry.combinedMesh.GetNumVerticesFor(gameObjectID);
            }
            return -1;
        }

        // PORTED_RVA: 0x8d145d0
        public override List<GameObject> GetObjectsInCombined()
        {
            List<GameObject> result = new List<GameObject>();
            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                result.AddRange(meshCombiners[idx].combinedMesh.GetObjectsInCombined());
            }
            return result;
        }

        // PORTED_RVA: 0x8d146dc
        public override int GetLightmapIndex()
        {
            if (meshCombiners.Count > 0)
            {
                return meshCombiners[0].combinedMesh.GetLightmapIndex();
            }
            return -1;
        }

        // PORTED_RVA: 0x8d14774
        public override bool CombinedMeshContains(GameObject go)
        {
            return obj2MeshCombinerMap.ContainsKey(go.GetInstanceID());
        }

        // PORTED_RVA: 0x8d147e0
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

        // PORTED_RVA: 0x8d14908
        public override bool Apply(GenerateUV2Delegate uv2GenerationMethod)
        {
            if (_bakeStatus != MeshCombiningStatus.readyForApply)
            {
                Debug.LogError("Apply was called when combiner was not in 'readyForApply' state. Did you call AddDelete(), Update() or ShowHide()");
                return false;
            }
            bool allOk = true;
            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                if (meshCombiners[idx].isDirty)
                {
                    allOk = allOk & meshCombiners[idx].combinedMesh.Apply(uv2GenerationMethod);
                    meshCombiners[idx].isDirty = false;
                }
            }
            if (settings.clearBuffersAfterBake)
            {
                obj2MeshCombinerMap.Clear();
            }
            _bakeStatus = MeshCombiningStatus.preAddDeleteOrUpdate;
            return allOk;
        }

        // PORTED_RVA: 0x8d14b14
        public override bool Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool uv2, bool uv3, bool uv4, bool colors, bool bones = false, bool blendShapeFlag = false, GenerateUV2Delegate uv2GenerationMethod = null)
        {
            return Apply(triangles, vertices, normals, tangents, uvs, uv2, uv3, uv4, false, false, false, false, colors, bones, blendShapeFlag, uv2GenerationMethod);
        }

        // PORTED_RVA: 0x8d14b74
        public override bool Apply(bool triangles, bool vertices, bool normals, bool tangents, bool uvs, bool uv2, bool uv3, bool uv4, bool uv5, bool uv6, bool uv7, bool uv8, bool colors, bool bones = false, bool blendShapesFlag = false, GenerateUV2Delegate uv2GenerationMethod = null)
        {
            if (_bakeStatus != MeshCombiningStatus.readyForApply)
            {
                Debug.LogError("Apply was called when combiner was not in 'readyForApply' state. Did you call AddDelete(), Update() or ShowHide()");
                return false;
            }
            bool allOk = true;
            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                if (meshCombiners[idx].isDirty)
                {
                    allOk = allOk & meshCombiners[idx].combinedMesh.Apply(triangles, vertices, normals, tangents, uvs, uv2, uv3, uv4, colors, bones, blendShapesFlag, uv2GenerationMethod);
                    meshCombiners[idx].isDirty = false;
                }
            }
            if (settings.clearBuffersAfterBake)
            {
                obj2MeshCombinerMap.Clear();
            }
            _bakeStatus = MeshCombiningStatus.preAddDeleteOrUpdate;
            return allOk;
        }

        // PORTED_RVA: 0x8d14e00
        public override void UpdateSkinnedMeshApproximateBounds()
        {
            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                meshCombiners[idx].combinedMesh.UpdateSkinnedMeshApproximateBounds();
            }
        }

        // PORTED_RVA: 0x8d14e9c
        public override void UpdateSkinnedMeshApproximateBoundsFromBones()
        {
            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                meshCombiners[idx].combinedMesh.UpdateSkinnedMeshApproximateBoundsFromBones();
            }
        }

        // PORTED_RVA: 0x8d14f38
        public override void UpdateSkinnedMeshApproximateBoundsFromBounds()
        {
            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                meshCombiners[idx].combinedMesh.UpdateSkinnedMeshApproximateBoundsFromBounds();
            }
        }

        // PORTED_RVA: 0x8d14fd4
        public override bool UpdateGameObjects(GameObject[] gos, bool recalcBounds, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateColors, bool updateSkinningInfo)
        {
            return UpdateGameObjects(gos, recalcBounds, updateVertices, updateNormals, updateTangents, updateUV, updateUV2, updateUV3, updateUV4, false, false, false, false, updateColors, updateSkinningInfo);
        }

        // PORTED_RVA: 0x8d15030
        public override bool UpdateGameObjects(GameObject[] gos, bool recalcBounds, bool updateVertices, bool updateNormals, bool updateTangents, bool updateUV, bool updateUV2, bool updateUV3, bool updateUV4, bool updateUV5, bool updateUV6, bool updateUV7, bool updateUV8, bool updateColors, bool updateSkinningInfo)
        {
            if (gos == null)
            {
                Debug.LogError("list of game objects cannot be null");
                return false;
            }
            if (_bakeStatus != MeshCombiningStatus.preAddDeleteOrUpdate)
            {
                Debug.LogError("Bake Status of combiner was not 'preAddDeleteOrUpdate'. This can happen if AddDeleteGameObjects or UpdateGameObjects is called twice without calling Apply. You can call 'ClearBuffers' to reset the combiner.");
                return false;
            }

            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                meshCombiners[idx].gosToUpdate.Clear();
            }

            for (int idx = 0; idx < gos.Length; idx++)
            {
                CombinedMesh entry = null;
                obj2MeshCombinerMap.TryGetValue(gos[idx].GetInstanceID(), out entry);
                if (entry != null)
                {
                    entry.gosToUpdate.Add(gos[idx]);
                }
                else
                {
                    Debug.LogWarning("Object " + gos[idx] + " is not in the combined mesh.");
                }
            }

            bool allOk = true;
            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                if (meshCombiners[idx].gosToUpdate.Count > 0)
                {
                    meshCombiners[idx].isDirty = true;
                    GameObject[] batch = meshCombiners[idx].gosToUpdate.ToArray();
                    allOk = allOk && meshCombiners[idx].combinedMesh.UpdateGameObjects(batch, recalcBounds, updateVertices, updateNormals, updateTangents, updateUV, updateUV2, updateUV3, updateUV4, updateUV5, updateUV6, updateUV7, updateUV8, updateColors, updateSkinningInfo);
                }
            }

            _bakeStatus = MeshCombiningStatus.readyForApply;
            return allOk;
        }

        // PORTED_RVA: 0x8d154fc
        public override bool AddDeleteGameObjects(GameObject[] gos, GameObject[] deleteGOs, bool disableRendererInSource = true)
        {
            int[] delIds = null;
            if (deleteGOs != null)
            {
                delIds = new int[deleteGOs.Length];
                for (int idx = 0; idx < deleteGOs.Length; idx++)
                {
                    if (deleteGOs[idx] == null)
                    {
                        Debug.LogError("The " + idx + "th object on the list of objects to delete is 'Null'");
                    }
                    else
                    {
                        delIds[idx] = deleteGOs[idx].GetInstanceID();
                    }
                }
            }
            return AddDeleteGameObjectsByID(gos, delIds, disableRendererInSource);
        }

        // PORTED_RVA: 0x8d156ec
        public override bool AddDeleteGameObjectsByID(GameObject[] gos, int[] deleteGOinstanceIDs, bool disableRendererInSource = true)
        {
            if (_bakeStatus != MeshCombiningStatus.preAddDeleteOrUpdate)
            {
                Debug.LogError("Bake Status of combiner was not 'preAddDeleteOrUpdate'. This can happen if AddDeleteGameObjects or UpdateGameObjects is called twice without calling Apply. You can call 'ClearBuffers' to reset the combiner.");
                return false;
            }
            if (deleteGOinstanceIDs == null)
            {
                deleteGOinstanceIDs = emptyIDs;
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
            if (!_validate(gos, deleteGOinstanceIDs))
            {
                return false;
            }
            _distributeAmongBakers(gos, deleteGOinstanceIDs);
            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                MB2_Log.LogDebug("MB2_MultiMeshCombiner.AddDeleteGameObjects numCombinedMeshes: " + meshCombiners.Count + " added:" + (gos != null ? gos.Length : 0) + " deleted:" + (deleteGOinstanceIDs != null ? deleteGOinstanceIDs.Length : 0) + " disableRendererInSource:" + disableRendererInSource + " maxVertsPerCombined:" + _maxVertsInMesh);
            }
            bool ok = _bakeStep1(gos, deleteGOinstanceIDs, disableRendererInSource);
            _bakeStatus = MeshCombiningStatus.readyForApply;
            return ok;
        }

        // PORTED_RVA: 0x8d15c94
        private bool _validate(GameObject[] gos, int[] deleteGOinstanceIDs)
        {
            if (_validationLevel == MB2_ValidationLevel.none)
            {
                return true;
            }
            if (_maxVertsInMesh < 3)
            {
                Debug.LogError("Invalid value for maxVertsInMesh=" + _maxVertsInMesh);
            }
            _validateTextureBakeResults();

            if (gos != null)
            {
                for (int idx = 0; idx < gos.Length; idx++)
                {
                    if (gos[idx] == null)
                    {
                        Debug.LogError("The " + idx + "th object on the list of objects to combine is 'None'. Use Command-Delete on Mac OS X; Delete or Shift-Delete on Windows to remove this one element.");
                        return false;
                    }
                    if (_validationLevel >= MB2_ValidationLevel.robust)
                    {
                        for (int other = idx + 1; other < gos.Length; other++)
                        {
                            if (gos[idx] == gos[other])
                            {
                                Debug.LogError("GameObject " + gos[idx] + "appears twice in list of game objects to add");
                                return false;
                            }
                        }
                        if (obj2MeshCombinerMap.ContainsKey(gos[idx].GetInstanceID()))
                        {
                            bool inDeleteList = false;
                            if (deleteGOinstanceIDs != null)
                            {
                                for (int k = 0; k < deleteGOinstanceIDs.Length; k++)
                                {
                                    if (deleteGOinstanceIDs[k] == gos[idx].GetInstanceID())
                                    {
                                        inDeleteList = true;
                                    }
                                }
                            }
                            if (!inDeleteList)
                            {
                                Debug.LogError("GameObject " + gos[idx] + " is already in the combined mesh " + gos[idx].GetInstanceID());
                                return false;
                            }
                        }
                    }
                }
            }

            if (deleteGOinstanceIDs != null && _validationLevel >= MB2_ValidationLevel.robust)
            {
                for (int idx = 0; idx < deleteGOinstanceIDs.Length; idx++)
                {
                    for (int other = idx + 1; other < deleteGOinstanceIDs.Length; other++)
                    {
                        if (deleteGOinstanceIDs[idx] == deleteGOinstanceIDs[other])
                        {
                            Debug.LogError("GameObject " + deleteGOinstanceIDs[idx] + "appears twice in list of game objects to delete");
                            return false;
                        }
                    }
                    if (!obj2MeshCombinerMap.ContainsKey(deleteGOinstanceIDs[idx]))
                    {
                        Debug.LogWarning("GameObject with instance ID " + deleteGOinstanceIDs[idx] + " on the list of objects to delete is not in the combined mesh.");
                    }
                }
            }

            return true;
        }

        // PORTED_RVA: 0x8d16220
        private void _distributeAmongBakers(GameObject[] gos, int[] deleteGOinstanceIDs)
        {
            if (gos == null)
            {
                gos = empty;
            }
            if (deleteGOinstanceIDs == null)
            {
                deleteGOinstanceIDs = emptyIDs;
            }
            if (resultSceneObject == null)
            {
                resultSceneObject = new GameObject("CombinedMesh-" + name);
            }

            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                meshCombiners[idx].extraSpace = _maxVertsInMesh - meshCombiners[idx].combinedMesh.GetMesh().vertexCount;
            }

            for (int idx = 0; idx < deleteGOinstanceIDs.Length; idx++)
            {
                CombinedMesh entry = null;
                if (obj2MeshCombinerMap.TryGetValue(deleteGOinstanceIDs[idx], out entry))
                {
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        MB2_Log.LogDebug("MB2_MultiMeshCombiner.Removing " + deleteGOinstanceIDs[idx] + " from meshCombiner " + meshCombiners.IndexOf(entry));
                    }
                    entry.numVertsInListToDelete += entry.combinedMesh.GetNumVerticesFor(deleteGOinstanceIDs[idx]);
                    entry.gosToDelete.Add(deleteGOinstanceIDs[idx]);
                }
                else
                {
                    Debug.LogWarning("Object " + deleteGOinstanceIDs[idx] + " in the list of objects to delete is not in the combined mesh.");
                }
            }

            for (int idx = 0; idx < gos.Length; idx++)
            {
                GameObject currentGo = gos[idx];
                int vertCount = MB_Utility.GetMesh(currentGo).vertexCount;
                CombinedMesh chosen = null;
                for (int c = 0; c < meshCombiners.Count; c++)
                {
                    if (meshCombiners[c].extraSpace + meshCombiners[c].numVertsInListToDelete - meshCombiners[c].numVertsInListToAdd > vertCount)
                    {
                        chosen = meshCombiners[c];
                        if (LOG_LEVEL >= MB2_LogLevel.debug)
                        {
                            MB2_Log.LogDebug("MB2_MultiMeshCombiner.Added " + gos[idx] + " to combinedMesh " + c, LOG_LEVEL);
                        }
                        break;
                    }
                }
                if (chosen == null)
                {
                    chosen = new CombinedMesh(maxVertsInMesh, _resultSceneObject, _LOG_LEVEL);
                    _setMBValues(chosen.combinedMesh);
                    meshCombiners.Add(chosen);
                    if (LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        MB2_Log.LogDebug("MB2_MultiMeshCombiner.Created new combinedMesh");
                    }
                }
                chosen.gosToAdd.Add(currentGo);
                chosen.numVertsInListToAdd += vertCount;
            }
        }

        // PORTED_RVA: 0x8d16b70
        private bool _bakeStep1(GameObject[] gos, int[] deleteGOinstanceIDs, bool disableRendererInSource)
        {
            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                CombinedMesh entry = meshCombiners[idx];
                if (entry.combinedMesh.targetRenderer == null)
                {
                    entry.combinedMesh.resultSceneObject = _resultSceneObject;
                    entry.combinedMesh.BuildSceneMeshObject(gos, true);
                    if (_LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        MB2_Log.LogDebug("BuildSO combiner {0} goID {1} targetRenID {2} meshID {3}", idx, entry.combinedMesh.targetRenderer.gameObject.GetInstanceID(), entry.combinedMesh.targetRenderer.GetInstanceID(), entry.combinedMesh.GetMesh().GetInstanceID());
                    }
                }
                else
                {
                    if (resultSceneObject != null && entry.combinedMesh.targetRenderer.transform.parent != resultSceneObject.transform)
                    {
                        Debug.LogError("targetRender objects must be children of resultSceneObject");
                        return false;
                    }
                }

                if (entry.gosToAdd.Count > 0 || entry.gosToDelete.Count > 0)
                {
                    entry.combinedMesh.AddDeleteGameObjectsByID(entry.gosToAdd.ToArray(), entry.gosToDelete.ToArray(), disableRendererInSource);
                    if (_LOG_LEVEL >= MB2_LogLevel.debug)
                    {
                        MB2_Log.LogDebug("Baked combiner {0} obsAdded {1} objsRemoved {2} goID {3} targetRenID {4} meshID {5}", idx, entry.gosToAdd.Count, entry.gosToDelete.Count, entry.combinedMesh.targetRenderer.gameObject.GetInstanceID(), entry.combinedMesh.targetRenderer.GetInstanceID(), entry.combinedMesh.GetMesh().GetInstanceID());
                    }
                }

                Renderer targetRen = entry.combinedMesh.targetRenderer;
                Mesh mesh = entry.combinedMesh.GetMesh();
                if (targetRen is MeshRenderer)
                {
                    MeshFilter mf = targetRen.gameObject.GetComponent<MeshFilter>();
                    mf.sharedMesh = mesh;
                }
                else
                {
                    SkinnedMeshRenderer smr = (SkinnedMeshRenderer)targetRen;
                    smr.sharedMesh = mesh;
                }
            }

            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                CombinedMesh entry = meshCombiners[idx];
                for (int j = 0; j < entry.gosToDelete.Count; j++)
                {
                    obj2MeshCombinerMap.Remove(entry.gosToDelete[j]);
                }
            }

            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                CombinedMesh entry = meshCombiners[idx];
                for (int j = 0; j < entry.gosToAdd.Count; j++)
                {
                    obj2MeshCombinerMap.Add(entry.gosToAdd[j].GetInstanceID(), entry);
                }
                if (entry.gosToAdd.Count > 0 || entry.gosToDelete.Count > 0)
                {
                    entry.gosToDelete.Clear();
                    entry.gosToAdd.Clear();
                    entry.numVertsInListToDelete = 0;
                    entry.numVertsInListToAdd = 0;
                    entry.isDirty = true;
                }
            }

            if (LOG_LEVEL >= MB2_LogLevel.debug)
            {
                string summary = "Meshes in combined:";
                for (int idx = 0; idx < meshCombiners.Count; idx++)
                {
                    summary += " mesh" + idx + "(" + meshCombiners[idx].combinedMesh.GetObjectsInCombined().Count + ")\n";
                }
                summary += "children in result: " + resultSceneObject.transform.childCount;
                MB2_Log.LogDebug(summary, LOG_LEVEL);
            }

            return meshCombiners.Count > 0;
        }

        // PORTED_RVA: 0x8d17f2c
        public override void ClearBuffers()
        {
            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                meshCombiners[idx].combinedMesh.ClearBuffers();
            }
            obj2MeshCombinerMap.Clear();
            _bakeStatus = MeshCombiningStatus.preAddDeleteOrUpdate;
        }

        // PORTED_RVA: 0x8d17ff8
        public override void ClearMesh()
        {
            DestroyMesh();
            ClearBuffers();
        }

        // PORTED_RVA: 0x8d18028
        public override void ClearMesh(MB2_EditorMethodsInterface editorMethods)
        {
            DestroyMeshEditor(editorMethods);
            ClearBuffers();
        }

        // PORTED_RVA: 0x8d18058
        internal override void _DisposeRuntimeCreated()
        {
            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                meshCombiners[idx].combinedMesh._DisposeRuntimeCreated();
            }
        }

        // PORTED_RVA: 0x8d180f4
        public override void DestroyMesh()
        {
            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                if (meshCombiners[idx].combinedMesh.targetRenderer != null)
                {
                    MB_Utility.Destroy(meshCombiners[idx].combinedMesh.targetRenderer.gameObject);
                }
                meshCombiners[idx].combinedMesh.Dispose();
            }
            obj2MeshCombinerMap.Clear();
            meshCombiners.Clear();
        }

        // PORTED_RVA: 0x8d182b4
        public override void DestroyMeshEditor(MB2_EditorMethodsInterface editorMethods)
        {
            editorMethods.Destroy(resultSceneObject);
            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                meshCombiners[idx].combinedMesh.ClearMesh();
            }
            obj2MeshCombinerMap.Clear();
            meshCombiners.Clear();
        }

        // PORTED_RVA: 0x8d17bd4
        private void _setMBValues(MB3_MeshCombinerSingle targ)
        {
            targ.validationLevel = _validationLevel;
            targ.textureBakeResults = textureBakeResults;
            targ.outputOption = MB2_OutputOptions.bakeIntoSceneObject;
            if (settingsHolder != null)
            {
                targ.settingsHolder = settingsHolder;
                return;
            }
            targ.renderType = renderType;
            targ.lightmapOption = lightmapOption;
            targ.doNorm = doNorm;
            targ.doTan = doTan;
            targ.doCol = doCol;
            targ.doUV = doUV;
            targ.doUV3 = doUV3;
            targ.doUV4 = doUV4;
            targ.doUV5 = doUV5;
            targ.doUV6 = doUV6;
            targ.doUV7 = doUV7;
            targ.doUV8 = doUV8;
            targ.doBlendShapes = doBlendShapes;
            targ.optimizeAfterBake = optimizeAfterBake;
            targ.pivotLocationType = pivotLocationType;
            targ.uv2UnwrappingParamsHardAngle = uv2UnwrappingParamsHardAngle;
            targ.uv2UnwrappingParamsPackMargin = uv2UnwrappingParamsPackMargin;
            targ.assignToMeshCustomizer = assignToMeshCustomizer;
        }

        // PORTED_RVA: 0x8d18454
        public override List<Material> GetMaterialsOnTargetRenderer()
        {
            HashSet<Material> mats = new HashSet<Material>();
            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                mats.UnionWith(meshCombiners[idx].combinedMesh.GetMaterialsOnTargetRenderer());
            }
            return new List<Material>(mats);
        }

        // PORTED_RVA: 0x8d185a8
        public override void CheckIntegrity()
        {
            if (!MB_Utility.DO_INTEGRITY_CHECKS)
            {
                return;
            }
            for (int idx = 0; idx < meshCombiners.Count; idx++)
            {
                meshCombiners[idx].combinedMesh.CheckIntegrity();
            }
        }
    }
}
