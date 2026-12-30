// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.HidingObjectsController
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Sync.Views.Battle;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public class HidingObjectsController
    {
        private readonly global::Assets.Core.Sync.Views.Battle.BushesShaker _bushesShaker = new BushesShaker();
        private bool _inited;
        private global::Assets.Core.Models.Users.LocationModel _location;
        private global::Assets.Core.Models.Users.HidingObjects _hidingObjects;
        private global::System.ValueTuple<int, int>[] _hashes;
        private global::UnityEngine.Vector2 _locationSize;
        private global::UnityEngine.RenderTexture _renderTexture;
        private global::UnityEngine.Color _grassMultiplyColor = new Color(0.3f, 0.5f, 0.5f, 1f);
        private global::System.Collections.Generic.List<global::UnityEngine.Material> _materials = new List<Material>();
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Models.Characters.CharacterModel> _characters = new List<CharacterModel>();
        private global::UnityEngine.Material _stepMaterial;
        private int _bushesShakersCountMax;
        private float _bushesShakingRadiusSqr;
        private bool _materialsBound;
        private float _lastUpdateTime = -10f;
        private float _lastMotionTime = 0f;
        private int _lastPositionsHash;
        private const float UpdateIntervalSeconds = 0.05f;
        private const float IdleSettleSeconds = 1.5f;

        // PORTED_RVA: 0x4b20c4c
        public HidingObjectsController()
        {
        }

        // PORTED_RVA: 0x4b206ec
        public void Init(global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Manager.LoadManager loadManager, global::Assets.Core.Models.Location.LocationViewDescription locationViewDescription)
        {
            if (_inited)
            {
                return;
            }
            _location = location;
            _inited = true;
            _hidingObjects = location.HidingObjects;
            _locationSize = _location.Description.GetLocationSizeWithBorders();
            _renderTexture = _bushesShaker.GenerateRenderTexture(_locationSize);
            BundleLoader loader = loadManager.GetLoader(LoaderType.Other);
            _stepMaterial = loader.GetLoadedOrGet<Material>("material_SyncGrassBlitSingle");
            foreach (string materialId in _location.Description.HidingObjectsSettings.Materials)
            {
                _materials.Add(loader.GetLoadedOrGet<Material>(materialId));
            }
            _bushesShakersCountMax = locationViewDescription.HidingObjectsSettings.BushesShakingEnemyCountMax;
            float radius = locationViewDescription.HidingObjectsSettings.BushesShakingRadius;
            _bushesShakingRadiusSqr = radius * radius;
            _hashes = _bushesShaker.GenerateHashes(_bushesShakersCountMax);
            _materialsBound = false;
            _lastUpdateTime = -10f;
            _lastMotionTime = Time.unscaledTime;
            _lastPositionsHash = 0;
        }

        // PORTED_RVA: 0x4b209f4
        private void SwingBushes()
        {
            if (_materials.Count == 0)
            {
                return;
            }
            float now = Time.unscaledTime;
            if (_materialsBound && (now - _lastUpdateTime) < UpdateIntervalSeconds)
            {
                return;
            }
            _lastUpdateTime = now;

            _hidingObjects.GetCharactersCollection(_bushesShakersCountMax, _bushesShakingRadiusSqr, _characters);
            int hash = _characters.Count;
            for (int i = 0; i < _characters.Count; i++)
            {
                Vector3 pos = _characters[i].Position;
                hash = (hash * 397) ^ Mathf.RoundToInt(pos.x * 20f);
                hash = (hash * 397) ^ Mathf.RoundToInt(pos.z * 20f);
            }
            if (hash != _lastPositionsHash || !_materialsBound)
            {
                _lastPositionsHash = hash;
                _lastMotionTime = now;
            }
            else if ((now - _lastMotionTime) > IdleSettleSeconds)
            {
                return;
            }

            _bushesShaker.UpdateStepTextureSinglePlayer(_characters, _hashes, _locationSize, ref _renderTexture, ref _stepMaterial);
            if (!_materialsBound)
            {
                for (int i = 0; i < _materials.Count; i++)
                {
                    _bushesShaker.BindGrassMaterial(_materials[i], _renderTexture, _locationSize, ref _grassMultiplyColor);
                }
                _materialsBound = true;
            }
        }

        // PORTED_RVA: 0x4b20afc
        public void Update()
        {
            if (_inited)
            {
                SwingBushes();
            }
        }

        // PORTED_RVA: 0x4b20b0c
        public void Dispose()
        {
            if (!_inited)
            {
                return;
            }
            _inited = false;
            if (_renderTexture != null)
            {
                Object.Destroy(_renderTexture);
                _renderTexture = null;
            }
            _hidingObjects.Dispose();
            _characters.Clear();
            _materials.Clear();
        }
    }
}
