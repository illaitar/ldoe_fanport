// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.WeaponGenerationCacheUtility
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public static class WeaponGenerationCacheUtility
    {
        private static readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData, ((global::UnityEngine.Mesh mesh, global::UnityEngine.Mesh secondMesh) meshData, int count)> CachedData;

        // PORTED_RVA: 0x4aaf5a0
        static WeaponGenerationCacheUtility()
        {
            CachedData = new global::System.Collections.Generic.Dictionary<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData, ((global::UnityEngine.Mesh mesh, global::UnityEngine.Mesh secondMesh) meshData, int count)>();
        }

        // PORTED_RVA: 0x4aae410
        public static bool TryAcquire(global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData key, int ownerCount, out global::System.ValueTuple<global::UnityEngine.Mesh, global::UnityEngine.Mesh> meshData)
        {
            if (!CachedData.TryGetValue(key, out var cached))
            {
                meshData = default;
                return false;
            }

            if (ownerCount > 0)
            {
                CachedData[key] = (cached.meshData, cached.count + ownerCount);
            }

            meshData = cached.meshData;
            return true;
        }

        // PORTED_RVA: 0x4aae5a4
        public static global::System.ValueTuple<global::UnityEngine.Mesh, global::UnityEngine.Mesh> StoreGenerated(global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData key, global::System.ValueTuple<global::UnityEngine.Mesh, global::UnityEngine.Mesh> value, int ownerCount)
        {
            if (!CachedData.TryGetValue(key, out var cached))
            {
                CachedData[key] = (value, ownerCount);
                return value;
            }

            if (value.Item1 != null && value.Item1 != cached.meshData.mesh)
            {
                global::UnityEngine.Object.Destroy(value.Item1);
            }

            if (ownerCount > 0)
            {
                CachedData[key] = (cached.meshData, cached.count + ownerCount);
            }

            return cached.meshData;
        }

        // PORTED_RVA: 0x4aae840
        public static bool IsBoundTo(global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView view, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData key)
        {
            return view != null && view.CachedWeaponGenerationKey.HasValue && view.CachedWeaponGenerationKey.Value.Equals(key);
        }

        // PORTED_RVA: 0x4aaee14
        public static void BindView(global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView view, global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData key)
        {
            if (view == null || IsBoundTo(view, key))
            {
                return;
            }

            ReleaseViewInternal(view, false);
            view.CachedWeaponGenerationKey = key;
        }

        // PORTED_RVA: 0x4aae13c
        public static void ReleaseView(global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView view)
        {
            ReleaseViewInternal(view, true);
        }

        // PORTED_RVA: 0x4aaf100
        public static void RemoveResult(global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData key, int ownerCount = 1)
        {
            if (ownerCount <= 0 || !CachedData.TryGetValue(key, out var cached))
            {
                return;
            }

            int remaining = cached.count - ownerCount;
            if (remaining <= 0)
            {
                ClearData(cached);
                CachedData.Remove(key);
            }
            else
            {
                CachedData[key] = (cached.meshData, remaining);
            }
        }

        // PORTED_RVA: 0x4aaf344
        public static void ClearAll()
        {
            foreach (var pair in CachedData)
            {
                ClearData(pair.Value);
            }

            CachedData.Clear();
        }

        // PORTED_RVA: 0x4aaf2e8
        private static void ClearData(global::System.ValueTuple<global::System.ValueTuple<global::UnityEngine.Mesh, global::UnityEngine.Mesh>, int> data)
        {
            global::UnityEngine.Object.Destroy(data.Item1.Item1);
        }

        // PORTED_RVA: 0x4aaef44
        private static void ReleaseViewInternal(global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView view, bool clearMeshes)
        {
            if (view == null || !view.CachedWeaponGenerationKey.HasValue)
            {
                return;
            }

            RemoveResult(view.CachedWeaponGenerationKey.Value, 1);
            view.CachedWeaponGenerationKey = null;
            if (!clearMeshes)
            {
                return;
            }

            if (view.SkinnedMeshRenderer != null)
            {
                view.SkinnedMeshRenderer.sharedMesh = null;
            }

            if (view.MeshFilter != null)
            {
                view.MeshFilter.sharedMesh = null;
            }

            if (view.SecondWeaponMeshFilter != null)
            {
                view.SecondWeaponMeshFilter.sharedMesh = null;
            }
        }

        // PORTED_RVA: 0x4aaf528
        [global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            CachedData.Clear();
        }
    }
}
