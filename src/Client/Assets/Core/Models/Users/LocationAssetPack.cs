// PORTED_CLASS: Assets.Core.Models.Users.LocationAssetPack
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using JetBrains.Annotations;
using UnityEngine;

namespace Assets.Core.Models.Users
{
    public sealed class LocationAssetPack : ScriptableObject, ISerializationCallbackReceiver
    {
        [Serializable]
        public struct BakedAssets
        {
            [CanBeNull]
            [SerializeField]
            private Texture2D _dataTexture;
            [SerializeField]
            private string _textureFingerprint;
            [SerializeField]
            private List<MajorMinorPoiAssetEntry> _poiEntries;
            [SerializeField]
            private List<ArtDecorEntry> _artDecorEntries;

            // PORTED_RVA: 0x5f78498
            [CanBeNull]
            public Texture2D DataTexture => _dataTexture;

            // PORTED_RVA: 0x5f784a0
            public string TextureFingerprint => _textureFingerprint;

            // PORTED_RVA: 0x5f784a8
            public List<MajorMinorPoiAssetEntry> PoiEntries => _poiEntries;

            // PORTED_RVA: 0x5f784b0
            public List<ArtDecorEntry> ArtDecorEntries => _artDecorEntries;

            // PORTED_RVA: 0x5f7837c
            public BakedAssets(Texture2D dataTexture, string textureFingerprint, List<MajorMinorPoiAssetEntry> poiEntries, List<ArtDecorEntry> artDecorEntries)
            {
                _dataTexture = dataTexture;
                _textureFingerprint = textureFingerprint;
                _poiEntries = poiEntries;
                _artDecorEntries = artDecorEntries;
            }

            // PORTED_RVA: 0x5f784b8
            public bool HasAssets()
            {
                if (_dataTexture != null)
                {
                    return true;
                }
                if (_poiEntries.Count > 0)
                {
                    return true;
                }
                return _artDecorEntries.Count > 0;
            }
        }

        public const string AssetPacksFolderPath = "Assets/Client/Models/Users/LocationGeneratorMediator";

        [SerializeField]
        private BakedAssets _loadedContent;

        private Dictionary<string, ArtDecorEntry> _artDecors;
        private Dictionary<string, MajorMinorPoiAssetEntry> _poiEntriesById;

        // PORTED_RVA: 0x5f77800
        [CanBeNull]
        public Texture2D DataTexture => _loadedContent.DataTexture;

        // PORTED_RVA: 0x5f77808
        public string TextureFingerprint => _loadedContent.TextureFingerprint;

        // PORTED_RVA: 0x5f78490
        public LocationAssetPack()
        {
        }

        // PORTED_RVA: 0x5f77810
        void ISerializationCallbackReceiver.OnBeforeSerialize()
        {
        }

        // PORTED_RVA: 0x5f77814
        void ISerializationCallbackReceiver.OnAfterDeserialize()
        {
            RebuildLookups();
        }

        // PORTED_RVA: 0x5f77818
        private void RebuildLookups()
        {
            List<ArtDecorEntry> artDecorEntries = _loadedContent.ArtDecorEntries;
            _artDecors = new Dictionary<string, ArtDecorEntry>(artDecorEntries.Count);
            foreach (ArtDecorEntry entry in artDecorEntries)
            {
                _artDecors.Add(entry.ID, entry);
            }
            List<MajorMinorPoiAssetEntry> poiEntries = _loadedContent.PoiEntries;
            _poiEntriesById = new Dictionary<string, MajorMinorPoiAssetEntry>(poiEntries.Count);
            foreach (MajorMinorPoiAssetEntry entry in poiEntries)
            {
                _poiEntriesById[entry.PoiId] = entry;
            }
        }

        // PORTED_RVA: 0x5f77b8c
        public void Bake(BakedAssets content)
        {
            if (Platform.CurrentPlaying)
            {
                return;
            }
            _loadedContent = content;
            RebuildLookups();
        }

        // PORTED_RVA: 0x5f77c20
        public ArtDecorEntry GetArtDecorEntry(string id)
        {
            return _artDecors[id];
        }

        // PORTED_RVA: 0x5f77c78
        public bool HasArtDecorEntry(string id)
        {
            return _artDecors.ContainsKey(id);
        }

        // PORTED_RVA: 0x5f77cd0
        public bool TryReplaceArtDecorEntry(ArtDecorEntry entry)
        {
            if (Platform.CurrentPlaying)
            {
                return false;
            }
            List<ArtDecorEntry> artDecorEntries = _loadedContent.ArtDecorEntries;
            for (int i = 0; i < artDecorEntries.Count; i++)
            {
                if (artDecorEntries[i].ID == entry.ID)
                {
                    artDecorEntries[i] = entry;
                    _artDecors[entry.ID] = entry;
                    return true;
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5f77e10
        [CanBeNull]
        public Texture2D GetPoiDataTexture(string poiId)
        {
            if (_poiEntriesById.TryGetValue(poiId, out MajorMinorPoiAssetEntry entry))
            {
                return entry.DataTexture;
            }
            return null;
        }

        // PORTED_RVA: 0x5f77e94
        public string GetPoiFingerprint(string poiId)
        {
            if (_poiEntriesById.TryGetValue(poiId, out MajorMinorPoiAssetEntry entry))
            {
                return entry.Fingerprint;
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x5f77f28
        public bool TryClearPoiTexture(string poiId)
        {
            if (_poiEntriesById.TryGetValue(poiId, out MajorMinorPoiAssetEntry entry))
            {
                return entry.ClearTexture();
            }
            return false;
        }

        // PORTED_RVA: 0x5f78020
        public bool HasDynamicPoiEntry(string poiId)
        {
            return _poiEntriesById.TryGetValue(poiId, out MajorMinorPoiAssetEntry entry) && !entry.IsStatic;
        }

        // PORTED_RVA: 0x5f780bc
        public bool TrySetPoiTexture(string poiId, Texture2D texture, string fingerprint)
        {
            return _poiEntriesById.TryGetValue(poiId, out MajorMinorPoiAssetEntry entry) && !entry.IsStatic && entry.SetTexture(texture, fingerprint);
        }

        // PORTED_RVA: 0x5f781dc
        public bool HasStaticPoiEntry(string poiId)
        {
            return _poiEntriesById.TryGetValue(poiId, out MajorMinorPoiAssetEntry entry) && entry.IsStatic;
        }

        // PORTED_RVA: 0x5f78268
        public bool TrySetStaticPoiKind(string poiId, bool hasTerrain)
        {
            return _poiEntriesById.TryGetValue(poiId, out MajorMinorPoiAssetEntry entry) && entry.IsStatic && entry.SetStaticKind(hasTerrain);
        }

        // PORTED_RVA: 0x5f78338
        public void SetLocationTexture(Texture2D texture, string fingerprint)
        {
            _loadedContent = new BakedAssets(texture, fingerprint, _loadedContent.PoiEntries, _loadedContent.ArtDecorEntries);
        }

        // PORTED_RVA: 0x5f783dc
        // PORTED_RVA: 0x5f7845c
        // PORTED_RVA: 0x5f7856c
        // PORTED_RVA: 0x5f78588
        // PORTED_RVA: 0x5f78790
        // PORTED_RVA: 0x5f787e0
        // PORTED_RVA: 0x5f787e8
        // PORTED_RVA: 0x5f78820
        // PORTED_RVA: 0x5f78828
        // PORTED_RVA: 0x5f788cc
        public IEnumerable<string> GetTexturedPoiIds()
        {
            foreach (MajorMinorPoiAssetEntry entry in _loadedContent.PoiEntries)
            {
                if (entry.DataTexture != null)
                {
                    yield return entry.PoiId;
                }
            }
        }
    }
}
