// PORTED_CLASS: Assets.Core.Models.Characters.Skins.CustomSkinControllers.NumbersBackpackCustomSkinController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Skins.CustomSkinControllers.Containers;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Characters.Skins.CustomSkinControllers
{
    public class NumbersBackpackCustomSkinController : BackpackCustomSkinController
    {
        private NumbersBackpackCustomSkinContainer _backPackContainer;
        private IInventories _inventories;
        private bool _countCellsInAllInventories;
        private const int BackpackInventoryParts = 1;

        // PORTED_RVA: 0x5e59dac
        public NumbersBackpackCustomSkinController()
        {
        }

        // PORTED_RVA: 0x5e59144
        protected override void OnInit()
        {
            IDictionary<string, object> customSettings = Skin.ViewDescription.CustomSettings;
            string prefabName = customSettings.GetString("prefab", string.Empty);
            BundleLoader loader = _manager.LoadManager.GetLoader(LoaderType.Other);
            GameObject prefab = loader.Get<GameObject>(prefabName);
            Vector3 positionOffset = customSettings.GetVector3("position_offset");
            Vector3 rotationOffset = customSettings.GetVector3("rotation_offset");
            float scale = Skin.ViewDescription.GetScale(_backpackCell);
            _countCellsInAllInventories = customSettings.GetBool("count_cells_in_all_inventories", false);
            _inventories = _manager.Player.Character.Inventories;

            CreateBackpack(prefab, positionOffset, rotationOffset, scale);
            CalculateEmptyCellsCount();
            Attach();
        }

        // PORTED_RVA: 0x5e5942c
        private void CreateBackpack(GameObject prefab, Vector3 positionOffset, Vector3 rotationOffset, float scale)
        {
            GameObject instance = Object.Instantiate(prefab, _character.CharacterContainer.AnimatorController.CustomBackpackTransform);
            _backPackContainer = instance.GetComponent<NumbersBackpackCustomSkinContainer>();
            _backPackContainer.Transform.localPosition += positionOffset;
            _backPackContainer.Transform.localRotation = Quaternion.Euler(rotationOffset);
            _backPackContainer.Transform.localScale = Vector3.one * scale;
        }

        // PORTED_RVA: 0x5e597a0
        private void Attach()
        {
            _inventories.StackAdded += InventoryOnChanged;
            _inventories.StackRemoved += InventoryOnChanged;
            _inventories.InventoryAdded += InventoryOnChanged;
            _inventories.InventoryRemoved += InventoryOnChanged;
        }

        // PORTED_RVA: 0x5e59a64
        private void Detach()
        {
            _inventories.StackAdded -= InventoryOnChanged;
            _inventories.StackRemoved -= InventoryOnChanged;
            _inventories.InventoryAdded -= InventoryOnChanged;
            _inventories.InventoryRemoved -= InventoryOnChanged;
        }

        // PORTED_RVA: 0x5e59d28
        private void InventoryOnChanged(IInventoryCell _, IInventoryStack __)
        {
            CalculateEmptyCellsCount();
        }

        // PORTED_RVA: 0x5e59d2c
        private void InventoryOnChanged(IInventories _, IInventory __)
        {
            CalculateEmptyCellsCount();
        }

        // PORTED_RVA: 0x5e5961c
        private void CalculateEmptyCellsCount()
        {
            int count = _countCellsInAllInventories
                ? _inventories.FreeCellsCount()
                : _inventories.FreeCellsCount(BackpackInventoryParts);
            _backPackContainer.NumberLabel.text = string.Format("{0:00}", count);
        }

        // PORTED_RVA: 0x5e59d30
        protected override void OnDispose()
        {
            Detach();
            Object.Destroy(_backPackContainer.gameObject);
        }
    }
}
