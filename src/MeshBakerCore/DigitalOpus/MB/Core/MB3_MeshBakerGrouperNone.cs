// PORTED_CLASS: DigitalOpus.MB.Core.MB3_MeshBakerGrouperNone
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB3_MeshBakerGrouperNone : MB3_MeshBakerGrouperBehaviour
    {
        // PORTED_RVA: 0x8cda3bc
        public override Dictionary<string, List<Renderer>> FilterIntoGroups(List<GameObject> selection, GrouperData d)
        {
            Debug.Log("Filtering into groups none");
            Dictionary<string, List<Renderer>> cell2objs = new Dictionary<string, List<Renderer>>();
            List<Renderer> gaws = new List<Renderer>();
            for (int i = 0; i < selection.Count; i++)
            {
                if (selection[i] != null)
                {
                    gaws.Add(selection[i].GetComponent<Renderer>());
                }
            }
            cell2objs.Add("MeshBaker", gaws);
            return cell2objs;
        }

        // PORTED_RVA: 0x8cda638
        public override void DrawGizmos(Bounds sourceObjectBounds, GrouperData d)
        {
        }

        // PORTED_RVA: 0x8cda63c
        public override MB3_MeshBakerGrouper.ClusterType GetClusterType()
        {
            return MB3_MeshBakerGrouper.ClusterType.none;
        }

        // PORTED_RVA: 0x8ccea48
        public MB3_MeshBakerGrouperNone()
        {
        }
    }
}
