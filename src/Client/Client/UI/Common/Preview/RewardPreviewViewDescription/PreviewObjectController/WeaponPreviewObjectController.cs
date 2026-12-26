// PORTED_CLASS: Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController.WeaponPreviewObjectController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Game.Start.SingleSyncSwitchScreen;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Assets.Core.Models.Weapon.Views;
using Extensions;
using UnityEngine;

namespace Client.UI.Common.Preview.RewardPreviewViewDescription.PreviewObjectController
{
    public class WeaponPreviewObjectController : BaseCoreController, IPreviewObjectController, global::Common.ReactCore.IController
    {
        private readonly GameManager _manager;
        private readonly string _stack;
        private readonly Transform _root;
        private readonly WeaponView _referencesWeaponView;
        private readonly WeaponInventoryStack _weaponStack;
        private EquipmentController _weaponEquipmentController;
        private Quaternion _cachedWeaponRotation;
        private Vector3 _cachedWeaponPosition;
        private Transform _cachedTransform;

        // PORTED_RVA: 0x4a1c410
        public float PreviewScale => _referencesWeaponView.UiScale;

        // PORTED_RVA: 0x4a1a77c
        public WeaponPreviewObjectController(GameManager manager, string stack, Transform root)
        {
            _manager = manager;
            _stack = stack;
            _root = root;
            InventoryStackDescription stackDescription = _manager.References.InventoryStacks[_stack];
            _weaponStack = (WeaponInventoryStack)FactoryManager.Instance.Build<IInventoryStack>(
                stackDescription.Type,
                stackDescription.Id,
                stackDescription,
                EmptyRaw.Instance);
            WeaponItemDescription weaponItem = _manager.References.Items.Get<WeaponItemDescription>(_weaponStack.Id);
            _referencesWeaponView = _manager.References.WeaponViews[weaponItem.WeaponId];
        }

        // PORTED_RVA: 0x4a1c428
        protected override async void OnActivate()
        {
            (EquipmentController equipment, Vector3 pos, Quaternion rot, Transform parent) =
                await PreviewHelper.GetWeaponPreview(_manager, _weaponStack, _referencesWeaponView, _root);
            _weaponEquipmentController = equipment;
            _cachedTransform = parent;
            _cachedWeaponPosition = pos;
            _cachedWeaponRotation = rot;
            _weaponEquipmentController.WeaponContainer.Transform.localRotation = Quaternion.Euler(_referencesWeaponView.UiRotation);
            _weaponEquipmentController.WeaponContainer.Transform.localPosition = _referencesWeaponView.UiOffset;
            _weaponEquipmentController.CachedGo.SetSafeActive(true);
            _weaponEquipmentController.WeaponContainer.WeaponObject.SetSafeActive(true);
        }

        // PORTED_RVA: 0x4a1c4d0
        protected override void OnDeactivate()
        {
            _weaponEquipmentController.WeaponContainer.Transform.SetParent(_cachedTransform, false);
            _weaponEquipmentController.CachedTransform.localRotation = Quaternion.identity;
            _weaponEquipmentController.CachedTransform.localPosition = Vector3.zero;
            _weaponEquipmentController.WeaponContainer.Transform.localPosition = _cachedWeaponPosition;
            _weaponEquipmentController.WeaponContainer.Transform.localRotation = _cachedWeaponRotation;
            _weaponEquipmentController.Dispose();
            _weaponEquipmentController = null;
        }
    }
}
