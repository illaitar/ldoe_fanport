// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingStackObjectController
using System.Collections.Generic;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers;
using Assets.Core.Manager;
using Assets.Core.Models.Items;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Client.Models.References;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects
{
    public class LyingStackObjectController : LyingObjectController
    {
        private InventoryStackProperty _inventoryStackProperty;
        private EquipmentController _equipment;
        private Vector3Property _position;
        private Vector3Property _rotation;
        private readonly GameManager _manager;

        // PORTED_RVA: 0x4ae80dc
        public LyingStackObjectController(LyingObjectContainer container, LyingObjectModel locationObject, BattleContext context, IViewContext viewContext)
            : base(container, locationObject, context, viewContext)
        {
            _manager = null;
        }

        // PORTED_RVA: 0x4ae80fc
        protected override void OnInit()
        {
            base.OnInit();
            _inventoryStackProperty = _locationObject.GetProperty<InventoryStackProperty>("stack");
            _inventoryStackProperty.Changed += InventoryStackPropertyOnChanged;
            _position = _locationObject.GetProperty<Vector3Property>("position");
            _position.Changed += OnPositionChanged;
            _rotation = _locationObject.GetProperty<Vector3Property>("rotation");
            _rotation.Changed += OnRotationChanged;
        }

        // PORTED_RVA: 0x4ae844c
        private void OnRotationChanged(IProperty property)
        {
            LyingContainer.RootTransform.rotation = Quaternion.Euler(_rotation.Value);
        }

        // PORTED_RVA: 0x4ae84c8
        private void OnPositionChanged(IProperty property)
        {
            LyingContainer.RootTransform.position = _position.Value;
        }

        // PORTED_RVA: 0x4ae8504
        private async void InventoryStackPropertyOnChanged(IProperty property)
        {
            if (_inventoryStackProperty.Value == null)
            {
                DisposeEquipment();
                return;
            }

            WeaponGenerationController weaponGeneration = _manager.GameSceneManager.CurrentScene.SceneController.WeaponGeneration;
            WeaponItemDescription itemDescription = References.Instance.Items.Get<WeaponItemDescription>(_inventoryStackProperty.Value.Id);
            string poolId = References.Instance.WeaponViews[itemDescription.WeaponId].PoolId;
            _equipment = _manager.CacheManager.Take<EquipmentController>(CacheType.Object, poolId);
            _equipment.InitCachedObject(_manager);
            _equipment.SetToLocationDecorationView();

            List<WeaponGenerationView> generationViews = new List<WeaponGenerationView>();
            generationViews.Add(_equipment.WeaponContainer.WeaponGenerationView);

            List<KeyValuePair<WeaponGenerationView, bool>> viewPairs = new List<KeyValuePair<WeaponGenerationView, bool>>();
            foreach (WeaponGenerationView view in generationViews)
            {
                viewPairs.Add(new KeyValuePair<WeaponGenerationView, bool>(view, true));
            }

            WeaponGenerationData data = new WeaponGenerationData((WeaponInventoryStack)_inventoryStackProperty.Value);
            await weaponGeneration.GenerateWeaponAsync(viewPairs, data, false);

            int layer = LayerMask.NameToLayer("ShadowCasterDynamic");
            foreach (GameObject go in _equipment.WeaponContainer.ChangeLayerObjects)
            {
                go.layer = layer;
            }

            _equipment.CachedTransform.SetParent(LyingContainer.RootTransform, false);
            _equipment.WeaponContainer.WeaponObject.SetSafeActive(true);
        }

        // PORTED_RVA: 0x4ae85ac
        private void DisposeEquipment()
        {
            if (_equipment != null)
            {
                _equipment.Dispose();
                _equipment = null;
            }
        }

        // PORTED_RVA: 0x4ae8644
        protected override void OnDispose()
        {
            if (_inventoryStackProperty != null)
            {
                _inventoryStackProperty.Changed -= InventoryStackPropertyOnChanged;
            }

            if (_position != null)
            {
                _position.Changed -= OnPositionChanged;
            }

            if (_rotation != null)
            {
                _rotation.Changed -= OnRotationChanged;
            }

            DisposeEquipment();
            base.OnDispose();
        }
    }
}
