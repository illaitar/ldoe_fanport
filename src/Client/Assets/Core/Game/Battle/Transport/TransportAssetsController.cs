// PORTED_CLASS: Assets.Core.Game.Battle.Transport.TransportAssetsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport
{
    public class TransportAssetsController : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Transport.TransportAssetsContainerSo _container;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.PaintTexture> _textures;
        private readonly global::System.Collections.Generic.IDictionary<string, global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset> _cachedViews;
        private readonly global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Texture2D> _texturesDict;
        private global::Assets.Core.Manager.LoadManager _loadManager;

        // PORTED_RVA: 0x4a5515c
        public void CreateCache(global::Assets.Core.Manager.LoadManager loadManager)
        {
            foreach (string id in _container.TransportCache)
            {
                if (!_cachedViews.ContainsKey(id))
                {
                    _cachedViews[id] = loadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other).Get<global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset>(id);
                }
            }

            foreach (global::Assets.Core.Game.Battle.Transport.PaintTexture texture in _textures)
            {
                _texturesDict[texture.Id] = (global::UnityEngine.Texture2D)texture.Texture;
            }

            _loadManager = loadManager;
        }

        // PORTED_RVA: 0x4a555d8
        public global::UnityEngine.Texture2D GetTexture(string textureKey)
        {
            return _texturesDict.TryGetValue(textureKey, out global::UnityEngine.Texture2D texture) ? texture : null;
        }

        // PORTED_RVA: 0x4a556a4
        public global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset GetTransportViewAsset(string transportId)
        {
            if (_cachedViews.TryGetValue(transportId, out global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset asset))
            {
                return asset;
            }

            asset = _loadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other).Get<global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset>(transportId);
            _cachedViews[transportId] = asset;
            return asset;
        }

        // PORTED_RVA: 0x4a55818
        public void Dispose()
        {
            _cachedViews.Clear();
        }

        // PORTED_RVA: 0x4a558bc
        public TransportAssetsController()
        {
            _cachedViews = new global::Assets.Core.Models.Description.Descriptions<global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset>();
            _texturesDict = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D>();
        }
    }
}
