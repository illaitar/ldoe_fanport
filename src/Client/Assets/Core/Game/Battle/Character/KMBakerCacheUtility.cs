// PORTED_CLASS: Assets.Core.Game.Battle.Character.KMBakerCacheUtility
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public static class KMBakerCacheUtility
    {
        private static readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Game.Battle.Character.CharacterGenerationData, ((global::UnityEngine.Mesh mesh, global::UnityEngine.GameObject go, global::UnityEngine.Texture2D atlas, global::UnityEngine.Texture2D emissionAtlas, global::UnityEngine.Texture2D maskAtlas, global::UnityEngine.Texture2D detailAtlas, global::UnityEngine.Vector2 detailTextureScale) meshData, int count)> CachedData;

        // PORTED_RVA: 0x4bc6f20
        static KMBakerCacheUtility()
        {
            CachedData = new global::System.Collections.Generic.Dictionary<global::Assets.Core.Game.Battle.Character.CharacterGenerationData, ((global::UnityEngine.Mesh mesh, global::UnityEngine.GameObject go, global::UnityEngine.Texture2D atlas, global::UnityEngine.Texture2D emissionAtlas, global::UnityEngine.Texture2D maskAtlas, global::UnityEngine.Texture2D detailAtlas, global::UnityEngine.Vector2 detailTextureScale) meshData, int count)>();
        }

        // PORTED_RVA: 0x4bb7ba4
        public static bool HasData(global::Assets.Core.Game.Battle.Character.CharacterGenerationData key)
        {
            return CachedData.ContainsKey(key);
        }

        // PORTED_RVA: 0x4bb888c
        public static global::System.ValueTuple<global::UnityEngine.Mesh, global::UnityEngine.GameObject, global::UnityEngine.Texture2D, global::UnityEngine.Texture2D, global::UnityEngine.Texture2D, global::UnityEngine.Texture2D, global::UnityEngine.Vector2> GetCachedResult(global::Assets.Core.Game.Battle.Character.CharacterGenerationData key)
        {
            return CachedData[key].meshData;
        }

        // PORTED_RVA: 0x4bb84c4
        public static void StoreResult(global::Assets.Core.Game.Battle.Character.CharacterGenerationData key, global::System.ValueTuple<global::UnityEngine.Mesh, global::UnityEngine.GameObject, global::UnityEngine.Texture2D, global::UnityEngine.Texture2D, global::UnityEngine.Texture2D, global::UnityEngine.Texture2D, global::UnityEngine.Vector2> value)
        {
            if (!CachedData.TryGetValue(key, out ((global::UnityEngine.Mesh mesh, global::UnityEngine.GameObject go, global::UnityEngine.Texture2D atlas, global::UnityEngine.Texture2D emissionAtlas, global::UnityEngine.Texture2D maskAtlas, global::UnityEngine.Texture2D detailAtlas, global::UnityEngine.Vector2 detailTextureScale) meshData, int count) entry))
            {
                entry = (value, 0);
                CachedData.Add(key, entry);
            }

            CachedData[key] = (value, entry.count + 1);
        }

        // PORTED_RVA: 0x4bb4e10
        public static void RemoveResult(global::Assets.Core.Game.Battle.Character.CharacterGenerationData key)
        {
            if (!CachedData.TryGetValue(key, out ((global::UnityEngine.Mesh mesh, global::UnityEngine.GameObject go, global::UnityEngine.Texture2D atlas, global::UnityEngine.Texture2D emissionAtlas, global::UnityEngine.Texture2D maskAtlas, global::UnityEngine.Texture2D detailAtlas, global::UnityEngine.Vector2 detailTextureScale) meshData, int count) entry))
            {
                return;
            }

            int count = entry.count - 1;
            if (count <= 0)
            {
                ClearData(CachedData[key]);
                CachedData.Remove(key);
            }
            else
            {
                CachedData[key] = (entry.meshData, count);
            }
        }

        // PORTED_RVA: 0x4bb9d30
        public static void ClearAll()
        {
            foreach (global::System.Collections.Generic.KeyValuePair<global::Assets.Core.Game.Battle.Character.CharacterGenerationData, ((global::UnityEngine.Mesh mesh, global::UnityEngine.GameObject go, global::UnityEngine.Texture2D atlas, global::UnityEngine.Texture2D emissionAtlas, global::UnityEngine.Texture2D maskAtlas, global::UnityEngine.Texture2D detailAtlas, global::UnityEngine.Vector2 detailTextureScale) meshData, int count)> pair in CachedData)
            {
                ClearData(pair.Value);
            }

            CachedData.Clear();
        }

        // PORTED_RVA: 0x4bc6d70
        private static void ClearData(global::System.ValueTuple<global::System.ValueTuple<global::UnityEngine.Mesh, global::UnityEngine.GameObject, global::UnityEngine.Texture2D, global::UnityEngine.Texture2D, global::UnityEngine.Texture2D, global::UnityEngine.Texture2D, global::UnityEngine.Vector2>, int> data)
        {
            global::UnityEngine.Object.Destroy(data.Item1.Item3);
            global::UnityEngine.Object.Destroy(data.Item1.Item1);
            if (data.Item1.Item6 != null)
            {
                global::UnityEngine.Object.Destroy(data.Item1.Item6);
            }

            if (data.Item1.Item5 != null)
            {
                global::UnityEngine.Object.Destroy(data.Item1.Item5);
            }

            if (data.Item1.Item4 != null)
            {
                global::UnityEngine.Object.Destroy(data.Item1.Item4);
            }
        }

        // PORTED_RVA: 0x4bc6ea8
        [global::UnityEngine.RuntimeInitializeOnLoadMethod(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            CachedData.Clear();
        }
    }
}
