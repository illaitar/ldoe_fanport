// PORTED_CLASS: DigitalOpus.MB.Core.MB3_MeshBakerGrouperCluster
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB3_MeshBakerGrouperCluster : MB3_MeshBakerGrouperBehaviour
    {
        // PORTED_RVA: 0x8cdc254
        public override Dictionary<string, List<Renderer>> FilterIntoGroups(List<GameObject> selection, GrouperData d)
        {
            Dictionary<string, List<Renderer>> cell2objs = new Dictionary<string, List<Renderer>>();
            for (int i = 0; i < d._clustersToDraw.Count; i++)
            {
                MB3_AgglomerativeClustering.ClusterNode node = d._clustersToDraw[i];
                List<Renderer> rrs = new List<Renderer>();
                for (int j = 0; j < node.leafs.Length; j++)
                {
                    Renderer r = d.cluster.clusters[node.leafs[j]].leaf.go.GetComponent<Renderer>();
                    if (r is MeshRenderer || r is SkinnedMeshRenderer)
                    {
                        rrs.Add(r);
                    }
                }
                cell2objs.Add("Cluster_" + i, rrs);
            }
            return cell2objs;
        }

        // PORTED_RVA: 0x8cdc570
        public void BuildClusters(List<GameObject> gos, ProgressUpdateCancelableDelegate progFunc, GrouperData d)
        {
            if (gos.Count == 0)
            {
                Debug.LogWarning("No objects to cluster. Add some objects to the list of Objects To Combine.");
                return;
            }
            if (d.cluster == null)
            {
                d.cluster = new MB3_AgglomerativeClustering();
            }
            List<MB3_AgglomerativeClustering.item_s> its = new List<MB3_AgglomerativeClustering.item_s>();
            for (int i = 0; i < gos.Count; i++)
            {
                if (gos[i] != null && its.Find(x => x.go == gos[i]) == null)
                {
                    Renderer r = gos[i].GetComponent<Renderer>();
                    if (r != null && (r is MeshRenderer || r is SkinnedMeshRenderer))
                    {
                        MB3_AgglomerativeClustering.item_s ii = new MB3_AgglomerativeClustering.item_s();
                        ii.go = gos[i];
                        ii.coord = r.bounds.center;
                        its.Add(ii);
                    }
                }
            }
            d.cluster.items = its;
            d.cluster.agglomerate(progFunc);
            if (!d.cluster.wasCanceled)
            {
                float smallest;
                float largest;
                _BuildListOfClustersToDraw(progFunc, out smallest, out largest, d);
                d.maxDistBetweenClusters = Mathf.Lerp(smallest, largest, 0.9f);
            }
        }

        // PORTED_RVA: 0x8cdca78
        public void _BuildListOfClustersToDraw(ProgressUpdateCancelableDelegate progFunc, out float smallest, out float largest, GrouperData d)
        {
            if (d._clustersToDraw == null)
            {
                d._clustersToDraw = new List<MB3_AgglomerativeClustering.ClusterNode>();
            }
            d._clustersToDraw.Clear();
            if (d.cluster.clusters == null || d.cluster.clusters.Length == 0)
            {
                smallest = 1f;
                largest = 10f;
            }
            else
            {
                if (progFunc != null)
                {
                    progFunc("Building Clusters To Draw A:", 0f);
                }
                largest = 1f;
                smallest = 10000000f;
                for (int i = 0; i < d.cluster.clusters.Length; i++)
                {
                    MB3_AgglomerativeClustering.ClusterNode node = d.cluster.clusters[i];
                    if (node.distToMergedCentroid <= d.maxDistBetweenClusters && (d.includeCellsWithOnlyOneRenderer || node.leaf == null))
                    {
                        d._clustersToDraw.Add(node);
                    }
                    if (node.distToMergedCentroid > largest)
                    {
                        largest = node.distToMergedCentroid;
                    }
                    if (node.height > 0 && node.distToMergedCentroid < smallest)
                    {
                        smallest = node.distToMergedCentroid;
                    }
                }
            }
            if (progFunc != null)
            {
                progFunc("Building Clusters To Draw B:", 0f);
            }
            List<MB3_AgglomerativeClustering.ClusterNode> removeMe = new List<MB3_AgglomerativeClustering.ClusterNode>();
            for (int i = 0; i < d._clustersToDraw.Count; i++)
            {
                removeMe.Add(d._clustersToDraw[i].cha);
                removeMe.Add(d._clustersToDraw[i].chb);
            }
            for (int i = 0; i < removeMe.Count; i++)
            {
                d._clustersToDraw.Remove(removeMe[i]);
            }
            d._radii = new float[d._clustersToDraw.Count];
            if (progFunc != null)
            {
                progFunc("Building Clusters To Draw C:", 0f);
            }
            for (int i = 0; i < d._radii.Length; i++)
            {
                MB3_AgglomerativeClustering.ClusterNode n = d._clustersToDraw[i];
                Bounds b = new Bounds(n.centroid, Vector3.one);
                for (int j = 0; j < n.leafs.Length; j++)
                {
                    Renderer r = d.cluster.clusters[n.leafs[j]].leaf.go.GetComponent<Renderer>();
                    if (r != null)
                    {
                        b.Encapsulate(r.bounds);
                    }
                }
                d._radii[i] = b.extents.magnitude;
            }
            if (progFunc != null)
            {
                progFunc("Building Clusters To Draw D:", 0f);
            }
            if (largest <= smallest)
            {
                Debug.LogError("The smallest distance between clusters is greater than the largest distance between clusters. This should not happen.");
                smallest = 0.00001f;
                if (largest < 10f)
                {
                    largest = 10f;
                }
            }
            d._ObjsExtents = largest + 1f;
            d._minDistBetweenClusters = smallest * 0.1f;
            if (d._ObjsExtents < 2f)
            {
                d._ObjsExtents = 2f;
            }
        }

        // PORTED_RVA: 0x8cdd2e8
        public override void DrawGizmos(Bounds sceneObjectBounds, GrouperData d)
        {
            if (d.cluster == null || d.cluster.clusters == null)
            {
                return;
            }
            Gizmos.color = MB3_MeshBakerGrouper.WHITE_TRANSP;
            for (int i = 0; i < d._clustersToDraw.Count; i++)
            {
                Gizmos.color = MB3_MeshBakerGrouper.WHITE_TRANSP;
                MB3_AgglomerativeClustering.ClusterNode node = d._clustersToDraw[i];
                Gizmos.DrawWireSphere(node.centroid, d._radii[i]);
            }
        }

        // PORTED_RVA: 0x8cdd424
        public override MB3_MeshBakerGrouper.ClusterType GetClusterType()
        {
            return MB3_MeshBakerGrouper.ClusterType.agglomerative;
        }

        // PORTED_RVA: 0x8ccea40
        public MB3_MeshBakerGrouperCluster()
        {
        }
    }
}
