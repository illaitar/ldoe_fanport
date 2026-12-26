// PORTED_CLASS: DigitalOpus.MB.Core.MB3_MeshBakerGrouperGrid
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB3_MeshBakerGrouperGrid : MB3_MeshBakerGrouperBehaviour
    {
        // PORTED_RVA: 0x8cda644
        public override Dictionary<string, List<Renderer>> FilterIntoGroups(List<GameObject> selection, GrouperData d)
        {
            Dictionary<string, List<Renderer>> cell2objs = new Dictionary<string, List<Renderer>>();
            if (d.cellSize.x <= 0f || d.cellSize.y <= 0f || d.cellSize.z <= 0f)
            {
                Debug.LogError("cellSize x,y,z must all be greater than zero.");
                return cell2objs;
            }
            Debug.Log("Collecting renderers in each cell");
            foreach (GameObject t in selection)
            {
                if (t == null)
                {
                    continue;
                }
                Renderer mr = t.GetComponent<Renderer>();
                if (mr is MeshRenderer || mr is SkinnedMeshRenderer)
                {
                    Vector3 p = mr.bounds.center;
                    p.x = Mathf.Floor((p.x - d.origin.x) / d.cellSize.x) * d.cellSize.x;
                    p.y = Mathf.Floor((p.y - d.origin.y) / d.cellSize.y) * d.cellSize.y;
                    p.z = Mathf.Floor((p.z - d.origin.z) / d.cellSize.z) * d.cellSize.z;
                    string key = p.ToString();
                    List<Renderer> gaws;
                    if (cell2objs.ContainsKey(key))
                    {
                        gaws = cell2objs[key];
                    }
                    else
                    {
                        gaws = new List<Renderer>();
                        cell2objs.Add(key, gaws);
                    }
                    if (!gaws.Contains(mr))
                    {
                        gaws.Add(mr);
                    }
                }
            }
            return cell2objs;
        }

        // PORTED_RVA: 0x8cdab68
        public override void DrawGizmos(Bounds sourceObjectBounds, GrouperData d)
        {
            Vector3 cs = d.cellSize;
            if (cs.x <= 0.00001f || cs.y <= 0.00001f || cs.z <= 0.00001f)
            {
                return;
            }
            Gizmos.color = MB3_MeshBakerGrouper.WHITE_TRANSP;
            Vector3 p = sourceObjectBounds.center - sourceObjectBounds.extents;
            Vector3 offset = d.origin;
            offset.x = offset.x % cs.x;
            offset.y = offset.y % cs.y;
            offset.z = offset.z % cs.z;
            Vector3 start;
            start.x = Mathf.Round(p.x / cs.x) * cs.x + offset.x;
            start.y = Mathf.Round(p.y / cs.y) * cs.y + offset.y;
            start.z = Mathf.Round(p.z / cs.z) * cs.z + offset.z;
            if (start.x > p.x) start.x -= cs.x;
            if (start.y > p.y) start.y -= cs.y;
            if (start.z > p.z) start.z -= cs.z;
            Vector3 cr = start;
            int numcells = Mathf.CeilToInt(sourceObjectBounds.size.x / cs.x + sourceObjectBounds.size.y / cs.y + sourceObjectBounds.size.z / cs.z);
            if (numcells > 200)
            {
                Gizmos.DrawWireCube(d.origin + cs / 2f, cs);
            }
            else
            {
                for (; cr.x < sourceObjectBounds.center.x + sourceObjectBounds.extents.x; cr.x += cs.x)
                {
                    cr.y = start.y;
                    for (; cr.y < sourceObjectBounds.center.y + sourceObjectBounds.extents.y; cr.y += cs.y)
                    {
                        cr.z = start.z;
                        for (; cr.z < sourceObjectBounds.center.z + sourceObjectBounds.extents.z; cr.z += cs.z)
                        {
                            Gizmos.DrawWireCube(cr + cs / 2f, cs);
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x8cdb02c
        public override MB3_MeshBakerGrouper.ClusterType GetClusterType()
        {
            return MB3_MeshBakerGrouper.ClusterType.grid;
        }

        // PORTED_RVA: 0x8ccea30
        public MB3_MeshBakerGrouperGrid()
        {
        }
    }
}
