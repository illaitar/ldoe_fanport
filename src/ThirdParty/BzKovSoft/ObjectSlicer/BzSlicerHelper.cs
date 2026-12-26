// PORTED_CLASS: BzKovSoft.ObjectSlicer.BzSlicerHelper
using System;
using System.Collections.Generic;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer
{
    public static class BzSlicerHelper
    {
        private class ShortMeshData
        {
            public bool side;
            public List<BzTriangle> triangles;
            public HashSet<int> indices;
            public HashSet<Vector3> vertices;

            // PORTED_RVA: 0x959f564
            public ShortMeshData()
            {
            }
        }

        // PORTED_RVA: 0x65c8650
        public static T GetSameComponentForDuplicate<T>(T c, GameObject original, GameObject duplicate) where T : Component
        {
            Stack<int> path = new Stack<int>();
            GameObject cur = c.gameObject;
            while (cur != original)
            {
                path.Push(cur.transform.GetSiblingIndex());
                cur = cur.transform.parent.gameObject;
            }
            GameObject target = duplicate;
            while (path.Count != 0)
            {
                target = target.transform.GetChild(path.Pop()).gameObject;
            }
            T[] origComponents = c.gameObject.GetComponents<T>();
            int index = -1;
            for (int i = 0; i < origComponents.Length; i++)
            {
                if ((object)origComponents[i] == (object)c)
                {
                    index = i;
                    break;
                }
            }
            return target.GetComponents<T>()[index];
        }

        // PORTED_RVA: 0x959e9cc
        public static Vector3 Normalize(Vector3 v)
        {
            float inv = 1f / Mathf.Sqrt(v.x * v.x + v.y * v.y + v.z * v.z);
            return new Vector3(v.x * inv, v.y * inv, v.z * inv);
        }

        // PORTED_RVA: 0x959e9fc
        // PORTED_RVA: 0x959f9dc
        // PORTED_RVA: 0x959fa44
        // PORTED_RVA: 0x959fa4c
        public static void GroupTrianglesToMeshes(BzMeshData meshData, bool objectGrouping)
        {
            List<ShortMeshData> meshes = new List<ShortMeshData>();
            foreach (BzTriangle tr in meshData.Triangles)
            {
                ShortMeshData found = null;
                foreach (ShortMeshData mesh in meshes)
                {
                    if (mesh.side != tr.side)
                    {
                        continue;
                    }
                    if (!objectGrouping ||
                        mesh.indices.Contains(tr.i1) ||
                        mesh.indices.Contains(tr.i2) ||
                        mesh.indices.Contains(tr.i3) ||
                        mesh.vertices.Contains(tr.v1) ||
                        mesh.vertices.Contains(tr.v2) ||
                        mesh.vertices.Contains(tr.v3))
                    {
                        found = mesh;
                        break;
                    }
                }
                if (found == null)
                {
                    found = new ShortMeshData
                    {
                        side = tr.side,
                        triangles = new List<BzTriangle>(meshData.Triangles.Count / (meshes.Count + 1)),
                        indices = new HashSet<int>(),
                        vertices = new HashSet<Vector3>()
                    };
                    meshes.Add(found);
                }
                found.triangles.Add(tr);
                found.indices.Add(tr.i1);
                found.indices.Add(tr.i2);
                found.indices.Add(tr.i3);
                found.vertices.Add(tr.v1);
                found.vertices.Add(tr.v2);
                found.vertices.Add(tr.v3);
            }
            while (true)
            {
                meshes.Sort((a, b) => -b.triangles.Count.CompareTo(a.triangles.Count));
                if (!FindIntersection(meshes, out ShortMeshData firstMesh, out ShortMeshData secondMesh))
                {
                    break;
                }
                if (firstMesh.triangles.Count > secondMesh.triangles.Count)
                {
                    firstMesh.triangles.AddRange(secondMesh.triangles);
                    firstMesh.indices.UnionWith(secondMesh.indices);
                    firstMesh.vertices.UnionWith(secondMesh.vertices);
                    meshes.Remove(secondMesh);
                }
                else
                {
                    secondMesh.triangles.AddRange(firstMesh.triangles);
                    secondMesh.indices.UnionWith(firstMesh.indices);
                    secondMesh.vertices.UnionWith(firstMesh.vertices);
                    meshes.Remove(firstMesh);
                }
            }
            List<BzMeshItemData> result = new List<BzMeshItemData>(meshes.Count);
            for (int i = 0; i < meshes.Count; i++)
            {
                ShortMeshData mesh = meshes[i];
                result.Add(new BzMeshItemData
                {
                    side = mesh.side,
                    triangles = mesh.triangles
                });
            }
            meshData.Meshes = result;
        }

        // PORTED_RVA: 0x959bc08
        public static float VolumeOfMesh(List<BzTriangle> triangles, out Vector3 centerOfMass, out Vector3 centerOfPoints)
        {
            centerOfMass = Vector3.zero;
            centerOfPoints = Vector3.zero;
            float volume = 0f;
            for (int i = 0; i < triangles.Count; i++)
            {
                BzTriangle tr = triangles[i];
                float v = SignedVolumeOfTriangle(tr.v1, tr.v2, tr.v3);
                centerOfMass += GetTetrahedronCenter(tr.v1, tr.v2, tr.v3) * v;
                volume += v;
                centerOfPoints += (tr.v1 + tr.v2 + tr.v3) / 3f;
            }
            centerOfMass /= volume;
            centerOfPoints /= (float)triangles.Count;
            return Math.Abs(volume);
        }

        // PORTED_RVA: 0x959f76c
        private static bool FindIntersectionByPoints(ShortMeshData mesh1, ShortMeshData mesh2)
        {
            foreach (BzTriangle tr in mesh1.triangles)
            {
                if (mesh2.indices.Contains(tr.i1) ||
                    mesh2.indices.Contains(tr.i2) ||
                    mesh2.indices.Contains(tr.i3) ||
                    mesh2.vertices.Contains(tr.v1) ||
                    mesh2.vertices.Contains(tr.v2) ||
                    mesh2.vertices.Contains(tr.v3))
                {
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x959f56c
        private static bool FindIntersection(List<ShortMeshData> meshes, out ShortMeshData firstMesh, out ShortMeshData secondMesh)
        {
            for (int i = 0; i < meshes.Count; i++)
            {
                ShortMeshData mesh1 = meshes[i];
                for (int j = i + 1; j < meshes.Count; j++)
                {
                    ShortMeshData mesh2 = meshes[j];
                    if (mesh1.side == mesh2.side && FindIntersectionByPoints(mesh1, mesh2))
                    {
                        firstMesh = mesh1;
                        secondMesh = mesh2;
                        return true;
                    }
                }
            }
            firstMesh = null;
            secondMesh = null;
            return false;
        }

        // PORTED_RVA: 0x959f738
        private static Vector3 GetTetrahedronCenter(Vector3 v1, Vector3 v2, Vector3 v3)
        {
            return (v1 + v2 + v3) * 0.25f;
        }

        // PORTED_RVA: 0x959f6c4
        private static float SignedVolumeOfTriangle(Vector3 p1, Vector3 p2, Vector3 p3)
        {
            Matrix4x4 m = new Matrix4x4(
                new Vector4(p1.x, p1.y, p1.z, 1f),
                new Vector4(p2.x, p2.y, p2.z, 1f),
                new Vector4(p3.x, p3.y, p3.z, 1f),
                new Vector4(0f, 0f, 0f, 1f));
            return m.determinant / 6f;
        }
    }
}
