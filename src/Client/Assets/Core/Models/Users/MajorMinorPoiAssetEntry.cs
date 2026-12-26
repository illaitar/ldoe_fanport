// PORTED_CLASS: Assets.Core.Models.Users.MajorMinorPoiAssetEntry
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using UnityEngine;

namespace Assets.Core.Models.Users
{
    [Serializable]
    public sealed class MajorMinorPoiAssetEntry
    {
        public enum PoiAssetKind
        {
            Dynamic = 0,
            StaticInlined = 1,
            StaticNoTerrain = 2,
        }

        [SerializeField]
        private string _poiId;
        [SerializeField]
        private Texture2D _dataTexture;
        [SerializeField]
        [HideInInspector]
        private string _fingerprint;
        [SerializeField]
        [HideInInspector]
        private PoiAssetKind _kind;

        // PORTED_RVA: 0x5f7f5a8
        public string PoiId => _poiId;

        // PORTED_RVA: 0x5f7f5b0
        public Texture2D DataTexture => _dataTexture;

        // PORTED_RVA: 0x5f7f5b8
        public string Fingerprint => _fingerprint;

        // PORTED_RVA: 0x5f780ac
        public bool IsStatic => _kind != PoiAssetKind.Dynamic;

        // PORTED_RVA: 0x5f7f5c0
        public static MajorMinorPoiAssetEntry CreateDynamic(string poiId, Texture2D dataTexture, string fingerprint)
        {
            return new MajorMinorPoiAssetEntry
            {
                _poiId = poiId,
                _dataTexture = dataTexture,
                _fingerprint = fingerprint,
                _kind = PoiAssetKind.Dynamic
            };
        }

        // PORTED_RVA: 0x5f7f66c
        public static MajorMinorPoiAssetEntry CreateStatic(string poiId, bool hasTerrain)
        {
            return new MajorMinorPoiAssetEntry
            {
                _poiId = poiId,
                _dataTexture = null,
                _fingerprint = string.Empty,
                _kind = hasTerrain ? PoiAssetKind.StaticInlined : PoiAssetKind.StaticNoTerrain
            };
        }

        // PORTED_RVA: 0x5f78310
        public bool SetStaticKind(bool hasTerrain)
        {
            PoiAssetKind kind = hasTerrain ? PoiAssetKind.StaticInlined : PoiAssetKind.StaticNoTerrain;
            if (_kind == kind)
            {
                return false;
            }
            _kind = kind;
            return true;
        }

        // PORTED_RVA: 0x5f77fb0
        public bool ClearTexture()
        {
            if (_dataTexture == null && string.IsNullOrEmpty(_fingerprint))
            {
                return false;
            }
            _dataTexture = null;
            _fingerprint = string.Empty;
            return true;
        }

        // PORTED_RVA: 0x5f78164
        public bool SetTexture(Texture2D texture, string fingerprint)
        {
            if (_dataTexture == texture && _fingerprint == fingerprint)
            {
                return false;
            }
            _dataTexture = texture;
            _fingerprint = fingerprint;
            return true;
        }

        // PORTED_RVA: 0x5f7f728
        private Texture2D DrawDataTexture(Texture2D value, GUIContent label)
        {
            return label != null ? value : value;
        }

        // PORTED_RVA: 0x5f7f664
        public MajorMinorPoiAssetEntry()
        {
        }
    }
}
