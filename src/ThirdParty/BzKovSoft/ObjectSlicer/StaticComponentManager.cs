// PORTED_CLASS: BzKovSoft.ObjectSlicer.StaticComponentManager
using System;
using System.Linq;
using BzKovSoft.ObjectSlicer.MeshGenerator;
using UnityEngine;

namespace BzKovSoft.ObjectSlicer
{
    public class StaticComponentManager : IComponentManager
    {
        public class ColliderSliceResult
        {
            public Collider OriginalCollider;
            public Vector3 center;
            public BzMeshDataDissector meshDissector;
            public SliceResult SliceResult;
            public int groupNumberNeg;
            public int groupNumberPos;

            // PORTED_RVA: 0x95a53f4
            public ColliderSliceResult()
            {
            }
        }

        public class MeshColliderConf
        {
            public readonly Mesh Mesh;
            public readonly PhysicsMaterial Material;

            // PORTED_RVA: 0x95a254c
            public MeshColliderConf(Mesh mesh, PhysicsMaterial material)
            {
                Mesh = mesh;
                Material = material;
            }
        }

        protected readonly GameObject _originalObject;
        protected readonly Plane _plane;
        public readonly ColliderSliceResult[] _colliderResults;

        // PORTED_RVA: 0x95a0dec
        public bool Success
        {
            get
            {
                return _colliderResults != null;
            }
        }

        // PORTED_RVA: 0x959d320
        public StaticComponentManager(GameObject go, Plane plane, Collider[] colliders)
        {
            _originalObject = go;
            _plane = plane;
            _colliderResults = SliceColliders(plane, colliders);
        }

        // PORTED_RVA: 0x95a12f0
        // PORTED_RVA: 0x95a1f24
        // PORTED_RVA: 0x95a1f2c
        // PORTED_RVA: 0x95a53fc
        // PORTED_RVA: 0x95a5464
        // PORTED_RVA: 0x95a546c
        // PORTED_RVA: 0x95a5488
        // PORTED_RVA: 0x95a549c
        // PORTED_RVA: 0x95a54e0
        // PORTED_RVA: 0x95a5510
        public void OnSlicedWorkerThread(OneObjectItem[] resultObjects)
        {
            for (int i = 0; i < _colliderResults.Length; i++)
            {
                ColliderSliceResult colliderResult = _colliderResults[i];
                SliceResult sliceResult = colliderResult.meshDissector.Slice();
                colliderResult.SliceResult = sliceResult;
                switch (sliceResult)
                {
                    case SliceResult.Neg:
                    {
                        OneObjectItem closest = GetClosestObjectItem(colliderResult, resultObjects, false);
                        colliderResult.groupNumberNeg = closest.groupNumber;
                        colliderResult.groupNumberPos = closest.groupNumber;
                        break;
                    }
                    case SliceResult.Pos:
                    {
                        OneObjectItem closest = GetClosestObjectItem(colliderResult, resultObjects, true);
                        colliderResult.groupNumberNeg = closest.groupNumber;
                        colliderResult.groupNumberPos = closest.groupNumber;
                        break;
                    }
                    case SliceResult.Sliced:
                    {
                        OneObjectItem closestNeg = GetClosestObjectItem(colliderResult, resultObjects, false);
                        OneObjectItem closestPos = GetClosestObjectItem(colliderResult, resultObjects, true);
                        colliderResult.groupNumberNeg = closestNeg.groupNumber;
                        colliderResult.groupNumberPos = closestPos.groupNumber;
                        break;
                    }
                    default:
                        throw new InvalidOperationException();
                }
            }
            for (int i = 0; i < resultObjects.Length; i++)
            {
                OneObjectItem item = resultObjects[i];
                if (_colliderResults.Any(r => r.groupNumberNeg == item.groupNumber || r.groupNumberPos == item.groupNumber))
                {
                    continue;
                }
                Vector3 center = Vector3.zero;
                float sumVolume = item.meshes.Where(m => m.SliceType == SliceType.Slice).Sum(m => m.Volume);
                foreach (OneObjectItemMesh mesh in item.meshes)
                {
                    if (mesh.SliceType == SliceType.Slice)
                    {
                        center += mesh.CenterOfMass / sumVolume * mesh.Volume;
                    }
                }
                float minDist = float.MaxValue;
                for (int j = 0; j < resultObjects.Length; j++)
                {
                    OneObjectItem other = resultObjects[j];
                    if (item.side != other.side || item.groupNumber == other.groupNumber)
                    {
                        continue;
                    }
                    if (!_colliderResults.Any(r => r.groupNumberNeg == other.groupNumber || r.groupNumberPos == other.groupNumber))
                    {
                        continue;
                    }
                    other.meshes.Sum(m => m.Volume);
                    foreach (OneObjectItemMesh mesh in other.meshes)
                    {
                        float sqrDist = (center - mesh.CenterOfMass).sqrMagnitude;
                        if (sqrDist < minDist)
                        {
                            minDist = sqrDist;
                            item.groupNumber = other.groupNumber;
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x95a1f34
        // PORTED_RVA: 0x95a54b0
        // PORTED_RVA: 0x95a54cc
        public void OnSlicedMainThread(OneObjectItem[] resultObjects)
        {
            for (int i = 0; i < _colliderResults.Length; i++)
            {
                ColliderSliceResult colliderResult = _colliderResults[i];
                Collider[] colliders = new Collider[resultObjects.Length];
                for (int j = 0; j < colliders.Length; j++)
                {
                    colliders[j] = BzSlicerHelper.GetSameComponentForDuplicate(colliderResult.OriginalCollider, _originalObject, resultObjects[j].newObject);
                }
                switch (colliderResult.SliceResult)
                {
                    case SliceResult.Neg:
                        for (int j = 0; j < resultObjects.Length; j++)
                        {
                            if (resultObjects[j].groupNumber != colliderResult.groupNumberNeg)
                            {
                                UnityEngine.Object.Destroy(colliders[j]);
                            }
                        }
                        break;
                    case SliceResult.Pos:
                        for (int j = 0; j < resultObjects.Length; j++)
                        {
                            if (resultObjects[j].groupNumber != colliderResult.groupNumberPos)
                            {
                                UnityEngine.Object.Destroy(colliders[j]);
                            }
                        }
                        break;
                    case SliceResult.Sliced:
                    {
                        BzMeshItemData meshNeg = colliderResult.meshDissector.MeshData.Meshes.Where(m => !m.side).Single();
                        BzMeshItemData meshPos = colliderResult.meshDissector.MeshData.Meshes.Where(m => m.side).Single();
                        BzGeneratedMesh genNeg = colliderResult.meshDissector.MeshData.GenerateMeshes(meshNeg);
                        BzGeneratedMesh genPos = colliderResult.meshDissector.MeshData.GenerateMeshes(meshPos);
                        MeshColliderConf confNeg = new MeshColliderConf(genNeg.mesh, colliderResult.OriginalCollider.material);
                        MeshColliderConf confPos = new MeshColliderConf(genPos.mesh, colliderResult.OriginalCollider.material);
                        for (int j = 0; j < resultObjects.Length; j++)
                        {
                            Collider collider = colliders[j];
                            OneObjectItem item = resultObjects[j];
                            GameObject go = collider.gameObject;
                            UnityEngine.Object.Destroy(collider);
                            if (item.groupNumber == colliderResult.groupNumberNeg)
                            {
                                AddCollider(confNeg, go);
                            }
                            else if (item.groupNumber == colliderResult.groupNumberPos)
                            {
                                AddCollider(confPos, go);
                            }
                        }
                        break;
                    }
                    default:
                        throw new InvalidOperationException();
                }
            }
        }

        // PORTED_RVA: 0x95a1b4c
        private static OneObjectItem GetClosestObjectItem(ColliderSliceResult colliderResult, OneObjectItem[] resultObjects, bool side)
        {
            OneObjectItem closest = null;
            float minDist = float.MaxValue;
            for (int i = 0; i < resultObjects.Length; i++)
            {
                OneObjectItem item = resultObjects[i];
                if (item.side != side)
                {
                    continue;
                }
                foreach (OneObjectItemMesh mesh in item.meshes)
                {
                    float sqrDist = (colliderResult.center - mesh.CenterOfPoints).sqrMagnitude;
                    if (sqrDist < minDist)
                    {
                        minDist = sqrDist;
                        closest = item;
                    }
                    foreach (Vector3 worldVertex in colliderResult.meshDissector.MeshData.WorldVertices)
                    {
                        sqrDist = (worldVertex - mesh.CenterOfPoints).sqrMagnitude;
                        if (sqrDist < minDist)
                        {
                            minDist = sqrDist;
                            closest = item;
                        }
                    }
                }
            }
            return closest;
        }

        // PORTED_RVA: 0x95a2590
        private static void AddCollider(MeshColliderConf colliderConf, GameObject go)
        {
            MeshCollider meshCollider = go.AddComponent<MeshCollider>();
            meshCollider.sharedMesh = colliderConf.Mesh;
            meshCollider.sharedMaterial = colliderConf.Material;
            meshCollider.convex = true;
        }

        // PORTED_RVA: 0x95a0dfc
        private static ColliderSliceResult[] SliceColliders(Plane plane, Collider[] colliders)
        {
            ColliderSliceResult[] results = new ColliderSliceResult[colliders.Length];
            for (int i = 0; i < colliders.Length; i++)
            {
                Collider collider = colliders[i];
                BoxCollider box = collider as BoxCollider;
                SphereCollider sphere = collider as SphereCollider;
                CapsuleCollider capsule = collider as CapsuleCollider;
                MeshCollider meshCollider = collider as MeshCollider;
                Mesh mesh;
                if (box != null)
                {
                    mesh = Cube.Create(box.size, box.center);
                }
                else if (sphere != null)
                {
                    mesh = IcoSphere.Create(sphere.radius, sphere.center, 1);
                }
                else if (capsule != null)
                {
                    mesh = Capsule.Create(capsule.radius, capsule.height, capsule.direction, capsule.center, 12, 4);
                }
                else if (meshCollider != null)
                {
                    mesh = UnityEngine.Object.Instantiate(meshCollider.sharedMesh);
                }
                else
                {
                    throw new NotSupportedException("Not supported collider type '" + collider.GetType().Name + "'");
                }
                results[i] = PrepareSliceCollider(collider, mesh, plane);
            }
            return results;
        }

        // PORTED_RVA: 0x95a2e40
        public static ColliderSliceResult PrepareSliceCollider(Collider collider, Mesh mesh, Plane plane)
        {
            ColliderSliceResult result = new ColliderSliceResult();
            BzSliceColliderAdapter adapter = new BzSliceColliderAdapter(collider.transform);
            BzMeshDataDissector dissector = new BzMeshDataDissector(mesh, plane, null, adapter, BzSliceConfiguration.GetDefault(), false);
            result.OriginalCollider = collider;
            result.meshDissector = dissector;
            result.center = collider.bounds.center;
            return result;
        }
    }
}
