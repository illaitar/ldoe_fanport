// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.Weapon3DModelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Game.Dialogs.WeaponTable.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.Dialogs;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Assets.Core.Models.Weapon.Views;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public class Weapon3DModelController : ControllerBase
    {
        public Weapon3DModelContainer Container;
        protected GameManager _manager;
        protected EquipmentController _equipment;
        private WeaponInventoryStack _tempStack;
        private Vector3 _cachedPosition;
        private Quaternion _cachedRotation;
        private WeaponGenerationController _generator;
        private WeaponView _referencesWeaponView;
        private Transform _transformBase;
        private List<WeaponGenerationView> _generationViews = new List<WeaponGenerationView>();
        private string _contentViewId;

        // PORTED_RVA: 0x4db3708
        public virtual async void Init(GameManager manager, WeaponInventoryStack tempStack, string contentViewId = null)
        {
            _manager = manager;
            _tempStack = tempStack;
            _contentViewId = contentViewId;
            _generator = _manager.GameSceneManager.CurrentScene.SceneController.WeaponGeneration;
            WeaponItemDescription weaponItemDescription = _manager.References.Items.Get<WeaponItemDescription>(_tempStack.Id);
            _referencesWeaponView = _manager.References.WeaponViews[weaponItemDescription.WeaponId];

            Container.WeaponPlacer.localScale = Vector3.one * _referencesWeaponView.UiScale;
            Container.WeaponPlacer.gameObject.SetActive(false);

            SetEquipmentController(_referencesWeaponView.PoolId);

            _generationViews.Clear();
            _generationViews.Add(_equipment.WeaponContainer.WeaponGenerationView);

            _equipment.CachedTransform.SetParent(Container.WeaponPlacer, false);
            int targetLayer = Container.WeaponPlacer.gameObject.layer;
            foreach (GameObject go in _equipment.WeaponContainer.ChangeLayerObjects)
            {
                go.layer = targetLayer;
            }

            _equipment.CachedTransform.localRotation = Quaternion.identity;
            _equipment.CachedTransform.localPosition = Vector3.zero;

            _transformBase = _equipment.WeaponContainer.RootTransform;
            _cachedPosition = _transformBase.localPosition;
            _transformBase.localPosition = Vector3.zero;
            _cachedRotation = _transformBase.localRotation;
            _transformBase.localRotation = Quaternion.identity;

            await Update3DModel();

            RotationLimits? rotationLimits = GetRotationClampParams();
            Container.PlacerRatator.Init(_manager.ModelView.CameraModelView, rotationLimits);
            Container.PlacerRatator.SetRotation(Quaternion.Euler(0f, _referencesWeaponView.UiRotation.y, _referencesWeaponView.UiRotation.z));
            _equipment.CachedTransform.localRotation = Quaternion.Euler(_referencesWeaponView.UiRotation.x, 0f, 0f);
            _equipment.CachedTransform.localPosition += _referencesWeaponView.UiOffset;
            _equipment.CachedGo.SetActive(true);
            _equipment.WeaponContainer.WeaponObject.SetSafeActive(true);
            Container.WeaponPlacer.gameObject.SetActive(true);
            if (Container.ModelRenderer != null)
            {
                Container.ModelRenderer.StartRender(false, null);
            }

            CallInited();
        }

        // PORTED_RVA: 0x4db37fc
        private RotationLimits? GetRotationClampParams()
        {
            if (!string.IsNullOrEmpty(_contentViewId))
            {
                DialogDescription dialogDescription = _manager.References.Dialogs[_contentViewId];
                IDictionary<string, object> data = dialogDescription.Params;
                if (data.ContainsKey("rotation_limits"))
                {
                    IDictionary<string, object> node = data.GetNode("rotation_limits");
                    return new RotationLimits
                    {
                        XRotation = node.GetVector2("x_rotation_limits"),
                        YRotation = node.GetVector2("y_rotation_limits")
                    };
                }
            }

            return null;
        }

        // PORTED_RVA: 0x4db39e8
        protected virtual void SetEquipmentController(string poolId)
        {
            _equipment = _manager.CacheManager.Take<EquipmentController>(CacheType.Object, poolId);
            _equipment.InitCachedObject(_manager);
            _equipment.Prepare();
        }

        // PORTED_RVA: 0x4db3a8c
        public async IAwaiter<Unit> Update3DModel()
        {
            List<KeyValuePair<WeaponGenerationView, bool>> views = new List<KeyValuePair<WeaponGenerationView, bool>>();
            foreach (WeaponGenerationView view in _generationViews)
            {
                views.Add(new KeyValuePair<WeaponGenerationView, bool>(view, true));
            }

            await _generator.GenerateWeaponAsync(views, new WeaponGenerationData(_tempStack, _referencesWeaponView.UiMaterialAddressablePath), false);
            CalculateBoundsAndMovePosition();
            return Unit.unit;
        }

        // PORTED_RVA: 0x4db3b54
        private void CalculateBoundsAndMovePosition()
        {
            if (_transformBase == null || _equipment == null)
            {
                return;
            }

            MeshFilter[] meshFilters = _equipment.GetComponentsInChildren<MeshFilter>(true);
            SkinnedMeshRenderer[] skinnedRenderers = _equipment.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            if (meshFilters.Length == 0 && skinnedRenderers.Length == 0)
            {
                return;
            }

            Bounds bounds = default;
            if (meshFilters.Length != 0 && meshFilters[0].sharedMesh != null)
            {
                bounds = meshFilters[0].sharedMesh.bounds;
            }

            for (int i = 1; i < meshFilters.Length; i++)
            {
                if (meshFilters[i].sharedMesh != null)
                {
                    bounds.Encapsulate(meshFilters[i].sharedMesh.bounds);
                }
            }

            for (int i = 0; i < skinnedRenderers.Length; i++)
            {
                Bounds localBounds = skinnedRenderers[i].localBounds;
                bounds.Encapsulate(new Bounds(localBounds.center * 0.5f, localBounds.size));
            }

            _transformBase.localPosition = -bounds.center;
        }

        // PORTED_RVA: 0x4db3fb4
        public override void Dispose()
        {
            Container.PlacerRatator.Dispose();
            if (Container.ModelRenderer != null)
            {
                Container.ModelRenderer.InterruptRender();
            }

            _generationViews.Clear();
            if (_equipment != null)
            {
                _equipment.CachedTransform.localRotation = Quaternion.identity;
                _equipment.CachedTransform.localPosition = Vector3.zero;
                _transformBase.localPosition = _cachedPosition;
                _transformBase.localRotation = _cachedRotation;
                _equipment.Dispose();
                _equipment = null;
            }

            CallDisposed();
        }

        // PORTED_RVA: 0x4db41dc
        public Weapon3DModelController()
        {
        }
    }
}
