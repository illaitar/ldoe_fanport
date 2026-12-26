// PORTED_CLASS: Client.UI.Demo.UISpriteAtlasDemo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.U2D;

namespace Client.UI.Demo
{
    public class UISpriteAtlasDemo : MonoBehaviour
    {
        [SerializeField]
        private AssetLabelReference _atlasLabel;

        [SerializeField]
        private UISpriteAtlasWindow _window;

        private Dictionary<string, SpriteAtlas> _loadedSpriteAtlases = new Dictionary<string, SpriteAtlas>();
        private List<(string, Sprite)> _spriteAtlasesValues = new List<(string, Sprite)>();
        private GameObject _createdObject;
        private bool _isInit;

        // PORTED_RVA: 0x48ea5d0
        public async void Init()
        {
            if (!_isInit)
            {
                await LoadUIAtlases();
                _isInit = true;
            }
        }

        // PORTED_RVA: 0x48ea678
        public void ShowWindow()
        {
            _window.InitWithAtlasSprites(_spriteAtlasesValues);
            _window.Show();
        }

        // PORTED_RVA: 0x48ea798
        public void HideWindow()
        {
            _window.Hide();
        }

        // PORTED_RVA: 0x48ea7c8
        public void Release()
        {
            _window.Clear();
            foreach ((string, Sprite) item in _spriteAtlasesValues)
            {
                Object.Destroy(item.Item2);
            }
            _spriteAtlasesValues.Clear();
            _loadedSpriteAtlases.Clear();
            Resources.UnloadUnusedAssets();
        }

        // PORTED_RVA: 0x48ea9f8
        private async Task LoadUIAtlases()
        {
            AsyncOperationHandle<IList<SpriteAtlas>> handle = Addressables.LoadAssetsAsync<SpriteAtlas>(_atlasLabel, delegate(SpriteAtlas atlas)
            {
                int spriteCount = atlas.spriteCount;
                Sprite[] sprites = new Sprite[spriteCount];
                atlas.GetSprites(sprites);
                for (int i = 0; i < spriteCount; i++)
                {
                    Sprite sprite = sprites[i];
                    string name = sprite.name.Replace("(Clone)", string.Empty);
                    _spriteAtlasesValues.Add((name, sprite));
                }
                _loadedSpriteAtlases.Add(atlas.name, atlas);
            });
            await handle.Task;
            Addressables.Release(handle);
        }

        // PORTED_RVA: 0x48eaad4
        public UISpriteAtlasDemo()
        {
        }
    }
}
