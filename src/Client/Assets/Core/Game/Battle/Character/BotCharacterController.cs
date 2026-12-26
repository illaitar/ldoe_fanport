// PORTED_CLASS: Assets.Core.Game.Battle.Character.BotCharacterController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory.View;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Character
{
    public class BotCharacterController : CharacterController
    {
        private readonly List<WeaponGenerationView> _generationViews = new List<WeaponGenerationView>();
        private readonly List<SkinnedMeshRenderer> _rendererList = new List<SkinnedMeshRenderer>(1);
        private bool _weaponTaken;
        private bool _hideBackpack;
        private IBodyPartController _bodyPartController;
        private InventoryView _charactersEquipView;
        private CharacterGenerationData _currentView;
        private CharacterGenerationData? _generatedView;
        private int _bodyUpdateVersion;
        private bool _bodyUpdatePending;

        // PORTED_RVA: 0x4b93cb8
        protected override void OnInit()
        {
            base.OnInit();
            _charactersEquipView = _manager.References.InventoryViews["character_equip"];
            _bodyPartController = Model.AvatarDescription.IsSupportNPC
                ? (IBodyPartController)new SupportNpcBodyPartController(ModelView)
                : new BotBodyPartController(ModelView);
            _bodyPartController.Init();
            _rendererList.Add(CharacterContainer.MeshRenderer);
            Model.States.Activate("has_target");
            Model.States.Activate("auto");
            if (IsDead)
            {
                Undress();
            }
            else
            {
                UpdateBodyparts();
            }

            GenerateWeapon();
            foreach (TagInventoryCell cell in Model.TaggedEquip.Values)
            {
                cell.StackAdded += OnEquipChanged;
                cell.StackRemoved += OnEquipChanged;
            }

            Model.Inventories.InventoryChanged += OnInventoryChanged;
            Model.WeaponCell.StackAdded += OnWeaponStackChanged;
            Model.WeaponCell.StackRemoved += OnWeaponStackChanged;
        }

        // PORTED_RVA: 0x4b94874
        public override void Dispose()
        {
            _rendererList.Clear();
            _bodyUpdatePending = false;
            _bodyUpdateVersion++;
            if (_generatedView.HasValue)
            {
                _battleController.CharacterGenerationController.ReleaseBody(_generatedView.Value, CharacterContainer.MeshRenderer, CharacterContainer.CombineBodyMesh);
                _generatedView = null;
            }

            _currentView = default;
            Model.Inventories.InventoryChanged -= OnInventoryChanged;
            Model.WeaponCell.StackAdded -= OnWeaponStackChanged;
            Model.WeaponCell.StackRemoved -= OnWeaponStackChanged;
            foreach (TagInventoryCell cell in Model.TaggedEquip.Values)
            {
                cell.StackAdded -= OnEquipChanged;
                cell.StackRemoved -= OnEquipChanged;
            }

            base.Dispose();
        }

        // PORTED_RVA: 0x4b94d70
        private void OnWeaponStackChanged(IInventoryCell cell, IInventoryStack stack)
        {
            GenerateWeapon();
        }

        // PORTED_RVA: 0x4b94d74
        private void OnInventoryChanged(IInventories inventories)
        {
            if (IsDead)
            {
                Undress();
            }
        }

        // PORTED_RVA: 0x4b94d84
        private void OnEquipChanged(IInventoryCell cell, IInventoryStack stack)
        {
            if (!IsDead)
            {
                _bodyPartController.UpdateBodyParts();
                UpdateBodyparts();
                return;
            }

            if (cell is TagInventoryCell tagCell && tagCell.Tag != "weapon")
            {
                _bodyPartController.UpdateBodyPart(CharacterSkinsView.CellsTagToPartType[tagCell.Tag]);
                UpdateBodyparts();
            }
        }

        // PORTED_RVA: 0x4b94400
        private void Undress()
        {
            foreach (string part in _bodyPartController.GetBodyPartsNeedsToUpdate())
            {
                UndressPartItem(part);
            }

            RemoveWeapon();
            UpdateBodyparts();
        }

        // PORTED_RVA: 0x4b95528
        private void RemoveWeapon()
        {
            if (_weaponTaken || Model.WeaponCell.IsEmpty())
            {
                return;
            }

            string weaponId = Model.WeaponCell.Stack.Id;
            if (Model.Inventories.GetStacksByTag<IInventoryStack>("weapon").Any(item => item.Id == weaponId))
            {
                return;
            }

            Model.WeaponCell.Clear();
            _weaponTaken = true;
        }

        // PORTED_RVA: 0x4b947cc
        // PORTED_RVA: 0x4b95d24
        private async void GenerateWeapon()
        {
            if (!CharacterContainer.AnimatorController.IsWeaponControllerActivated)
            {
                return;
            }

            if (!(Model.WeaponStack is WeaponInventoryStack weaponStack))
            {
                return;
            }

            _generationViews.Clear();
            WeaponGenerationController weaponGeneration = _manager.GameSceneManager.CurrentScene.SceneController.WeaponGeneration;
            _generationViews.Add(CharacterContainer.AnimatorController.CurrentWeapon.WeaponContainer.WeaponGenerationView);
            List<KeyValuePair<WeaponGenerationView, bool>> views = _generationViews
                .Select(weaponGenerationView => new KeyValuePair<WeaponGenerationView, bool>(weaponGenerationView, true))
                .ToList();
            WeaponGenerationData data = new WeaponGenerationData(Model, weaponStack, "");
            await weaponGeneration.GenerateWeaponAsync(views, data, true);
        }

        // PORTED_RVA: 0x4b94fe8
        private void UndressPartItem(string itemTag)
        {
            int bodyPartIndex = _bodyPartController.GetBodyPartIndex(itemTag);
            bool hasItem = Model.Inventories.GetStacksByTag<IInventoryStack>(itemTag).Any(inventoryStack => GetBodypartViewId(inventoryStack) == bodyPartIndex);
            if (!hasItem && !IsDead)
            {
                hasItem = Model.Equip.GetStacksByTag<IInventoryStack>(itemTag).Any(inventoryStack => GetBodypartViewId(inventoryStack) == bodyPartIndex);
            }

            if (itemTag == "backpack")
            {
                _hideBackpack = !hasItem;
                return;
            }

            if (hasItem)
            {
                return;
            }

            _bodyPartController.SetPartId(itemTag, GetBodypartViewId(itemTag));
            IInventoryStack[] equipStacks = Model.Equip.GetStacksByTag<IInventoryStack>(itemTag).ToArray();
            for (int i = 0; i < equipStacks.Length; i++)
            {
                Model.Equip.RemoveStack(equipStacks[i]);
            }
        }

        // PORTED_RVA: 0x4b9595c
        public int GetBodypartViewId(IInventoryStack stack)
        {
            return _manager.References.InventoryStackViews[stack.Id].Bodypart;
        }

        // PORTED_RVA: 0x4b95870
        private int GetBodypartViewId(string partTag)
        {
            return _charactersEquipView.Cells[_bodyPartController.GetPart(partTag)].Bodypart;
        }

        // PORTED_RVA: 0x4b94728
        // PORTED_RVA: 0x4b96414
        private async void UpdateBodyparts()
        {
            CharacterGenerationData view = new CharacterGenerationData(_manager, ModelView, _hideBackpack, true, CharacterContainer.CombineBodyTexture);
            view.SetRenderTextureSize(256);
            if (_currentView.Equals(view))
            {
                return;
            }

            _currentView = view;
            if (_bodyUpdatePending)
            {
                return;
            }

            int version = ++_bodyUpdateVersion;
            if (!CharacterContainer.CombineBodyMesh || !KMBakerCacheUtility.HasData(view))
            {
                _bodyUpdatePending = true;
                try
                {
                    await AsyncExtensions.WaitForFrames(2);
                }
                finally
                {
                    if (version == _bodyUpdateVersion)
                    {
                        _bodyUpdatePending = false;
                    }
                }
            }

            if (_cancellationToken.IsCancelled || version != _bodyUpdateVersion)
            {
                return;
            }

            CharacterGenerationData targetView = _currentView;
            if (_generatedView.HasValue && _generatedView.Value.Equals(targetView))
            {
                return;
            }

            _battleController.CharacterGenerationController.GenerateBody(_rendererList, targetView, CharacterContainer.CombineBodyMesh, CharacterContainer.CombineBodyTexture, true);
            if (CharacterContainer.CombineBodyMesh && _generatedView.HasValue)
            {
                KMBakerCacheUtility.RemoveResult(_generatedView.Value);
            }

            _generatedView = targetView;
        }

        // PORTED_RVA: 0x4b95a48
        public BotCharacterController()
        {
        }
    }
}
