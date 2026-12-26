// PORTED_CLASS: DigitalOpus.MB.Core.MB3_MeshBakerGrouperBehaviour
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public abstract class MB3_MeshBakerGrouperBehaviour
    {
        public abstract Dictionary<string, List<Renderer>> FilterIntoGroups(List<GameObject> selection, GrouperData d);
        public abstract void DrawGizmos(Bounds sourceObjectBounds, GrouperData d);

        // PORTED_RVA: 0x8ccf000
        public List<MB3_MeshBakerCommon> DoClustering(MB3_TextureBaker tb, MB3_MeshBakerGrouper grouper, GrouperData d)
        {
            List<MB3_MeshBakerCommon> outBakers = new List<MB3_MeshBakerCommon>();
            if ((grouper.prefabOptions_autoGeneratePrefabs || grouper.prefabOptions_mergeOutputIntoSinglePrefab) && Application.isPlaying)
            {
                Debug.LogError("Cannot generate prefabs while playing. Prefabs can only be generated in the editor and not in play mode.");
                return outBakers;
            }
            Dictionary<string, List<Renderer>> cell2objs = FilterIntoGroups(tb.GetObjectsToCombine(), d);
            if (d.clusterOnLMIndex)
            {
                Dictionary<string, List<Renderer>> cell2objsNew = new Dictionary<string, List<Renderer>>();
                foreach (string key in cell2objs.Keys)
                {
                    List<Renderer> gaws = cell2objs[key];
                    Dictionary<int, List<Renderer>> lmIdx2objs = GroupByLightmapIndex(gaws);
                    foreach (int lmKey in lmIdx2objs.Keys)
                    {
                        string keyNew = key + "-LM-" + lmKey;
                        cell2objsNew.Add(keyNew, lmIdx2objs[lmKey]);
                    }
                }
                cell2objs = cell2objsNew;
            }
            if (d.clusterByLODLevel)
            {
                Dictionary<string, List<Renderer>> cell2objsNew = new Dictionary<string, List<Renderer>>();
                foreach (string key in cell2objs.Keys)
                {
                    List<Renderer> gaws = cell2objs[key];
                    foreach (Renderer r in gaws)
                    {
                        if (r == null)
                        {
                            continue;
                        }
                        bool foundInLOD = false;
                        LODGroup lodg = r.GetComponentInParent<LODGroup>();
                        if (lodg != null)
                        {
                            LOD[] lods = lodg.GetLODs();
                            for (int i = 0; i < lods.Length; i++)
                            {
                                Renderer[] rs = lods[i].renderers;
                                if (Array.Find(rs, x => x == r) != null)
                                {
                                    foundInLOD = true;
                                    string keyNew = string.Format("{0}_LOD{1}", key, i);
                                    List<Renderer> newGaws;
                                    if (!cell2objsNew.TryGetValue(keyNew, out newGaws))
                                    {
                                        newGaws = new List<Renderer>();
                                        cell2objsNew.Add(keyNew, newGaws);
                                    }
                                    if (!newGaws.Contains(r))
                                    {
                                        newGaws.Add(r);
                                    }
                                }
                            }
                        }
                        if (!foundInLOD)
                        {
                            string keyNew = string.Format("{0}_LOD0", key);
                            List<Renderer> newGaws;
                            if (!cell2objsNew.TryGetValue(keyNew, out newGaws))
                            {
                                newGaws = new List<Renderer>();
                                cell2objsNew.Add(keyNew, newGaws);
                            }
                            if (!newGaws.Contains(r))
                            {
                                newGaws.Add(r);
                            }
                        }
                    }
                }
                cell2objs = cell2objsNew;
            }
            int numBakersWithOnlyOneRenderer = 0;
            foreach (string key in cell2objs.Keys)
            {
                List<Renderer> gaws = cell2objs[key];
                if (gaws.Count > 1 || grouper.data.includeCellsWithOnlyOneRenderer)
                {
                    outBakers.Add(AddMeshBaker(grouper, tb, key, gaws));
                }
                else
                {
                    numBakersWithOnlyOneRenderer++;
                }
            }
            Debug.Log(string.Format("Found {0} cells with Renderers. Not creating bakers for {1} because there is only one mesh in the cell. Creating {2} bakers.", cell2objs.Count, numBakersWithOnlyOneRenderer, cell2objs.Count - numBakersWithOnlyOneRenderer));
            return outBakers;
        }

        // PORTED_RVA: 0x8cd9d6c
        private Dictionary<int, List<Renderer>> GroupByLightmapIndex(List<Renderer> gaws)
        {
            Dictionary<int, List<Renderer>> lmIdx2objs = new Dictionary<int, List<Renderer>>();
            for (int i = 0; i < gaws.Count; i++)
            {
                List<Renderer> objs;
                if (lmIdx2objs.ContainsKey(gaws[i].lightmapIndex))
                {
                    objs = lmIdx2objs[gaws[i].lightmapIndex];
                }
                else
                {
                    objs = new List<Renderer>();
                    lmIdx2objs.Add(gaws[i].lightmapIndex, objs);
                }
                objs.Add(gaws[i]);
            }
            return lmIdx2objs;
        }

        // PORTED_RVA: 0x8cd9fd8
        private MB3_MeshBakerCommon AddMeshBaker(MB3_MeshBakerGrouper grouper, MB3_TextureBaker tb, string key, List<Renderer> gaws)
        {
            int numVerts = 0;
            for (int i = 0; i < gaws.Count; i++)
            {
                Mesh m = MB_Utility.GetMesh(gaws[i].gameObject);
                if (m != null)
                {
                    numVerts += m.vertexCount;
                }
            }
            GameObject nmb = new GameObject("MeshBaker-" + key);
            nmb.transform.position = Vector3.zero;
            MB3_MeshBakerCommon newMeshBaker;
            if (numVerts >= 65535)
            {
                newMeshBaker = nmb.AddComponent<MB3_MultiMeshBaker>();
                newMeshBaker.useObjsToMeshFromTexBaker = false;
            }
            else
            {
                newMeshBaker = nmb.AddComponent<MB3_MeshBaker>();
                newMeshBaker.useObjsToMeshFromTexBaker = false;
            }
            newMeshBaker.textureBakeResults = tb.textureBakeResults;
            newMeshBaker.transform.parent = tb.transform;
            newMeshBaker.meshCombiner.settingsHolder = grouper;
            for (int i = 0; i < gaws.Count; i++)
            {
                newMeshBaker.GetObjectsToCombine().Add(gaws[i].gameObject);
            }
            return newMeshBaker;
        }

        // PORTED_RVA: 0x8cda340
        public virtual MB3_MeshBakerGrouper.ClusterType GetClusterType()
        {
            return MB3_MeshBakerGrouper.ClusterType.none;
        }

        // PORTED_RVA: 0x8cda348
        protected MB3_MeshBakerGrouperBehaviour()
        {
        }
    }
}
