// PORTED_CLASS: DigitalOpus.MB.Core.MB3_MeshBakerGrouperPie
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace DigitalOpus.MB.Core
{
    public class MB3_MeshBakerGrouperPie : MB3_MeshBakerGrouperBehaviour
    {
        // PORTED_RVA: 0x8cdb034
        public override Dictionary<string, List<Renderer>> FilterIntoGroups(List<GameObject> selection, GrouperData d)
        {
            Dictionary<string, List<Renderer>> cell2objs = new Dictionary<string, List<Renderer>>();
            if (d.pieNumSegments == 0)
            {
                Debug.LogError("pieNumSegments must be greater than zero.");
                return cell2objs;
            }
            if (d.pieAxis.magnitude <= 0.000001f)
            {
                Debug.LogError("Pie axis vector is too short.");
                return cell2objs;
            }
            if (d.ringSpacing <= 0.000001f)
            {
                Debug.LogError("Ring spacing is too small.");
                return cell2objs;
            }
            d.pieAxis.Normalize();
            Quaternion r = Quaternion.FromToRotation(d.pieAxis, Vector3.up);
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
                    Vector3 p = mr.bounds.center - d.origin;
                    p = r * p;
                    Vector3 pNorm = p.normalized;
                    float deg = 0f;
                    if (Mathf.Abs(pNorm.x) >= 0.0001f || Mathf.Abs(pNorm.z) >= 0.0001f)
                    {
                        deg = Mathf.Atan2(pNorm.x, pNorm.z) * Mathf.Rad2Deg;
                        if (deg < 0f)
                        {
                            deg = 360f + deg;
                        }
                    }
                    int seg = Mathf.FloorToInt(deg / 360f * (float)d.pieNumSegments);
                    int ring = Mathf.FloorToInt(new Vector2(p.x, p.z).magnitude / d.ringSpacing);
                    if (ring == 0 && d.combineSegmentsInInnermostRing)
                    {
                        seg = 0;
                    }
                    string key = "seg_" + seg + "_ring_" + ring;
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

        // PORTED_RVA: 0x8cdb930
        public override void DrawGizmos(Bounds sourceObjectBounds, GrouperData d)
        {
            if (d.pieAxis.magnitude < 0.1f || d.pieNumSegments < 1)
            {
                return;
            }
            Gizmos.color = MB3_MeshBakerGrouper.WHITE_TRANSP;
            float rad = sourceObjectBounds.extents.magnitude;
            int numRings = Mathf.CeilToInt(rad / d.ringSpacing);
            numRings = Mathf.Max(1, numRings);
            for (int i = 0; i < numRings; i++)
            {
                DrawCircle(d.pieAxis.normalized, d.origin, d.ringSpacing * (float)(i + 1), 24);
            }
            Quaternion rAxis = Quaternion.FromToRotation(Vector3.up, d.pieAxis);
            Quaternion rStep = Quaternion.AngleAxis(180f / (float)d.pieNumSegments, Vector3.up);
            Vector3 spoke = Vector3.forward;
            for (int i = 0; i < d.pieNumSegments; i++)
            {
                Vector3 v = rAxis * spoke;
                Vector3 start = d.origin;
                int ringsToDraw = numRings;
                if (d.combineSegmentsInInnermostRing)
                {
                    if (numRings - 1 == 0)
                    {
                        return;
                    }
                    start = d.origin + v.normalized * d.ringSpacing;
                    ringsToDraw = numRings - 1;
                }
                Gizmos.DrawLine(start, start + v.normalized * (d.ringSpacing * (float)ringsToDraw));
                spoke = rStep * spoke;
                spoke = rStep * spoke;
            }
        }

        // PORTED_RVA: 0x8cdc230
        private static int MaxIndexInVector3(Vector3 v)
        {
            int idx = 0;
            float maxVal = v.x;
            if (v.y > maxVal)
            {
                idx = 1;
                maxVal = v.y;
            }
            if (v.z > maxVal)
            {
                idx = 2;
            }
            return idx;
        }

        // PORTED_RVA: 0x8cdbf04
        public static void DrawCircle(Vector3 axis, Vector3 center, float radius, int subdiv)
        {
            Quaternion q = Quaternion.AngleAxis(360 / subdiv, axis);
            Vector3 v = axis;
            int idx = MaxIndexInVector3(v);
            if (idx == 0)
            {
                v.x = axis.y;
                v.y = -axis.x;
            }
            else if (idx == 1)
            {
                v.y = axis.x;
                v.x = -axis.y;
            }
            else
            {
                v.z = axis.y;
                v.y = -axis.z;
            }
            v = Vector3.ProjectOnPlane(v, axis);
            v.Normalize();
            v *= radius;
            for (int i = 0; i < subdiv + 1; i++)
            {
                Vector3 next = q * v;
                Gizmos.color = MB3_MeshBakerGrouper.WHITE_TRANSP;
                Gizmos.DrawLine(center + v, center + next);
                v = next;
            }
        }

        // PORTED_RVA: 0x8cdc24c
        public override MB3_MeshBakerGrouper.ClusterType GetClusterType()
        {
            return MB3_MeshBakerGrouper.ClusterType.pie;
        }

        // PORTED_RVA: 0x8ccea38
        public MB3_MeshBakerGrouperPie()
        {
        }
    }
}
