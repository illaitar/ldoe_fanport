using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Assets.Core.Any.Addressable;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Framework.Legacy.Core.Awaiter;
using Models.Extensions;
using Models.Unit;
using UnityEngine;
using UnityEngine.U2D;

namespace Client.UI
{
    public class SpriteAtlasAssetManager
    {
        private readonly BundleLoader _bundleLoader;
        private readonly Dictionary<string, List<SpriteAtlas>> _loadedSpriteSheets = new Dictionary<string, List<SpriteAtlas>>();
        private readonly Dictionary<string, Sprite> _loadedSprites = new Dictionary<string, Sprite>();
        private readonly Dictionary<string, List<string>> _loadedSpritesKey = new Dictionary<string, List<string>>();
        private readonly Dictionary<string, Sprite> _runtimeStandaloneSprites = new Dictionary<string, Sprite>();
        private readonly HashSet<string> _missingStandaloneSprites = new HashSet<string>();
        private readonly HashSet<string> _lazyAtlasses = new HashSet<string>();

        public SpriteAtlasAssetManager(BundleLoader bundleLoader)
        {
            _bundleLoader = bundleLoader;
        }

        private IEnumerable<string> GetLazyatlassesList()
        {
            yield return "Pets";
            yield return "WeaponMods";
        }

        private IEnumerable<string> GetStartAtlassesList()
        {
            yield return "UI";
            yield return "UI_Combines";
            yield return "Store";
            if (!SystemRequirementHelper.LowMemory())
            {
                foreach (string atlas in GetLazyatlassesList())
                {
                    yield return atlas;
                }
            }
        }

        public IAwaiter<Unit[]> LoadStartAtlasses()
        {
            List<IAwaiter<Unit>> list = new List<IAwaiter<Unit>>();
            foreach (string atlas in GetStartAtlassesList())
            {
                list.Add(LoadAtlasSprites(atlas));
            }
            if (SystemRequirementHelper.LowMemory())
            {
                _lazyAtlasses.Clear();
                _lazyAtlasses.AddRange(GetLazyatlassesList());
            }
            return list.WhenAll();
        }

        private async IAwaiter<Unit> LoadAtlasSprites(string addressableLabel, bool immediate = false)
        {
            bool hasSpriteAtlas = false;
            try
            {
                var locHandle = UnityEngine.AddressableAssets.Addressables.LoadResourceLocationsAsync(addressableLabel, typeof(SpriteAtlas));
                locHandle.WaitForCompletion();
                hasSpriteAtlas = locHandle.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded
                    && locHandle.Result != null
                    && locHandle.Result.Count > 0;
                UnityEngine.AddressableAssets.Addressables.Release(locHandle);
            }
            catch (System.Exception)
            {
                hasSpriteAtlas = false;
            }

            if (hasSpriteAtlas)
            {
                IList<SpriteAtlas> atlases = null;
                try
                {
                    atlases = immediate
                        ? _bundleLoader.GetAtlas<SpriteAtlas>(addressableLabel)
                        : await _bundleLoader.GetAtlasAsync<SpriteAtlas>(addressableLabel);
                }
                catch (System.Exception)
                {
                    atlases = null;
                }
                if (atlases != null && atlases.Count > 0)
                {
                    foreach (SpriteAtlas atlas in atlases)
                    {
                        AddAtlas(addressableLabel, atlas);
                    }
                    return Unit.unit;
                }
            }
            try
            {
                IList<Sprite> directSprites = immediate
                    ? _bundleLoader.GetAtlas<Sprite>(addressableLabel)
                    : await _bundleLoader.GetAtlasAsync<Sprite>(addressableLabel);
                if (directSprites != null)
                {
                    if (!_loadedSpriteSheets.ContainsKey(addressableLabel))
                    {
                        _loadedSpriteSheets[addressableLabel] = new List<SpriteAtlas>();
                    }
                    for (int i = 0; i < directSprites.Count; i++)
                    {
                        Sprite sprite = directSprites[i];
                        if (sprite == null || string.IsNullOrEmpty(sprite.name))
                        {
                            continue;
                        }
                        string cleanName = sprite.name.Replace("(Clone)", "");
                        string key = addressableLabel + "/" + cleanName;
                        if (_loadedSprites.TryAdd(key, sprite))
                        {
                            AddSpriteKey(addressableLabel, key);
                        }
                        if (addressableLabel == "UI_Combines")
                        {
                            string uiKey = "UI/" + cleanName;
                            if (_loadedSprites.TryAdd(uiKey, sprite))
                            {
                                AddSpriteKey(addressableLabel, uiKey);
                            }
                        }
                    }
                }
            }
            catch (System.Exception)
            {
            }
            return Unit.unit;
        }

        private void AddAtlas(string addressableLabel, SpriteAtlas atlas)
        {
            if (!_loadedSpriteSheets.TryGetValue(addressableLabel, out List<SpriteAtlas> list))
            {
                list = new List<SpriteAtlas>();
                _loadedSpriteSheets[addressableLabel] = list;
            }
            list.Add(atlas);

            Sprite[] sprites = new Sprite[atlas.spriteCount];
            atlas.GetSprites(sprites);
            for (int i = 0; i < sprites.Length; i++)
            {
                Sprite sprite = sprites[i];
                if (sprite == null)
                {
                    continue;
                }
                string name = sprite.name;
                if (string.IsNullOrEmpty(name))
                {
                    continue;
                }
                string key = addressableLabel + "/" + name.Replace("(Clone)", "");
                if (_loadedSprites.TryAdd(key, sprite))
                {
                    AddSpriteKey(addressableLabel, key);
                }
            }
        }

        private void AddSpriteKey(string addressableLabel, string spriteName)
        {
            if (!_loadedSpritesKey.TryGetValue(addressableLabel, out List<string> list))
            {
                list = new List<string>();
                _loadedSpritesKey[addressableLabel] = list;
            }
            list.Add(spriteName);
        }

        public void UnloadSpriteSheets(string tag)
        {
            if (_loadedSpriteSheets.Remove(tag, out _))
            {
                if (_loadedSpritesKey.TryGetValue(tag, out List<string> list))
                {
                    foreach (string key in list)
                    {
                        _loadedSprites.Remove(key);
                    }
                    list.Clear();
                }
                _bundleLoader.ReleaseCollection(tag, true);
            }
        }

        public void UnLoadBigImage(string imageId)
        {
            if (_loadedSprites.Remove(imageId, out _))
            {
                ReleaseStandaloneSprite(imageId);
                _bundleLoader.ReleaseAsset(imageId, true);
            }
        }

        public bool IsAtlasesLoadedByTag(string tag)
        {
            return _loadedSpriteSheets.ContainsKey(tag);
        }

        public Sprite GetSpriteByTag(string tag, string spriteName)
        {
            if (_loadedSpriteSheets.TryGetValue(tag, out List<SpriteAtlas> sheets))
            {
                Sprite found = sheets.Select(spriteAtlas => spriteAtlas.GetSprite(spriteName)).FirstOrDefault(sprite => sprite != null);
                if (found != null)
                {
                    return found;
                }
            }
            return _loadedSprites.TryGetValue(tag + "/" + spriteName, out Sprite direct) ? direct : null;
        }

        public void RegisterSprite(string spriteName, Sprite sprite)
        {
            _loadedSprites.Add(spriteName, sprite);
        }

        public Sprite GetSprite(string spriteName)
        {
            if (string.IsNullOrEmpty(spriteName))
            {
                return null;
            }
            if (_loadedSprites.TryGetValue(spriteName, out Sprite sprite) && sprite != null)
            {
                return sprite;
            }
            (bool ok, Sprite loaded) = GetSpriteFromBundleLoader(spriteName);
            return ok ? loaded : null;
        }

        public async IAwaiter<Sprite> GetSpriteAsync(string spriteName)
        {
            if (string.IsNullOrEmpty(spriteName))
            {
                return null;
            }
            if (_loadedSprites.TryGetValue(spriteName, out Sprite sprite) && sprite != null)
            {
                return sprite;
            }
            if (_lazyAtlasses.Count != 0 && _lazyAtlasses.ContainsAny(spriteName.Contains, out string atlasLabel))
            {
                await LoadAtlasSprites(atlasLabel);
                _lazyAtlasses.Remove(atlasLabel);
                if (_loadedSprites.TryGetValue(spriteName, out sprite) && sprite != null)
                {
                    return sprite;
                }
            }
            Sprite standalone = await LoadStandaloneSpriteAsync(spriteName);
            return RegisterStandaloneSprite(spriteName, standalone);
        }

        public async Task<bool> CheckSpriteExist(string spriteName)
        {
            return await _bundleLoader.CheckExists(spriteName);
        }

        private (bool, Sprite) GetSpriteFromBundleLoader(string spriteName)
        {
            if (_lazyAtlasses.Count != 0 && _lazyAtlasses.ContainsAny(spriteName.Contains, out string atlasLabel))
            {
                LoadAtlasSprites(atlasLabel, true);
                _lazyAtlasses.Remove(atlasLabel);
                return (true, _loadedSprites[spriteName]);
            }
            Sprite sprite = RegisterStandaloneSprite(spriteName, LoadStandaloneSprite(spriteName));
            if (sprite != null)
            {
                return (true, sprite);
            }
            return (false, null);
        }

        private Sprite LoadStandaloneSprite(string spriteName)
        {
            if (_missingStandaloneSprites.Contains(spriteName))
            {
                return null;
            }
            Texture2D texture = _bundleLoader.Get<Texture2D>(spriteName);
            if (texture == null)
            {
                _missingStandaloneSprites.Add(spriteName);
                return null;
            }
            return CreateRuntimeSprite(texture);
        }

        private async IAwaiter<Sprite> LoadStandaloneSpriteAsync(string spriteName)
        {
            Texture2D texture = await _bundleLoader.GetAsync<Texture2D>(spriteName);
            return texture != null ? CreateRuntimeSprite(texture) : null;
        }

        private static Sprite CreateRuntimeSprite(Texture2D texture)
        {
            Sprite sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.Tight, Vector4.zero, false);
            sprite.name = texture.name;
            return sprite;
        }

        private Sprite RegisterStandaloneSprite(string spriteName, Sprite newSprite)
        {
            if (newSprite == null)
            {
                return null;
            }
            if (_loadedSprites.TryAdd(spriteName, newSprite))
            {
                _runtimeStandaloneSprites[spriteName] = newSprite;
                return newSprite;
            }
            if (_loadedSprites.TryGetValue(spriteName, out Sprite existing) && existing == null)
            {
                _loadedSprites[spriteName] = newSprite;
                _runtimeStandaloneSprites[spriteName] = newSprite;
                return newSprite;
            }
            Object.Destroy(newSprite);
            _bundleLoader.ReleaseAsset(spriteName);
            return existing;
        }

        private void ReleaseStandaloneSprite(string spriteName)
        {
            if (_runtimeStandaloneSprites.Remove(spriteName, out Sprite sprite) && sprite != null)
            {
                Object.Destroy(sprite);
            }
        }

        public void Dispose()
        {
            foreach (Sprite sprite in _runtimeStandaloneSprites.Values)
            {
                if (sprite != null)
                {
                    Object.Destroy(sprite);
                }
            }
            foreach (string key in _runtimeStandaloneSprites.Keys)
            {
                _bundleLoader.ReleaseAsset(key, true);
            }
            foreach (string tag in _loadedSpriteSheets.Keys)
            {
                _bundleLoader.ReleaseCollection(tag, true);
            }
            _runtimeStandaloneSprites.Clear();
            _loadedSpriteSheets.Clear();
            _loadedSprites.Clear();
            _loadedSpritesKey.Clear();
        }
    }
}
