// PORTED_CLASS: Assets.Core.Models.Users.ArtDecorEntry
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Core.Models.Users
{
    [Serializable]
    public sealed class ArtDecorEntry
    {
        public const string AssetPackUsagesMemberName = "_assetPackUsages";
        public const string NoUsagesLabelMemberName = "NoUsagesLabel";

        [SerializeField]
        private string _id;
        [SerializeField]
        private GameObject _prefab;
        [SerializeField]
        private Vector2Int _xRotationRange;
        [SerializeField]
        private Vector2Int _yRotationRange = new Vector2Int(0, 360);
        [SerializeField]
        private Vector2Int _zRotationRange;
        [SerializeField]
        [HideInInspector]
        private bool _useZeroYPosition;

        private List<LocationAssetPack> _assetPackUsages;
        private string _validateXRotationRangeMessage;
        private string _validateYRotationRangeMessage;
        private string _validateZRotationRangeMessage;

        // PORTED_RVA: 0x5f773d4
        public string ID => _id;

        // PORTED_RVA: 0x5f773dc
        public GameObject Prefab => _prefab;

        // PORTED_RVA: 0x5f773e4
        public Vector2Int XRotationRange => _xRotationRange;

        // PORTED_RVA: 0x5f773ec
        public Vector2Int YRotationRange => _yRotationRange;

        // PORTED_RVA: 0x5f773f4
        public Vector2Int ZRotationRange => _zRotationRange;

        // PORTED_RVA: 0x5f773fc
        public bool UseZeroYPosition => _useZeroYPosition;

        // PORTED_RVA: 0x5f77404
        public IReadOnlyList<LocationAssetPack> AssetPackUsages => _assetPackUsages;

        // PORTED_RVA: 0x5f7740c
        private string NoUsagesLabel => "No usages";

        // PORTED_RVA: 0x5f77618
        private bool HasAssetPackUsages => _assetPackUsages != null && _assetPackUsages.Count > 0;

        // PORTED_RVA: 0x5f7744c
        private void ResetUseZeroYPosition()
        {
            _useZeroYPosition = false;
        }

        // PORTED_RVA: 0x5f77454
        private void SetUseZeroYPosition()
        {
            _useZeroYPosition = true;
        }

        // PORTED_RVA: 0x5f77460
        private bool ValidateXRotationRange(Vector2Int rotationRange)
        {
            bool invalid = rotationRange.x > rotationRange.y;
            _validateXRotationRangeMessage = invalid ? "[X] Min rotation cannot be greater than Max rotation range" : string.Empty;
            return !invalid;
        }

        // PORTED_RVA: 0x5f774f0
        private bool ValidateYRotationRange(Vector2Int rotationRange)
        {
            bool invalid = rotationRange.x > rotationRange.y;
            _validateYRotationRangeMessage = invalid ? "[Y] Min rotation cannot be greater than Max rotation range" : string.Empty;
            return !invalid;
        }

        // PORTED_RVA: 0x5f77580
        private bool ValidateZRotationRange(Vector2Int rotationRange)
        {
            bool invalid = rotationRange.x > rotationRange.y;
            _validateZRotationRangeMessage = invalid ? "[Z] Min rotation cannot be greater than Max rotation range" : string.Empty;
            return !invalid;
        }

        // PORTED_RVA: 0x5f77610
        public void SetAssetPackUsages(List<LocationAssetPack> usages)
        {
            _assetPackUsages = usages;
        }

        // PORTED_RVA: 0x5f7766c
        public void Validate()
        {
            _id = _id?.Trim();
            Clamp(ref _xRotationRange);
            Clamp(ref _yRotationRange);
            Clamp(ref _zRotationRange);

            static void Clamp(ref Vector2Int rotationRange)
            {
                rotationRange.x = Mathf.Clamp(rotationRange.x, 0, 360);
                rotationRange.y = Mathf.Clamp(rotationRange.y, 0, 360);
            }
        }

        // PORTED_RVA: 0x5f77740
        public ArtDecorEntry Clone()
        {
            return new ArtDecorEntry
            {
                _id = _id,
                _prefab = _prefab,
                _xRotationRange = _xRotationRange,
                _yRotationRange = _yRotationRange,
                _zRotationRange = _zRotationRange,
                _useZeroYPosition = _useZeroYPosition
            };
        }

        // PORTED_RVA: 0x5f777e8
        public ArtDecorEntry()
        {
        }
    }
}
