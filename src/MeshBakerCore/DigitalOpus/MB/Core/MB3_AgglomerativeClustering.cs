#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    [Serializable]
    public class MB3_AgglomerativeClustering
    {
        [Serializable]
        public class ClusterNode
        {
            public item_s leaf;
            public ClusterNode cha;
            public ClusterNode chb;
            public int height;
            public float distToMergedCentroid;
            public Vector3 centroid;
            public int[] leafs;
            public int idx;
            public bool isUnclustered = true;

            // PORTED_RVA: 0x8ce15e8
            public ClusterNode(item_s ii, int index)
            {
                leaf = ii;
                idx = index;
                leafs = new int[1];
                leafs[0] = index;
                centroid = ii.coord;
                height = 0;
            }

            // PORTED_RVA: 0x8ce1ad8
            public ClusterNode(ClusterNode a, ClusterNode b, int index, int h, float dist, ClusterNode[] clusters)
            {
                cha = a;
                chb = b;
                idx = index;
                leafs = new int[a.leafs.Length + b.leafs.Length];
                Array.Copy(a.leafs, leafs, a.leafs.Length);
                Array.Copy(b.leafs, 0, leafs, a.leafs.Length, b.leafs.Length);
                Vector3 c = Vector3.zero;
                for (int i = 0; i < leafs.Length; i++)
                {
                    c += clusters[leafs[i]].centroid;
                }
                centroid = c / (float)leafs.Length;
                height = h;
                distToMergedCentroid = dist;
            }
        }

        [Serializable]
        public class item_s
        {
            public GameObject go;
            public Vector3 coord;

            // PORTED_RVA: 0x8ce1d94
            public item_s()
            {
            }
        }

        public class ClusterDistance
        {
            public ClusterNode a;
            public ClusterNode b;

            // PORTED_RVA: 0x8ce1cc8
            public ClusterDistance(ClusterNode aa, ClusterNode bb)
            {
                a = aa;
                b = bb;
            }
        }

        public List<item_s> items = new List<item_s>();
        public ClusterNode[] clusters;
        public bool wasCanceled;
        private const int MAX_PRIORITY_Q_SIZE = 2048;

        // PORTED_RVA: 0x8ce0630
        private float euclidean_distance(Vector3 a, Vector3 b)
        {
            return Vector3.Distance(a, b);
        }

        // PORTED_RVA: 0x8ce06c8
        public bool agglomerate(ProgressUpdateCancelableDelegate progFunc)
        {
            wasCanceled = true;
            if (progFunc != null)
            {
                wasCanceled = progFunc("Filling Priority Queue:", 0f);
            }
            if (items.Count <= 1)
            {
                clusters = new ClusterNode[0];
                return false;
            }
            clusters = new ClusterNode[items.Count * 2 - 1];
            for (int i = 0; i < items.Count; i++)
            {
                clusters[i] = new ClusterNode(items[i], i);
            }
            int nextClusterIdx = items.Count;
            List<ClusterNode> unclustered = new List<ClusterNode>();
            for (int i = 0; i < items.Count; i++)
            {
                clusters[i].isUnclustered = true;
                unclustered.Add(clusters[i]);
            }
            int height = 0;
            Stopwatch sw = new Stopwatch();
            sw.Start();
            float maxDistInQ = 0f;
            long usedMem = GC.GetTotalMemory(false) / 1000000L;
            PriorityQueue<float, ClusterDistance> pq = new PriorityQueue<float, ClusterDistance>();
            while (unclustered.Count > 1)
            {
                if (pq.Count == 0)
                {
                    usedMem = GC.GetTotalMemory(false) / 1000000L;
                    if (progFunc != null)
                    {
                        wasCanceled = progFunc(
                            "Refilling Q:" + (float)(items.Count - unclustered.Count) * 100f / (float)items.Count + " unclustered:" + unclustered.Count + " inQ:" + pq.Count + " usedMem:" + usedMem,
                            (float)(items.Count - unclustered.Count) / (float)items.Count);
                    }
                    maxDistInQ = _RefillPriorityQWithSome(pq, unclustered, clusters, progFunc);
                    if (pq.Count == 0)
                    {
                        break;
                    }
                }
                KeyValuePair<float, ClusterDistance> kv = pq.Dequeue();
                height++;
                while (!kv.Value.a.isUnclustered || !kv.Value.b.isUnclustered)
                {
                    if (pq.Count == 0)
                    {
                        usedMem = GC.GetTotalMemory(false) / 1000000L;
                        if (progFunc != null)
                        {
                            wasCanceled = progFunc(
                                "Creating clusters:" + (float)(items.Count - unclustered.Count) * 100f / (float)items.Count + " unclustered:" + unclustered.Count + " inQ:" + pq.Count + " usedMem:" + usedMem,
                                (float)(items.Count - unclustered.Count) / (float)items.Count);
                        }
                        maxDistInQ = _RefillPriorityQWithSome(pq, unclustered, clusters, progFunc);
                        if (pq.Count == 0)
                        {
                            break;
                        }
                    }
                    kv = pq.Dequeue();
                }
                ClusterNode newNode = new ClusterNode(kv.Value.a, kv.Value.b, nextClusterIdx, height, kv.Key, clusters);
                unclustered.Remove(kv.Value.a);
                unclustered.Remove(kv.Value.b);
                kv.Value.a.isUnclustered = false;
                kv.Value.b.isUnclustered = false;
                if (nextClusterIdx == clusters.Length)
                {
                    UnityEngine.Debug.LogError("how did this happen");
                }
                clusters[nextClusterIdx] = newNode;
                unclustered.Add(newNode);
                newNode.isUnclustered = true;
                for (int i = 0; i < unclustered.Count - 1; i++)
                {
                    float d = euclidean_distance(newNode.centroid, unclustered[i].centroid);
                    if (d < maxDistInQ)
                    {
                        pq.Add(new KeyValuePair<float, ClusterDistance>(d, new ClusterDistance(newNode, unclustered[i])));
                    }
                }
                if (wasCanceled)
                {
                    break;
                }
                usedMem = GC.GetTotalMemory(false) / 1000000L;
                if (progFunc != null)
                {
                    wasCanceled = progFunc(
                        "Creating clusters:" + (float)(items.Count - unclustered.Count) * 100f / (float)items.Count + " unclustered:" + unclustered.Count + " inQ:" + pq.Count + " usedMem:" + usedMem,
                        (float)(items.Count - unclustered.Count) / (float)items.Count);
                }
                nextClusterIdx++;
            }
            if (progFunc != null)
            {
                wasCanceled = progFunc("Finished clustering:", 100f);
            }
            return !wasCanceled;
        }

        // PORTED_RVA: 0x8ce16b4
        private float _RefillPriorityQWithSome(PriorityQueue<float, ClusterDistance> pq, List<ClusterNode> unclustered, ClusterNode[] clusters, ProgressUpdateCancelableDelegate progFunc)
        {
            List<float> allDists = new List<float>(MAX_PRIORITY_Q_SIZE);
            for (int i = 0; i < unclustered.Count; i++)
            {
                for (int j = i + 1; j < unclustered.Count; j++)
                {
                    allDists.Add(euclidean_distance(unclustered[i].centroid, unclustered[j].centroid));
                }
                wasCanceled = progFunc("Refilling Queue Part A:", (float)i / (float)(unclustered.Count * 2));
                if (wasCanceled)
                {
                    return 10f;
                }
            }
            if (allDists.Count == 0)
            {
                return 1e11f;
            }
            float maxDistInQ = NthSmallestElement(allDists, MAX_PRIORITY_Q_SIZE);
            for (int i = 0; i < unclustered.Count; i++)
            {
                for (int j = i + 1; j < unclustered.Count; j++)
                {
                    int idxA = unclustered[i].idx;
                    int idxB = unclustered[j].idx;
                    float d = euclidean_distance(unclustered[i].centroid, unclustered[j].centroid);
                    if (d <= maxDistInQ)
                    {
                        pq.Add(new KeyValuePair<float, ClusterDistance>(d, new ClusterDistance(clusters[idxA], clusters[idxB])));
                    }
                }
                wasCanceled = progFunc("Refilling Queue Part B:", (float)(unclustered.Count + i) / (float)(unclustered.Count * 2));
                if (wasCanceled)
                {
                    return 10f;
                }
            }
            return maxDistInQ;
        }

        // PORTED_RVA: 0x67304bc
        public static T NthSmallestElement<T>(List<T> array, int n) where T : IComparable<T>
        {
            if (n < 0)
            {
                n = 0;
            }
            if (n > array.Count - 1)
            {
                n = array.Count - 1;
            }
            if (array.Count == 0)
            {
                throw new ArgumentException("Array is empty.", "array");
            }
            if (array.Count == 1)
            {
                return array[0];
            }
            return QuickSelectSmallest(array, n)[n];
        }

        // PORTED_RVA: 0x6730b28
        private static List<T> QuickSelectSmallest<T>(List<T> input, int n) where T : IComparable<T>
        {
            int startIndex = 0;
            int endIndex = input.Count - 1;
            int pivotIndex = n;
            System.Random rand = new System.Random();
            while (endIndex > startIndex)
            {
                pivotIndex = QuickSelectPartition(input, startIndex, endIndex, pivotIndex);
                if (pivotIndex == n)
                {
                    break;
                }
                if (pivotIndex > n)
                {
                    endIndex = pivotIndex - 1;
                }
                else
                {
                    startIndex = pivotIndex + 1;
                }
                pivotIndex = rand.Next(startIndex, endIndex);
            }
            return input;
        }

        // PORTED_RVA: 0x6730778
        private static int QuickSelectPartition<T>(List<T> array, int startIndex, int endIndex, int pivotIndex) where T : IComparable<T>
        {
            T pivotValue = array[pivotIndex];
            Swap(array, pivotIndex, endIndex);
            for (int i = startIndex; i < endIndex; i++)
            {
                if (array[i].CompareTo(pivotValue) <= 0)
                {
                    Swap(array, i, startIndex);
                    startIndex++;
                }
            }
            Swap(array, endIndex, startIndex);
            return startIndex;
        }

        // PORTED_RVA: 0x6730d18
        private static void Swap<T>(List<T> array, int index1, int index2)
        {
            if (index1 == index2)
            {
                return;
            }
            T temp = array[index1];
            array[index1] = array[index2];
            array[index2] = temp;
        }

        // PORTED_RVA: 0x8ce1d0c
        public MB3_AgglomerativeClustering()
        {
        }
    }
}
