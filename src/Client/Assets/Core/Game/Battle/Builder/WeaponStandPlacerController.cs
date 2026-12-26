// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WeaponStandPlacerController
using System.Collections.Generic;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Builder
{
    public class WeaponStandPlacerController : ControllerBase
    {
        public Transform Transfrom;
        public Vector3 SteelarmWeaponsRotation;
        public Vector3 SteelarmPositionOffset;
        private readonly List<Renderer> renderers;
        private readonly List<WeaponGenerationView> _generationViews;
        private EquipmentController _equipment;
        private GameManager _manager;
        private bool _inited;
        private Transform _cachedTransform;
        private Vector3 _cachedPosition;
        private Quaternion _cachedRotation;
        private WeaponGenerationController _generator;
        private WeaponInventoryStack _weaponInventoryStack;

        // PORTED_RVA: 0x4c55b3c
        public bool Inited => _inited;

        // PORTED_RVA: 0x4c55b44
        public WeaponInventoryStack CurrentWeaponStack => _weaponInventoryStack;

        // PORTED_RVA: 0x4c54c04
        public void Init(GameManager manager, WeaponInventoryStack stack)
        {
            _manager = manager;
            _weaponInventoryStack = stack;
            renderers.Clear();

            var weaponItem = _manager.References.Items.Get<WeaponItemDescription>(stack.Id);
            var weaponView = _manager.References.WeaponViews[weaponItem.WeaponId];

            _equipment = _manager.CacheManager.Take<EquipmentController>(CacheType.Object, weaponView.PoolId);
            _equipment.InitCachedObject(manager);
            _generator = ((IMainSceneController)_manager.GameSceneManager.CurrentScene.SceneController).WeaponGeneration;
            _generationViews.Add(_equipment.WeaponContainer.WeaponGenerationView);
            Update3DModel();

            int layer = LayerMask.NameToLayer("ShadowCasterDynamic");
            foreach (var obj in _equipment.WeaponContainer.ChangeLayerObjects)
            {
                obj.layer = layer;
                var renderer = obj.GetComponentInChildren<Renderer>();
                if (renderer != null && !(renderer is ParticleSystemRenderer))
                {
                    renderers.Add(renderer);
                    var material = renderer.material;
                    material.EnableKeyword("NOSTENCIL");
                    material.SetOverrideTag("XRay", "Empty");
                    material.SetShaderPassEnabled("XRay", false);
                }
            }

            _cachedTransform = _equipment.WeaponContainer.Transform.parent;
            _cachedPosition = _equipment.WeaponContainer.Transform.position;
            _cachedRotation = _equipment.WeaponContainer.Transform.rotation;
            _equipment.WeaponContainer.WeaponObject.SetSafeActive(true);
            _equipment.WeaponContainer.Transform.SetParent(Transfrom, false);

            if (weaponView.IsSteelarm)
            {
                _equipment.WeaponContainer.Transform.rotation *= Quaternion.Euler(SteelarmWeaponsRotation);
                _equipment.WeaponContainer.Transform.localPosition -= SteelarmPositionOffset;
            }

            _equipment.WeaponContainer.Transform.localPosition += _equipment.WeaponContainer.WeaponStandOffsetPosition;
            _equipment.WeaponContainer.Transform.localRotation *= Quaternion.Euler(_equipment.WeaponContainer.WeaponStantOffsetRotation);
            _inited = true;
        }

        // PORTED_RVA: 0x4c55b4c
        private async void Update3DModel()
        {
            var views = new List<KeyValuePair<WeaponGenerationView, bool>>();
            foreach (var view in _generationViews)
            {
                views.Add(new KeyValuePair<WeaponGenerationView, bool>(view, true));
            }

            await _generator.GenerateWeaponAsync(views, new WeaponGenerationData(_weaponInventoryStack, ""), false);

            foreach (var sfx in _equipment.WeaponContainer.WeaponGenerationView.SfxInstances)
            {
                sfx.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x4c55bf4
        public override void Dispose()
        {
            if (!_inited)
            {
                return;
            }

            foreach (var renderer in renderers)
            {
                renderer.material.DisableKeyword("NOSTENCIL");
                renderer.material.SetOverrideTag("XRay", "ColoredOutline");
                renderer.material.SetShaderPassEnabled("XRay", !renderer.material.IsKeywordEnabled("DISABLE_XRAY"));
            }

            foreach (var sfx in _equipment.WeaponContainer.WeaponGenerationView.SfxInstances)
            {
                sfx.SetSafeActive(true);
            }

            _generationViews.Clear();
            _equipment.WeaponContainer.Transform.position = _cachedPosition;
            _equipment.WeaponContainer.Transform.rotation = _cachedRotation;
            _equipment.WeaponContainer.Transform.SetParent(_cachedTransform, false);
            _equipment.DestroyOnRelease = true;
            _equipment.Dispose();
            _equipment = null;
            _weaponInventoryStack = null;
            _inited = false;
        }

        // PORTED_RVA: 0x4c5605c
        public WeaponStandPlacerController()
        {
            SteelarmWeaponsRotation = new Vector3(0f, -90f, 0f);
            SteelarmPositionOffset = new Vector3(0f, 0f, 0.15f);
            renderers = new List<Renderer>();
            _generationViews = new List<WeaponGenerationView>();
        }
    }
}
