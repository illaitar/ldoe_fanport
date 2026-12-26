// PORTED_CLASS: BzKovSoft.ObjectSlicer.EventHandlers.BzFixMassHandler
using System;
using System.Threading.Tasks;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer.EventHandlers
{
    [DisallowMultipleComponent]
    public class BzFixMassHandler : MonoBehaviour, IBzObjectSlicedEvent
    {
        private struct ObjectItem
        {
            public GameObject result;
            public Rigidbody rigid;
            public float volume;
            public Vector3 centerOfMass;
        }

        // PORTED_RVA: 0x95aa114
        public bool OnSlice(IBzMeshSlicer meshSlicer, Plane plane, object sliceData)
        {
            return true;
        }

        // PORTED_RVA: 0x95aa11c
        public void ObjectSliced(GameObject original, GameObject[] resultObjects, BzSliceTryResult result, object sliceData)
        {
            Task task = ObjectSlicedAsync(original, result);
            for (int i = 0; i < result.resultObjects.Length; i++)
            {
                result.resultObjects[i].gameObject.GetComponent<IBzMeshSlicer>().AddTask(task);
            }
        }

        // PORTED_RVA: 0x95aa25c
        // PORTED_RVA: 0x95aa978
        // PORTED_RVA: 0x95aae3c
        public async Task ObjectSlicedAsync(GameObject original, BzSliceTryResult result)
        {
            await Task.Yield();
            float mass = original.GetComponent<Rigidbody>().mass;
            ObjectItem[] items = new ObjectItem[result.resultObjects.Length];
            float totalVolume = 0f;
            for (int i = 0; i < result.resultObjects.Length; i++)
            {
                ObjectItem item = GetItem(result.resultObjects[i].gameObject);
                items[i] = item;
                totalVolume += item.volume;
            }
            for (int i = 0; i < items.Length; i++)
            {
                ObjectItem item = items[i];
                item.rigid.mass = mass * item.volume / totalVolume;
                item.rigid.centerOfMass = Vector3.Scale(item.centerOfMass, original.transform.lossyScale);
            }
        }

        // PORTED_RVA: 0x95aa364
        private ObjectItem GetItem(GameObject result)
        {
            Rigidbody rigid = result.GetComponent<Rigidbody>();
            float volume = VolumeOfMesh(result, out Vector3 center);
            return new ObjectItem
            {
                result = result,
                rigid = rigid,
                volume = volume,
                centerOfMass = center
            };
        }

        // PORTED_RVA: 0x95aa438
        private static float VolumeOfMesh(GameObject gameObject, out Vector3 center)
        {
            MeshFilter[] meshFilters = gameObject.GetComponentsInChildren<MeshFilter>();
            center = Vector3.zero;
            float volume = 0f;
            int count = 0;
            for (int i = 0; i < meshFilters.Length; i++)
            {
                MeshFilter meshFilter = meshFilters[i];
                if (meshFilter != null)
                {
                    Mesh sharedMesh = meshFilter.sharedMesh;
                    Vector3 lossyScale = meshFilter.transform.lossyScale;
                    float scale = lossyScale.x * lossyScale.y * lossyScale.z;
                    volume += VolumeOfMesh(sharedMesh, scale, out Vector3 meshCenter);
                    meshCenter = meshFilter.gameObject.transform.TransformPoint(meshCenter);
                    meshCenter = gameObject.transform.InverseTransformPoint(meshCenter);
                    center += meshCenter;
                    count++;
                }
            }
            center /= (float)count;
            return volume;
        }

        // PORTED_RVA: 0x95aa68c
        private static float VolumeOfMesh(Mesh mesh, float scale, out Vector3 center)
        {
            center = Vector3.zero;
            int[] triangles = mesh.triangles;
            Vector3[] vertices = mesh.vertices;
            float volume = 0f;
            for (int i = 0; i < triangles.Length; i += 3)
            {
                Vector3 p1 = vertices[triangles[i]];
                Vector3 p2 = vertices[triangles[i + 1]];
                Vector3 p3 = vertices[triangles[i + 2]];
                float v = SignedVolumeOfTriangle(p1, p2, p3) * scale;
                volume += v;
                center += GetTetrahedronCenter(p1, p2, p3) * v;
            }
            center /= volume;
            return Math.Abs(volume);
        }

        // PORTED_RVA: 0x95aa93c
        private static Vector3 GetTetrahedronCenter(Vector3 v1, Vector3 v2, Vector3 v3)
        {
            return (v1 + v2 + v3) * 0.25f;
        }

        // PORTED_RVA: 0x95aa8c8
        private static float SignedVolumeOfTriangle(Vector3 p1, Vector3 p2, Vector3 p3)
        {
            Matrix4x4 m = new Matrix4x4(
                new Vector4(p1.x, p1.y, p1.z, 1f),
                new Vector4(p2.x, p2.y, p2.z, 1f),
                new Vector4(p3.x, p3.y, p3.z, 1f),
                new Vector4(0f, 0f, 0f, 1f));
            return m.determinant / 6f;
        }

        // PORTED_RVA: 0x95aa970
        public BzFixMassHandler()
        {
        }
    }
}
