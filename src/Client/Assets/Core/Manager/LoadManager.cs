using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Start;
using Client.Any.BaseManagers;
using Client.UI;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Manager
{
    public class LoadManager : BaseCoreManager
    {
        private const string DebugHandleDumpFileName = "bundle_loader_dump.txt";
        private readonly Dictionary<LoaderType, BundleLoader> _bundleLoaders = new Dictionary<LoaderType, BundleLoader>();
        private SpriteAtlasAssetManager _spriteAtlasAssetManager;
        private ScreenLoaderBase _nextScreenLoader;
        private ScreenLoaderBase _currentScreenLoader;
        private IAwaiter<Unit> _currentScreenShowingAwaiter;

        public LoadManager()
        {
            _bundleLoaders[LoaderType.Music] = new BundleLoader("bundle_music");
            _bundleLoaders[LoaderType.Audio] = new BundleLoader("bundle_audio");
            _bundleLoaders[LoaderType.DynamicSprites] = new BundleLoader("dynamic_sprites");
            _spriteAtlasAssetManager = new SpriteAtlasAssetManager(_bundleLoaders[LoaderType.DynamicSprites]);
        }

        protected override async IAwaiter<Unit> OnInit()
        {
            await _spriteAtlasAssetManager.LoadStartAtlasses();
            return Unit.unit;
        }

        public BundleLoader GetLoader(LoaderType loaderType)
        {
            if (!_bundleLoaders.TryGetValue(loaderType, out BundleLoader loader))
            {
                loader = new BundleLoader(loaderType.ToString());
                _bundleLoaders[loaderType] = loader;
            }

            return loader;
        }

        public void DebugDumpActiveHandles(string prefix = "")
        {
            string dumpFilePath = GetDebugHandleDumpFilePath(prefix);
            List<string> lines = new List<string>();
            lines.Add(string.Format("[BundleLoaderDump] UTC={0:O}", DateTime.UtcNow));
            lines.Add("[BundleLoaderDump] File=" + dumpFilePath);
            bool hasHandles = false;
            foreach (KeyValuePair<LoaderType, BundleLoader> item in _bundleLoaders.OrderBy(item => item.Key))
            {
                IReadOnlyList<string> snapshot = item.Value.GetDebugHandleSnapshot();
                if (snapshot.Count != 0)
                {
                    lines.Add(string.Format("[BundleLoaderDump] Loader={0}, Id={1}, Handles={2}", item.Key, item.Value.ID, snapshot.Count));
                    lines.AddRange(snapshot.Select(entry => "  " + entry));
                    hasHandles = true;
                }
            }

            if (!hasHandles)
            {
                lines.Add("[BundleLoaderDump] No active handles after scene unload.");
            }

            string report = string.Join(Environment.NewLine, lines);
            AppendDebugDumpToFile(report, dumpFilePath);
        }

        public void UnLoadBigImage(string imageId)
        {
            _spriteAtlasAssetManager.UnLoadBigImage(imageId);
        }

        public Sprite GetSprite(string spriteName)
        {
            return _spriteAtlasAssetManager.GetSprite(spriteName);
        }

        public IAwaiter<Sprite> GetSpriteAsync(string spriteName)
        {
            return _spriteAtlasAssetManager.GetSpriteAsync(spriteName);
        }

        public async Task<bool> CheckSpriteExist(string spriteName)
        {
            return await _spriteAtlasAssetManager.CheckSpriteExist(spriteName);
        }

        protected override void OnDispose()
        {
            _spriteAtlasAssetManager.Dispose();
        }

        private static void AppendDebugDumpToFile(string report, string dumpFilePath)
        {
            File.AppendAllText(dumpFilePath, report + Environment.NewLine + Environment.NewLine);
        }

        private static string GetDebugHandleDumpFilePath(string prefix)
        {
            string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            if (string.IsNullOrEmpty(folderPath))
            {
                folderPath = Application.persistentDataPath;
            }

            return Path.Combine(folderPath, prefix + DebugHandleDumpFileName);
        }
    }
}
