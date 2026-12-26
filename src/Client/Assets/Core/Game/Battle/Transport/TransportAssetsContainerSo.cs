// PORTED_CLASS: Assets.Core.Game.Battle.Transport.TransportAssetsContainerSo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport
{
    [global::UnityEngine.CreateAssetMenuAttribute(fileName = "TransportGenerationContainer", menuName = "TransportGenerationContainer/Create New", order = 9998)]
    public class TransportAssetsContainerSo : global::UnityEngine.ScriptableObject, global::UnityEngine.ISerializationCallbackReceiver
    {
        public string Path;
        public global::System.Collections.Generic.List<string> TransportCache;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Transport.PaintTexture> _textures;
        private readonly global::System.Collections.Generic.IDictionary<string, global::UnityEngine.Texture2D> _texturesDict;

        // PORTED_RVA: 0x4a54c7c
        public void OnBeforeSerialize()
        {
        }

        // PORTED_RVA: 0x4a54c80
        public void OnAfterDeserialize()
        {
            CreateCache();
        }

        // PORTED_RVA: 0x4a54c84
        private void CreateCache()
        {
            foreach (global::Assets.Core.Game.Battle.Transport.PaintTexture texture in _textures)
            {
                _texturesDict[texture.Id] = (global::UnityEngine.Texture2D)texture.Texture;
            }
        }

        // PORTED_RVA: 0x4a54e94
        public global::UnityEngine.Texture2D GetTexture(string textureKey)
        {
            if (_texturesDict.Count == 0)
            {
                CreateCache();
            }

            return _texturesDict.TryGetValue(textureKey, out global::UnityEngine.Texture2D texture) ? texture : null;
        }

        // PORTED_RVA: 0x4a54fe0
        public global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset GetTransportViewAsset(global::Assets.Core.Manager.LoadManager loadManager, string transportId)
        {
            return loadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Shop).Get<global::Assets.Core.Game.Battle.Transport.Motorcycle.TransportGenerationBikeAsset>(transportId);
        }

        // PORTED_RVA: 0x4a55048
        public void ReleaseTransportViewAsset(global::Assets.Core.Manager.LoadManager loadManager, string transportId)
        {
            loadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Shop).ReleaseAsset(transportId, false);
        }

        // PORTED_RVA: 0x4a55080
        public TransportAssetsContainerSo()
        {
            TransportCache = new global::System.Collections.Generic.List<string>();
            _texturesDict = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture2D>();
        }
    }
}
