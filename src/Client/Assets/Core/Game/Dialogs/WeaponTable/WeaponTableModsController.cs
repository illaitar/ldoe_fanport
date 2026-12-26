// PORTED_CLASS: Assets.Core.Game.Dialogs.WeaponTable.WeaponTableModsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.OverlayDialogs;
using Assets.Core.Game.Dialogs.WeaponTable.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.Dialogs;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Assets.Core.Models.Weapon.Views;
using Assets.Core.Models.WeaponModules;
using Assets.Core.Models.WeaponSlots;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.WeaponTable
{
    public class WeaponTableModsController : ControllerBase
    {
        [SerializeField]
        private WeaponTableModsContainer _container;

        private GameManager _manager;
        private WeaponInventoryStack _stack;
        private WeaponInventoryStack _tempStack;
        private (string slotId, string[] sortedModules) _currentSlot;
        private string _contentViewId;
        private WeaponView _weaponView;
        private WeaponModPresetsModel _weaponModPresets;
        private HashSet<string> _filterData;
        private HashSet<string> _stackTags;

        // PORTED_RVA: 0x4db60d4
        public void Init(GameManager manager, WeaponInventoryStack stack, WeaponModPresetsModel weaponModPresets, HashSet<string> filterData, HashSet<string> stackTags, string contentViewId)
        {
            _stack = stack;
            _manager = manager;
            _weaponModPresets = weaponModPresets;
            _contentViewId = contentViewId;
            _filterData = filterData;
            _stackTags = stackTags;
            _tempStack = (WeaponInventoryStack)_stack.Clone();
            _currentSlot = (string.Empty, Array.Empty<string>());
            WeaponItemDescription itemDescription = _manager.References.Items.Get<WeaponItemDescription>(_stack.Id);
            _weaponView = _manager.References.WeaponViews[itemDescription.WeaponId];
            _container.Weapon3DModel.Init(_manager, _tempStack, _contentViewId);
            _container.ModeSlots.AddOnSelectSlot(OnSelectSlot);
            _container.ModeSlots.Init(_manager, _tempStack);
            _container.ModeSlots.SelectFirst();
            _container.WeaponStats.Init(_manager, _stack, _tempStack);
            _container.Notify.Init(_manager, _contentViewId);
            _container.ApplyPresetButton.interactable = _weaponModPresets.HasPreset(stack);
            _manager.Player.AddStateTrigger(_container.UiId);
            Attach();
        }

        // PORTED_RVA: 0x4db9e40
        private void Attach()
        {
            _container.ApplyButton.onClick.AddListener(OnApplyButtonClick);
            _container.ApplyPresetButton.onClick.AddListener(ApplyPresetClickHandler);
            _container.SavePresetButton.onClick.AddListener(SavePreset);
            _container.ApplyPresetToInventoryButton.onClick.AddListener(ApplyToInventory);
        }

        // PORTED_RVA: 0x4db9fe8
        public override void Dispose()
        {
            if (_manager != null)
            {
                _manager.Player.RemoveStateTrigger(_container.UiId);
            }

            Detach();
            _container.ModeSlots.Dispose();
            _container.ModeItems.Dispose();
            _container.WeaponStats.Dispose();
            _container.Weapon3DModel.Dispose();
            _container.Notify.Dispose();
        }

        // PORTED_RVA: 0x4dba114
        private void Detach()
        {
            _container.ApplyButton.onClick.RemoveListener(OnApplyButtonClick);
            _container.ApplyPresetButton.onClick.RemoveListener(ApplyPresetClickHandler);
            _container.SavePresetButton.onClick.RemoveListener(SavePreset);
            _container.ApplyPresetToInventoryButton.onClick.RemoveListener(ApplyToInventory);
        }

        // PORTED_RVA: 0x4dba2bc
        private ModeCheckResult CheckAvailable(string moduleId)
        {
            WeaponModuleDescription description = _manager.References.WeaponModules[moduleId];
            return description.Requirement.Check(_manager.Player) ? ModeCheckResult.Available : ModeCheckResult.Locked;
        }

        // PORTED_RVA: 0x4dba3d0
        private bool CheckAvailableModules()
        {
            foreach (KeyValuePair<string, WeaponSlot> slot in _tempStack.Slots)
            {
                if (slot.Value.CurrentModule.Id != _stack.GetSlot(slot.Key).CurrentModule.Id &&
                    !_stack.CheckSetModule(_manager.Player, slot.Key, slot.Value.CurrentModule.Id))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x4dba7a4
        private async void ApplyToInventory()
        {
            _manager.SoundManager.PlaySound(_weaponView.IsSteelarm ? "sounds/interface/modify_melee_upgrade" : "sounds/interface/weapon_modify_upgrade");
            WeaponInventoryStack[] allStacks = _manager.Player.Character.Inventories.Stacks
                .Concat(_manager.Player.Character.Equip.Stacks)
                .OfType<WeaponInventoryStack>()
                .Where(stack => _stackTags.Count == 0 || stack.Description.Tags.ContainsAny(_stackTags))
                .Where(weaponStack => _filterData.Count == 0 || _filterData.Contains(weaponStack.GetDescription().Id))
                .ToArray();

            if (allStacks.Any(stack => _weaponModPresets.HasPreset(stack) && !_weaponModPresets.CheckWarningsForSetModules(_manager.Player, stack)))
            {
                Awaiter<bool> awaiter = new Awaiter<bool>();
                AskPlayerConfirmation(awaiter.Complete);
                if (!await awaiter)
                {
                    return;
                }
            }

            ApplyPreset(_tempStack);
            await TryToApplyModes(_tempStack, _tempStack);

            for (int i = 0; i < allStacks.Length; i++)
            {
                WeaponInventoryStack weaponStack = allStacks[i];
                if (_manager.References.WeaponModuleView.Weapons.Contains(weaponStack.Id))
                {
                    ApplySavedPresetToStackToInventory(weaponStack);
                }
            }

            UpdateView();
            _container.Notify.ShowNotify(ModeCheckResult.PresetApplyToAll);
            SendAnalytics("preset", "load_inventory");
        }

        // PORTED_RVA: 0x4dba848
        private void ApplySavedPresetToStackToInventory(WeaponInventoryStack stack)
        {
            WeaponInventoryStack otherStack = _weaponModPresets.ApplyPreset((WeaponInventoryStack)stack.Clone());
            _ = ApplyModes(stack, otherStack);
        }

        // PORTED_RVA: 0x4dbaa10
        private async void ApplyPresetClickHandler()
        {
            _manager.SoundManager.PlaySound(_weaponView.IsSteelarm ? "sounds/interface/modify_melee_upgrade" : "sounds/interface/weapon_modify_upgrade");
            _container.Notify.ShowNotify(ModeCheckResult.PresetApply);
            _tempStack = ApplyPreset(_tempStack);
            await TryToApplyModes(_stack, _tempStack);
            UpdateView();
            SendAnalytics("preset", "load");
        }

        // PORTED_RVA: 0x4dbaab8
        private void SendAnalytics(string action, string label, string subLabel = "")
        {
            DialogDescription dialogDescription = _manager.References.Dialogs[_contentViewId];
            string category = dialogDescription.Params.GetString("analytics_category", string.Empty);
            _manager.AnalyticsManager.CustomTrack(true, true, category, action, label, 1, subLabel);
        }

        // PORTED_RVA: 0x4dbabb4
        private WeaponInventoryStack ApplyPreset(WeaponInventoryStack stack)
        {
            WeaponInventoryStack result = _weaponModPresets.ApplyPreset(stack);
            OnSelectSlot(_currentSlot.slotId);
            return result;
        }

        // PORTED_RVA: 0x4dbabf4
        private void OnSelectSlot(string slotId)
        {
            if (slotId != _currentSlot.slotId)
            {
                DeselectUnavailableModule(_currentSlot.slotId);
                WeaponSlotDescription slotDescription = _manager.References.WeaponSlots[slotId];
                string[] sortedModules = slotDescription.Modules
                    .OrderBy(moduleId => GetModulesSortOrder(slotId, moduleId))
                    .ToArray();
                _currentSlot = (slotId, sortedModules);
            }

            InitModsForSlot(_currentSlot);
            _container.ModeItems.SelectFirst(slotId);
        }

        // PORTED_RVA: 0x4dbade4
        private void SavePreset()
        {
            _weaponModPresets.SavePreset(_tempStack, _manager);
            _container.Notify.ShowNotify(ModeCheckResult.PresetSave);
            _container.ApplyPresetButton.interactable = true;
            OnSelectSlot(_currentSlot.slotId);
            SendAnalytics("preset", "save");
        }

        // PORTED_RVA: 0x4dbb020
        private async void OnApplyButtonClick()
        {
            _manager.SoundManager.PlaySound(_weaponView.IsSteelarm ? "sounds/interface/modify_melee_upgrade" : "sounds/interface/weapon_modify_upgrade");
            await TryToApplyModes(_stack, _tempStack);
        }

        // PORTED_RVA: 0x4dbb0c8
        private async IAwaiter<Unit> TryToApplyModes(WeaponInventoryStack stack, WeaponInventoryStack stackToCheck)
        {
            if (CheckWarningsForSetModules(stack, stackToCheck))
            {
                await ApplyModes(stack, stackToCheck);
                UpdateView();
            }
            else
            {
                AskPlayerConfirmation(ApplyModesToCurrentStack);
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x4dbb1c4
        private void AskPlayerConfirmation(Action<bool> onConfirmCallback)
        {
            DialogDescription dialogDescription = _manager.References.Dialogs[_contentViewId];
            YesNoDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<YesNoDialog>("yes_no");
            string caption = dialogDescription.Params.GetString("rewrite_dialog_caption", string.Empty);
            string description = dialogDescription.Params.GetString("rewrite_dialog_description", string.Empty);
            string confirm = dialogDescription.Params.GetString("rewrite_dialog_confirm", string.Empty);
            dialog.Setup(caption, description, confirm, true);
            dialog.AddOnConfirm(onConfirmCallback);
            dialog.Show();
        }

        // PORTED_RVA: 0x4dbb378
        private bool CheckWarningsForSetModules(WeaponInventoryStack stack, WeaponInventoryStack tempStack)
        {
            foreach (KeyValuePair<string, WeaponSlot> slot in stack.Slots)
            {
                if (slot.Value.CurrentModule.Id != tempStack.GetSlot(slot.Key).CurrentModule.Id &&
                    !stack.CheckSetModule(_manager.Player, slot.Key, slot.Value.CurrentModule.Id))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x4dbb73c
        private bool CheckModulesRequirements()
        {
            foreach (KeyValuePair<string, WeaponSlot> slot in _tempStack.Slots)
            {
                if (!_stack.CheckSetModule(_manager.Player, slot.Key, slot.Value.CurrentModule.Id))
                {
                    return false;
                }
            }

            return true;
        }

        // PORTED_RVA: 0x4dbba88
        private void RefreshUnavailableNotify()
        {
            int slotIndex = 0;
            foreach (KeyValuePair<string, WeaponSlot> slotPair in _tempStack.Slots)
            {
                WeaponSlotDescription slotDescription = _manager.References.WeaponSlots[slotPair.Key];
                string currentModuleId = _stack.GetSlot(slotPair.Key).CurrentModule.Id;
                bool hasNew = false;
                foreach (string moduleId in slotDescription.Modules)
                {
                    if (moduleId != currentModuleId &&
                        CheckAvailable(moduleId) == ModeCheckResult.Available &&
                        WeaponInventoryStack.IsNewModule(moduleId))
                    {
                        hasNew = true;
                        break;
                    }
                }

                _container.ModeSlots.SetSlotAvailability(slotIndex, hasNew);
                slotIndex++;
            }
        }

        // PORTED_RVA: 0x4dbc0ec
        private async void ApplyModesToCurrentStack(bool result)
        {
            if (result)
            {
                await ApplyModes(_stack, _tempStack);
                UpdateView();
                OnSelectSlot(_currentSlot.slotId);
            }
        }

        // PORTED_RVA: 0x4dba914
        private async IAwaiter<Unit> ApplyModes(WeaponInventoryStack stack, WeaponInventoryStack otherStack)
        {
            WeaponInventoryStack equippedWeapon = (WeaponInventoryStack)_manager.Player.Character.WeaponStack;
            bool isCurrentWeapon = equippedWeapon == stack;
            if (isCurrentWeapon)
            {
                equippedWeapon.UnEquip(_manager.Player.Character);
            }

            Dictionary<string, string> modules = new Dictionary<string, string>();
            foreach (KeyValuePair<string, WeaponSlot> pair in otherStack.Slots)
            {
                modules.Add(pair.Key, pair.Value.CurrentModule.Id);
            }

            SetModulesResult result = await stack.TrySetModules(_manager.Player, modules);
            if (isCurrentWeapon)
            {
                stack.Equip(_manager.Player.Character);
            }

            DialogDescription dialogDescription = _manager.References.Dialogs[_contentViewId];
            string rewardId = dialogDescription.Params.GetString("apply_modification_reward", string.Empty);
            _manager.References.Rewards[rewardId].Reward.Award(_manager.Player);

            if (result.Success)
            {
                foreach (string module in result.NewModules.Where(module => !result.OldModules.Contains(module)))
                {
                    SendAnalytics("module", "install", module);
                }
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x4dbc1a4
        private void UpdateView()
        {
            UpdateSlots();
            InitModsForSlot(_currentSlot);
            WeaponSlot currentSlot = _tempStack.GetSlot(_currentSlot.slotId);
            UpdateButtons(currentSlot, _container.ModeItems.SelectedItem);
        }

        // PORTED_RVA: 0x4dbc458
        private void UpdateButtons(WeaponSlot currentSlot, TableModeItemController item)
        {
            _container.ApplyButton.interactable =
                CheckSlotsChange() &&
                CheckAvailableModules() &&
                GetAvailableStatus(currentSlot, item) == ModeCheckResult.Available;
            _container.ApplyPresetToInventoryButton.interactable = CheckModulesRequirements();
        }

        // PORTED_RVA: 0x4dbc20c
        private void UpdateSlots()
        {
            _container.ModeSlots.Dispose();
            _container.ModeSlots.AddOnSelectSlot(OnSelectSlot);
            _container.ModeSlots.Init(_manager, _tempStack);
            _container.ModeSlots.SelectSlot(_currentSlot.slotId);
        }

        // PORTED_RVA: 0x4dbc8f8
        private void DeselectUnavailableModule(string slotId)
        {
            if (string.IsNullOrEmpty(slotId))
            {
                return;
            }

            string originalModule = _stack.GetSlot(slotId).CurrentModule.Id;
            string tempModule = _tempStack.GetSlot(slotId).CurrentModule.Id;
            if (!CheckIsModuleAvailable(slotId, tempModule))
            {
                _container.ModeItems.SelectModule(originalModule);
            }
        }

        // PORTED_RVA: 0x4dbc2f4
        private void InitModsForSlot((string slotId, string[] sortedModules) slot)
        {
            _container.ModeItems.Dispose();
            _container.ModeItems.AddOnSelectMode(OnSelectMode);
            string savedModule = _weaponModPresets.GetSavedModule(_stack.Id, slot.slotId);
            _container.ModeItems.Init(_manager, _container.Notify, _stack, _tempStack, slot.slotId, savedModule, slot.sortedModules);
            _container.ModeItems.SelectModule(_tempStack.GetSlot(slot.slotId).CurrentModule.Id);
        }

        // PORTED_RVA: 0x4dbcb4c
        private int GetModulesSortOrder(string slotId, string moduleId)
        {
            WeaponSlotDescription slotDescription = _manager.References.WeaponSlots[slotId];
            if (!slotDescription.ContainsModule(moduleId))
            {
                return 1000;
            }

            if (moduleId == slotDescription.DefaultModule)
            {
                return 0;
            }

            if (!CheckIsModuleAvailable(slotId, moduleId))
            {
                return 4;
            }

            return LdoePlayerPrefs.HasKey(string.Format("module_{0}", moduleId)) ? 3 : 1;
        }

        // PORTED_RVA: 0x4dbc9b0
        private bool CheckIsModuleAvailable(string slotId, string moduleId)
        {
            bool isDifferent = _stack.GetSlot(slotId).CurrentModule.Id != moduleId;
            bool canSet = !isDifferent || _stack.CheckSetModule(_manager.Player, slotId, moduleId);
            WeaponModuleDescription description = _manager.References.WeaponModules[moduleId];
            if (!canSet)
            {
                return true;
            }

            return description.Requirement.Check(_manager.Player);
        }

        // PORTED_RVA: 0x4dbcc88
        private void OnSelectMode(TableModeItemController modeItem)
        {
            _manager.SoundManager.PlaySound(_weaponView.IsSteelarm ? "sounds/interface/modify_melee" : "sounds/interface/weapon_modify");
            WeaponSlot currentSlot = _tempStack.GetSlot(_currentSlot.slotId);
            ModeCheckResult status = GetAvailableStatus(currentSlot, modeItem);
            if (status == ModeCheckResult.Available)
            {
                _tempStack.SetModule(_currentSlot.slotId, modeItem.ModeId);
                _ = _container.Weapon3DModel.Update3DModel();
            }
            else
            {
                _container.Notify.ShowNotify(status);
            }

            UpdateButtons(currentSlot, modeItem);
            RefreshUnavailableNotify();
        }

        // PORTED_RVA: 0x4dbc4f8
        private bool CheckSlotsChange()
        {
            foreach (KeyValuePair<string, WeaponSlot> slot in _stack.Slots)
            {
                if (_tempStack.GetSlot(slot.Key).CurrentModule.Id != slot.Value.CurrentModule.Id)
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4dbc854
        private ModeCheckResult GetAvailableStatus(WeaponSlot currentSlot, TableModeItemController modeItem)
        {
            if (currentSlot.Description.HasDuplicatedModuleInSharedSlots(_tempStack, modeItem.ModeId))
            {
                return ModeCheckResult.PresetHasDuplicatedModuleInSharedSlots;
            }

            if (currentSlot.Description.HasIncompatibleModuleInSharedSlots(_manager.References, _tempStack, modeItem.ModeId))
            {
                return ModeCheckResult.PresetHasIncompatibleModuleInSharedSlots;
            }

            return modeItem.GetAvailableStatus();
        }

        // PORTED_RVA: 0x4dbcda8
        public WeaponTableModsController()
        {
        }
    }
}
