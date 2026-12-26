using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.U2D;

namespace Client.UI
{
    public class SpriteAtlasPreloadUtility
    {
        // PORTED_RVA: 0x48e9be4
        public static readonly Dictionary<string, SpriteAtlas> AllSpriteAtlases = new Dictionary<string, SpriteAtlas>();

        // PORTED_RVA: 0x48e9a88
        // PORTED_RVA: 0x48e9c7c
        // PORTED_RVA: 0x48ea568
        public static async Task PreloadSpriteSheets(string assetLabel)
        {
            IList<IResourceLocation> locations = await Addressables.LoadResourceLocationsAsync(assetLabel, typeof(SpriteAtlas)).Task;
            List<Task<SpriteAtlas>> tasks = new List<Task<SpriteAtlas>>();
            foreach (IResourceLocation location in locations)
            {
                tasks.Add(Addressables.LoadAssetAsync<SpriteAtlas>(location).Task);
            }
            SpriteAtlas[] atlases = await Task.WhenAll(tasks);
            for (int i = 0; i < atlases.Length; i++)
            {
                SpriteAtlas atlas = atlases[i];
                AllSpriteAtlases.Add(atlas.tag, atlas);
            }
        }

        // PORTED_RVA: 0x48e9b64
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            AllSpriteAtlases.Clear();
        }

        // PORTED_RVA: 0x48e9bdc
        public SpriteAtlasPreloadUtility()
        {
        }
    }
}
