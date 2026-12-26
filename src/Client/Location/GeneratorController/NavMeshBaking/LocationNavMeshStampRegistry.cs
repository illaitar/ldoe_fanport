// PORTED_CLASS: Location.GeneratorController.NavMeshBaking.LocationNavMeshStampRegistry
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location.Generation;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Location.GeneratorController.NavMeshBaking
{
    public sealed class LocationNavMeshStampRegistry
    {
        private readonly List<PrefabNavMeshBaker> _bakers;
        private readonly List<PlannedPrefabNavMeshStamp> _plannedStamps;

        // PORTED_RVA: 0x559d508
        public int Count
        {
            get => _bakers.Count + _plannedStamps.Count;
        }

        // PORTED_RVA: 0x559d56c
        public IReadOnlyList<PlannedPrefabNavMeshStamp> PlannedStamps
        {
            get => _plannedStamps;
        }

        // PORTED_RVA: 0x559e690
        public LocationNavMeshStampRegistry()
        {
            _bakers = new List<PrefabNavMeshBaker>();
            _plannedStamps = new List<PlannedPrefabNavMeshStamp>();
        }

        // PORTED_RVA: 0x559d574
        public int RegisterSupportedObjects(LocationController locationController)
        {
            int count = 0;
            foreach (LocationDecorController decor in locationController.ObjectsCollection.LocationDecors.Values)
            {
                GameObject go = decor != null ? decor.gameObject : null;
                if (go != null && RegisterRoot(go))
                {
                    count++;
                }
            }

            foreach (KeyValuePair<LocationObjectModel, KeyValuePair<GameObject, ILocationObjectController>> entry in locationController.ObjectsCollection.LyingObjectValuesCollection)
            {
                GameObject go = entry.Value.Key;
                if (go != null && RegisterRoot(go))
                {
                    count++;
                }
            }

            return count;
        }

        // PORTED_RVA: 0x559d2c4
        public bool RegisterRoot(GameObject root)
        {
            return TryGetBaker(root, out PrefabNavMeshBaker baker) && Register(baker);
        }

        // PORTED_RVA: 0x559db80
        public bool RegisterPrefab(GameObject prefabRoot, Vector3 position, Quaternion rotation, Vector3 scale)
        {
            if (!TryGetBaker(prefabRoot, out PrefabNavMeshBaker baker))
            {
                return false;
            }
            return RegisterPrefab(baker, Matrix4x4.TRS(position, rotation, scale), rotation, scale);
        }

        // PORTED_RVA: 0x559de2c
        public bool RegisterPrefab(GameObject prefabRoot, Vector3 position, Quaternion rotation, Transform parent)
        {
            if (!TryGetBaker(prefabRoot, out PrefabNavMeshBaker baker))
            {
                return false;
            }
            Vector3 scale = GetWorldScale(prefabRoot.transform, parent);
            return RegisterPrefab(baker, Matrix4x4.TRS(position, rotation, scale), rotation, scale);
        }

        // PORTED_RVA: 0x559e038
        public bool RegisterPrefab(GameObject prefabRoot, Transform parent)
        {
            if (!TryGetBaker(prefabRoot, out PrefabNavMeshBaker baker))
            {
                return false;
            }

            Matrix4x4 localToWorld = parent != null
                ? parent.localToWorldMatrix * prefabRoot.transform.localToWorldMatrix
                : prefabRoot.transform.localToWorldMatrix;

            if (!TryDecomposeTransform(localToWorld, out Quaternion rotation, out Vector3 scale))
            {
                return false;
            }

            return RegisterPrefab(baker, localToWorld, rotation, scale);
        }

        // PORTED_RVA: 0x559da9c
        public bool Register(PrefabNavMeshBaker baker)
        {
            if (_bakers.Contains(baker))
            {
                return false;
            }
            _bakers.Add(baker);
            return true;
        }

        // PORTED_RVA: 0x559d3c0
        public bool UnregisterRoot(GameObject root)
        {
            return TryGetBaker(root, out PrefabNavMeshBaker baker) && _bakers.Remove(baker);
        }

        // PORTED_RVA: 0x559e404
        public void CollectBakers(List<PrefabNavMeshBaker> result)
        {
            result.Clear();
            int i = 0;
            while (i < _bakers.Count)
            {
                PrefabNavMeshBaker baker = _bakers[i];
                if (baker == null)
                {
                    RemoveAtSwapBack(_bakers, i);
                }
                else
                {
                    result.Add(baker);
                    i++;
                }
            }
        }

        // PORTED_RVA: 0x559da44
        private static bool TryGetBaker(GameObject root, out PrefabNavMeshBaker baker)
        {
            return root.TryGetComponent(out baker);
        }

        // PORTED_RVA: 0x559df58
        private static Vector3 GetWorldScale(Transform prefabTransform, Transform parent)
        {
            return parent == null
                ? prefabTransform.localScale
                : Vector3.Scale(parent.lossyScale, prefabTransform.localScale);
        }

        // PORTED_RVA: 0x559dc78
        private bool RegisterPrefab(PrefabNavMeshBaker baker, Matrix4x4 localToWorld, Quaternion rotation, Vector3 scale)
        {
            if (HasZeroScale(scale))
            {
                return false;
            }
            _plannedStamps.Add(new PlannedPrefabNavMeshStamp(baker.StampData, localToWorld, rotation, scale));
            return true;
        }

        // PORTED_RVA: 0x559e1f4
        private static bool TryDecomposeTransform(Matrix4x4 matrix, out Quaternion rotation, out Vector3 scale)
        {
            Vector3 col0 = new Vector3(matrix.m00, matrix.m10, matrix.m20);
            Vector3 col1 = new Vector3(matrix.m01, matrix.m11, matrix.m21);
            Vector3 col2 = new Vector3(matrix.m02, matrix.m12, matrix.m22);
            scale = new Vector3(col0.magnitude, col1.magnitude, col2.magnitude);
            if (HasZeroScale(scale))
            {
                rotation = Quaternion.identity;
                return false;
            }
            rotation = Quaternion.LookRotation(col2 / scale.z, col1 / scale.y);
            return true;
        }

        // PORTED_RVA: 0x559e5b4
        private static bool HasZeroScale(Vector3 scale)
        {
            return Mathf.Approximately(scale.x, 0f) || Mathf.Approximately(scale.y, 0f) || Mathf.Approximately(scale.z, 0f);
        }

        // PORTED_RVA: 0x672f2d0
        private static void RemoveAtSwapBack<T>(List<T> list, int index)
        {
            int last = list.Count - 1;
            list[index] = list[last];
            list.RemoveAt(last);
        }
    }
}
