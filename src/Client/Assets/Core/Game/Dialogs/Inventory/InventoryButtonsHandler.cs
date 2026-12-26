// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandler
namespace Assets.Core.Game.Dialogs.Inventory
{
    public class InventoryButtonsHandler : global::Assets.Core.Game.Dialogs.Inventory.InventoryHandler
    {
        public global::System.Action<bool> OnTakeAll;
        public global::System.Action<bool> OnPutAll;
        protected global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController _inventoryUiController;
        protected readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController _useButton;
        protected readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController _deleteButton;
        protected readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController _splitButton;
        protected readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryActionButtonController _backpackPanelSortButton;
        private const string UseString = "-1 {0}";
        private const string _contentViewId = "inventory_buttons";
        private global::Assets.Core.Game.Battle.BattleController _battleController;
        protected global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell _currentSelectedCell;
        private global::Assets.Core.Game.Dialogs.Inventory.ConfirmDeleteDialog _deleteDialog;
        private readonly bool _deleteStackLock;
        private readonly global::Assets.Core.Models.Resources.IResource _onlineRaid;
        private readonly global::Assets.Core.Models.Content.ContentViews _contentViews;
        private readonly global::System.Collections.Generic.HashSet<string> _disabledPutAllInventoriesList;
        private readonly global::Assets.Core.Models.InventoryModels.IInventories _vipStorage;
        private readonly global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _moveToVipStorageRequirement;
        private readonly global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement _deleteButtonAvailableRequirement;
        private readonly global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward _moveToVipStorageReward;
        private readonly global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandlerLootInventoriesParams _lootInventoriesParams;

        // PORTED_RVA: 0x5047d8c
        public InventoryButtonsHandler(
            global::Assets.Core.Manager.GameManager manager,
            global::Assets.Core.Game.Battle.IMainSceneController sceneController,
            global::Assets.Core.Game.Battle.Gui.InventoryUI.InventoryUiController inventoryUiController,
            global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandlerLootInventoriesParams lootInventoriesParams = default,
            bool useDoubleClick = false,
            string lootSource = "",
            global::UnityEngine.UI.ScrollRect lootScroll = default)
            : base(
                manager,
                sceneController,
                inventoryUiController.InventoryViewModel,
                inventoryUiController.Container.DragAndDropCellController,
                lootScroll != null ? lootScroll : inventoryUiController.Container.LootScroll,
                inventoryUiController.Container.Root,
                lootInventoriesParams.LootInventories,
                useDoubleClick)
        {
            _battleController = _sceneController as global::Assets.Core.Game.Battle.BattleController;
            _inventoryUiController = inventoryUiController;
            _lootInventoriesParams = lootInventoriesParams;
            if (global::Assets.Core.Any.Platform.CurrentLdoePlatform == global::Assets.Core.Manager.LdoePlatform.Pc)
            {
                _useButton = inventoryUiController.Container.PcInventoryContextMenuController.Container.UseButton;
                _splitButton = inventoryUiController.Container.PcInventoryContextMenuController.Container.SplitButton;
                _deleteButton = inventoryUiController.Container.PcInventoryContextMenuController.Container.DeleteButton;
            }
            else
            {
                _useButton = inventoryUiController.Container.UseButton;
                _splitButton = inventoryUiController.Container.SplitButton;
                _deleteButton = inventoryUiController.Container.DeleteButton;
            }
            _backpackPanelSortButton = inventoryUiController.Container.BackpackPanelSortButton;
            _useButton.Init(manager, null);
            _splitButton.Init(manager, null);
            _deleteButton.Init(manager, null);
            _backpackPanelSortButton.Init(manager, null);
            _useButton.SetOnClick(FireButtonPressed);
            _splitButton.SetOnClick(SplitButtonPressed);
            _deleteButton.SetOnClick(DeleteButtonPressed);
            _backpackPanelSortButton.SetOnClick(SortBackPackPanelButtonPressed);
            _contentViews = manager.References.ContentViews;
            if (global::Assets.Core.Any.Platform.CurrentLdoePlatform == global::Assets.Core.Manager.LdoePlatform.Pc)
            {
                global::UnityEngine.Vector3 contextMenuOffset = global::Extensions.RawNodeExtension.GetVector3(_contentViews[_contentViewId].ParamsNode, "pc_context_menu_offset");
                inventoryUiController.Container.PcInventoryContextMenuController.Init(_inventoryViewModel, contextMenuOffset, _sceneController.UiController.MainCanvas);
            }
            _disabledPutAllInventoriesList = global::Extensions.RawNodeExtension.GetHashSetString(_contentViews[_contentViewId].ParamsNode, "disabled_put_all_inventories");
            string showVipReqId = global::Extensions.RawNodeExtension.GetString(_contentViews[_contentViewId].ParamsNode, "show_button_move_to_vip_storage_requirement", string.Empty);
            global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement showVipReq = manager.References.Requirements[showVipReqId].Requirement;
            string vipInvId = global::Extensions.RawNodeExtension.GetString(_contentViews[_contentViewId].ParamsNode, "vip_inventory", string.Empty);
            _vipStorage = manager.Player.Get<global::Assets.Core.Models.PlayerInventories.PlayerInventoriesModel>("player_inventories").Get(vipInvId);
            string moveVipReqId = global::Extensions.RawNodeExtension.GetString(_contentViews[_contentViewId].ParamsNode, "move_to_vip_storage_requirement", string.Empty);
            _moveToVipStorageRequirement = manager.References.Requirements[moveVipReqId].Requirement;
            string moveVipRewardId = global::Extensions.RawNodeExtension.GetString(_contentViews[_contentViewId].ParamsNode, "move_to_vip_storage_reward", string.Empty);
            _moveToVipStorageReward = manager.References.Rewards[moveVipRewardId].Reward;
            global::System.Collections.Generic.IDictionary<string, object> delReqNode = global::Extensions.RawNodeExtension.GetNode(_contentViews[_contentViewId].ParamsNode, "delete_button_available_requirement");
            _deleteButtonAvailableRequirement = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement>(
                global::Extensions.RawNodeExtension.GetString(delReqNode, "type"),
                delReqNode);
            SetOptionalButtons(manager, lootInventoriesParams, lootSource, showVipReq);
            if (global::Assets.Core.Any.Platform.CurrentLdoePlatform == global::Assets.Core.Manager.LdoePlatform.Pc)
            {
                _currentSelectedCell = _inventoryViewModel.CurrentContextMenu.Item;
            }
            else
            {
                _currentSelectedCell = _inventoryViewModel.CurrentSelected.Item;
            }
            bool hasItem = _currentSelectedCell != null && !_currentSelectedCell.IsEmpty();
            _deleteButton.ChangeInteractable(hasItem && !_deleteStackLock);
            _splitButton.ChangeInteractable(hasItem);
            _useButton.ChangeInteractable(hasItem);
            _backpackPanelSortButton.ChangeInteractable(_character.Inventories != null && !_character.Inventories.IsEmpty());
            _inventoryViewModel.ResourceChanged.Selected += OnResourceChanged;
            if (_battleController != null)
            {
                _deleteStackLock = manager.References.LocationsView[_battleController.Location.Id].DeleteStackLock;
            }
            _onlineRaid = manager.Player.Resources.Get<global::Assets.Core.Models.Resources.IResource>("raid_online_process");
            UpdateLootButtons();
            manager.ModelView.SecondsRate.OnTick += UpdateUseButtonState;
            UpdateUseButtonState();
        }

        // PORTED_RVA: 0x5049338
        private void SetOptionalButtons(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Dialogs.Inventory.InventoryButtonsHandlerLootInventoriesParams lootInventoriesParams, string lootSource, global::Assets.Core.Models.DomainSpecificLanguage.Requirement.IRequirement showButtonMoveToVipStorageRequirement)
        {
            if (_lootInventories != null)
            {
                _inventoryUiController.Container.TakeAllButton.Init(manager, null);
                _inventoryUiController.Container.TakeAllButton.SetOnClick(CallTakeAll);
                _inventoryUiController.Container.MergeButton.Init(manager, null);
                _inventoryUiController.Container.MergeButton.SetOnClick(MergeLootInventories);
                _inventoryUiController.Container.PutAllButton.Init(manager, null);
                _inventoryUiController.Container.PutAllButton.SetOnClick(CallPutAll);
                _inventoryUiController.Container.VipButton.Init(manager, null);
                bool showVip = showButtonMoveToVipStorageRequirement.Check(manager.Player) && IsMoveToVipStorageButtonActive(lootSource);
                _inventoryUiController.Container.VipButton.SetActive(showVip);
                _inventoryUiController.Container.VipButton.SetOnClick(CallSendToVipStorage);
            }
            _inventoryUiController.Container.TakeAllButton.SetActive(lootInventoriesParams.TakeAllButtonActive);
            _inventoryUiController.Container.MergeButton.SetActive(lootInventoriesParams.MergeButtonActive);
            _inventoryUiController.Container.PutAllButton.SetActive(lootInventoriesParams.PutAllButtonActive);
        }

        // PORTED_RVA: 0x5049a78
        private bool IsMoveToVipStorageButtonActive(string lootSource)
        {
            global::System.Collections.Generic.Dictionary<string, string> requirements = new global::System.Collections.Generic.Dictionary<string, string>();
            global::System.Collections.Generic.IList<global::System.Collections.Generic.IDictionary<string, object>> list = global::Extensions.RawNodeExtension.GetNodeList(_contentViews[_contentViewId].ParamsNode, "use_button_move_to_vip_storage");
            foreach (global::System.Collections.Generic.IDictionary<string, object> item in list)
            {
                requirements.Add(
                    global::Extensions.RawNodeExtension.GetString(item, "loot_source", string.Empty),
                    global::Extensions.RawNodeExtension.GetString(item, "requirement_id", string.Empty));
            }
            foreach (global::System.Collections.Generic.KeyValuePair<string, string> kvp in requirements)
            {
                if (lootSource == kvp.Key)
                {
                    return _manager.References.Requirements[kvp.Value].Requirement.Check(_manager.Player);
                }
            }
            return false;
        }

        // PORTED_RVA: 0x504a11c
        protected bool IsCanPutIn(global::System.Func<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack, bool> canPlaceStackItem = default)
        {
            foreach (global::Assets.Core.Models.InventoryModels.Inventory.IInventory part in _lootInventories.InventoryParts)
            {
                if (_disabledPutAllInventoriesList.Contains(part.Id))
                {
                    return false;
                }
            }
            return SourceInventoryHasAppropriateItemToPut(canPlaceStackItem);
        }

        // PORTED_RVA: 0x504a3ac
        private bool SourceInventoryHasAppropriateItemToPut(global::System.Func<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack, bool> canPlaceStackItem)
        {
            foreach (global::Assets.Core.Models.InventoryModels.Inventory.IInventory part in _character.Inventories.InventoryParts)
            {
                foreach (global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell in part.Cells)
                {
                    if (!cell.IsEmpty())
                    {
                        bool canPlace = canPlaceStackItem == null || canPlaceStackItem(cell.Stack);
                        if (canPlace && _lootInventories.CheckAddStack(cell.Stack))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x504a930
        protected virtual void CallPutAll()
        {
            if (_character.Inventories.IsEmpty() || _inventoryViewModel.CurrentDrag.Item != null)
            {
                return;
            }
            _manager.SoundManager.PlaySound("sounds/interface/main_click");
            _manager.Player.AddStateTrigger("put_all_button_clicked");
            bool moved = Move(_character.Inventories, _lootInventories, "put_all");
            if (_lootInventoriesParams.DefaultNotifications && !moved)
            {
                _inventoryUiController.Container.LabelNotifyController.Show(global::I2.Loc.LocalizationManager.GetTranslation(
                    global::Extensions.RawNodeExtension.GetString(_contentViews[_contentViewId].ParamsNode, "container_is_full_label", string.Empty)));
            }
            OnPutAll?.Invoke(moved);
        }

        // PORTED_RVA: 0x50499bc
        private void UpdateUseButtonState()
        {
            if (!_inventoryUiController)
            {
                return;
            }
            bool canUse = CheckUseButtonActive(_currentSelectedCell);
            if (_useButton.Interactable != canUse)
            {
                _useButton.ChangeInteractable(canUse);
            }
        }

        // PORTED_RVA: 0x504acdc
        private void UpdateUseButtonText()
        {
            if (_currentSelectedCell == null || _currentSelectedCell.IsEmpty())
            {
                return;
            }
            global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView stackView = _manager.References.InventoryStackViews[_currentSelectedCell.Stack.Id];
            _useButton.SetLocalizationTerm(stackView.UseBehaviourButtonTextLabel.GetLabel(_manager.Player));
        }

        // PORTED_RVA: 0x504af58
        private void ShowConfirmDeleteDialog()
        {
            if (_inventoryViewModel.CurrentDrag.Item != null || _deleteDialog != null || !CheckRemoveCell(_currentSelectedCell))
            {
                return;
            }
            _deleteDialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.Inventory.ConfirmDeleteDialog>("confirm_delete");
            if (!_deleteDialog.CanBeUsed)
            {
                _deleteDialog = null;
                return;
            }
            _manager.SoundManager.PlaySound("sounds/interface/main_click");
            _deleteDialog.AddOnClose(OnDeleteDialogClose);
            _deleteDialog.Show();
        }

        // PORTED_RVA: 0x504b13c
        private void CallSplit()
        {
            if (_inventoryViewModel.CurrentDrag.Item != null)
            {
                return;
            }
            _manager.SoundManager.PlaySound("sounds/interface/main_click");
            global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell selectedCell = _currentSelectedCell;
            if (selectedCell == null)
            {
                return;
            }
            global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slot = _inventoryViewModel.Slots[selectedCell];
            if (slot.Inventories.CheckSplit(slot.InventoryIndex, slot.InventoryCell))
            {
                slot.Inventories.Split(slot.InventoryIndex, slot.InventoryCell);
                UpdateSplitButton(selectedCell);
            }
        }

        // PORTED_RVA: 0x504b5a4
        protected virtual bool CheckUseButtonActive(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell itemCell)
        {
            if (itemCell == null || itemCell.IsEmpty() || CheckIgnore(itemCell))
            {
                return false;
            }
            global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack = itemCell.Stack;
            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddEntity("character", _character);
            if (_battleController != null)
            {
                args.AddEntity("location", _battleController.Location);
            }
            if (!stack.GetDescription().UseBehaviour.Check(_manager.Player, args))
            {
                return false;
            }
            global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView stackView = _manager.References.InventoryStackViews[stack.Id];
            switch (stackView.UseBehaviour)
            {
                case "equip":
                    if (itemCell is global::Assets.Core.Models.InventoryModels.InventoryCell.EquipInventoryCell)
                    {
                        return false;
                    }
                    global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotFrom = _inventoryViewModel.Slots[itemCell];
                    global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell equipCell = FindEquipInventoryCell(itemCell.Stack);
                    if (equipCell == itemCell || equipCell == null)
                    {
                        return false;
                    }
                    global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotTo = _inventoryViewModel.Slots[equipCell];
                    if (slotTo == null || !slotFrom.Inventories.CheckDragItemTo(slotFrom.InventoryIndex, slotFrom.InventoryCell, slotTo.Inventories, slotTo.InventoryIndex, slotTo.InventoryCell))
                    {
                        return false;
                    }
                    return AdditionalCheckDragItem(slotFrom, slotTo);
                case "use":
                case "place_trophy":
                case "open_pet_box":
                case "open_kitten_box":
                case "use_weapon_mod_receipt":
                case "use_backpack_skin_receipt":
                case "use_pants_skin_receipt":
                case "use_bike_skin_receipt":
                    return stack.GetDescription().Useable && NotDefecate();
                case "build":
                    global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController buildSlot = _inventoryViewModel.Slots[itemCell];
                    return _sceneController.CanBuild()
                        && buildSlot.Inventories == _sceneController.CharacterModelView.Model.Inventories
                        && NotDefecate()
                        && !SitOnBike()
                        && CanBuildItem(itemCell);
                case "quest_help_note":
                    string reqId = global::Extensions.RawNodeExtension.GetString(_contentViews[stack.Id].ParamsNode, "show_requirement_id", string.Empty);
                    return _manager.References.Requirements[reqId].Requirement.Check(_manager.Player);
                default:
                    return false;
            }
        }

        // PORTED_RVA: 0x504c6d8
        protected virtual bool AdditionalCheckDragItem(global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotFrom, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotTo)
        {
            return true;
        }

        // PORTED_RVA: 0x504c6e0
        protected virtual bool CheckRemoveCell(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell)
        {
            if (cell == null || cell.IsEmpty())
            {
                return false;
            }
            if (cell.Stack.GetDescription().Tags.Contains("non_removable"))
            {
                return false;
            }
            if (!cell.CheckRemove(null) || CheckIgnore(cell) || _deleteStackLock)
            {
                return false;
            }
            return _deleteButtonAvailableRequirement.Check(_manager.Player);
        }

        // PORTED_RVA: 0x504c234
        private bool CanBuildItem(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell slot)
        {
            if (slot.IsEmpty())
            {
                return false;
            }
            return _battleController.BuilderController.CheckBuildingFilterContainsItem(slot.Stack.Id);
        }

        // PORTED_RVA: 0x504c980
        private void CallUse()
        {
            global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell targetCell = global::Assets.Core.Any.Platform.CurrentLdoePlatform == global::Assets.Core.Manager.LdoePlatform.Pc
                ? _inventoryViewModel.CurrentContextMenu.Item
                : _inventoryViewModel.CurrentSelected.Item;
            if (targetCell == null || targetCell.IsEmpty() || _inventoryViewModel.CurrentDrag.Item != null)
            {
                return;
            }
            _manager.SoundManager.PlaySound("sounds/interface/main_click");
            global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slot = _inventoryViewModel.Slots[targetCell];
            global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack = targetCell.Stack;
            global::Assets.Core.Manager.CrashlyticsManager.InventoryUseButtonLog(slot);
            global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView stackView = _manager.References.InventoryStackViews[stack.Id];
            global::Assets.Core.Models.Arguments.Arguments args = new global::Assets.Core.Models.Arguments.Arguments();
            args.AddEntity("character", _character);
            if (_battleController != null)
            {
                args.AddEntity("location", _battleController.Location);
            }
            if (!stack.GetDescription().UseBehaviour.Check(_manager.Player, args))
            {
                return;
            }
            switch (stackView.UseBehaviour)
            {
                case "equip":
                    StackEquipBehaviour(stack, slot);
                    break;
                case "use":
                case "place_trophy":
                case "use_backpack_skin_receipt":
                case "use_pants_skin_receipt":
                case "use_bike_skin_receipt":
                case "use_outfit_skin_receipt":
                    if (stack.GetDescription().Useable && NotDefecate())
                    {
                        StackUseBehaviour(stack, stackView, slot);
                    }
                    break;
                case "build":
                    if (NotDefecate() && global::System.Math.Abs(_onlineRaid.GetAmount()) < 0.001 && _sceneController.CanBuild())
                    {
                        StackBuildBehaviour(targetCell);
                    }
                    break;
                case "open_pet_box":
                    if (stack.GetDescription().Useable && NotDefecate())
                    {
                        UsePetBox(stack, stackView, slot);
                    }
                    break;
                case "open_kitten_box":
                    if (stack.GetDescription().Useable && NotDefecate())
                    {
                        if (!_sceneController.IsHome)
                        {
                            NotifyNotAtHome();
                        }
                        else if (!_manager.Player.CatsModel.HasCatPlayground(_manager))
                        {
                            NotifyMissingFurniture("inventory_stack_view_buildingsite_dog_enclosure_name");
                        }
                        else if (!_manager.Player.CatsModel.CanAddCat())
                        {
                            NotifyFurnitureFull("inventory_stack_view_buildingsite_dog_enclosure_name");
                        }
                        else
                        {
                            new global::Assets.Core.Game.Dialogs.Inventory.InventoryItemUseBehaviour.OpenKittenBoxInventoryItemUseBehaviour(
                                _manager,
                                slot.CellModel,
                                _battleController,
                                _inventoryViewModel,
                                _sceneController).Use();
                        }
                    }
                    break;
                case "quest_help_note":
                    StackQuestHelpNoteBehaviour(stack.Id);
                    break;
                case "use_weapon_mod_receipt":
                    if (stack.GetDescription().Useable && NotDefecate())
                    {
                        bool flagWasActive = _manager.Player.BoolFlags[stackView.BoolFlag].IsActive;
                        StackUseBehaviour(stack, stackView, slot);
                        if (!flagWasActive)
                        {
                            string modSprite = _manager.References.InventoryStackViews[stack.Id].SpriteMod;
                            _manager.ModelView.DecorativeNotifyQueue.Enqueue("weapon_modification_notify", () =>
                            {
                                global::Assets.Core.Game.Dialogs.PlayerPerks.WeaponModificationNotify notify = _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.PlayerPerks.WeaponModificationNotify>("weapon_modification_notify");
                                notify.SetView("ui_reward_notify_new_mod_label", modSprite);
                                notify.Show();
                            });
                        }
                    }
                    break;
            }
            UpdateLootButtons();
            UpdateAdditionalButtons();
            UpdateUseButtonState();
            UpdateUseButtonText();
        }

        // PORTED_RVA: 0x504dda0
        private void UsePetBox(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack inventoryStack, global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView inventoryStackView, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slot)
        {
            if (!_sceneController.IsHome)
            {
                _inventoryUiController.Container.LabelNotifyController.Show(global::I2.Loc.LocalizationManager.GetTranslation("lock_home_return_to"));
                return;
            }
            if (!global::Client.Helpers.UpgradeBuildingHelper.TryGetBuildingsOrNextGrade(_manager.References, _battleController.Location, "workbench_dog_enclosure", out global::System.Collections.Generic.IList<global::Assets.Core.Models.Builder.Building.IFurnitureBuilding> buildings))
            {
                NotifyMissingFurniture("inventory_stack_view_buildingsite_dog_enclosure_name");
                return;
            }
            global::Assets.Core.Models.Builder.Workbench.PetWorkbench workbench = buildings[0].Get<global::Assets.Core.Models.Builder.Workbench.PetWorkbench>("workbench");
            global::Assets.Core.Models.InventoryModels.InventoriesAddInfo addInfo = workbench.AddChildPet(_manager, (global::Assets.Core.Models.InventoryModels.InventoryStack.PetBoxInventoryStack)inventoryStack);
            if (!addInfo.Result)
            {
                NotifyFurnitureFull("inventory_stack_view_buildingsite_dog_enclosure_name");
                return;
            }
            StackUseBehaviour(inventoryStack, inventoryStackView, slot);
            global::Assets.Core.Models.InventoryModels.InventoryStack.ChildPetInventoryStack childPet = (global::Assets.Core.Models.InventoryModels.InventoryStack.ChildPetInventoryStack)addInfo.AddedCellInfo.Cell.Stack;
            global::Assets.Core.Game.Dialogs.Pets.NewPuppy.NewPuppyDialogController dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.Pets.NewPuppy.NewPuppyDialogController>("new_puppy");
            dialog.Show();
            dialog.SetNewPuppy(childPet);
        }

        // PORTED_RVA: 0x504e2bc
        private void NotifyMissingFurniture(string furnitureNameTerm)
        {
            string message = string.Format(
                global::I2.Loc.LocalizationManager.GetTranslation("ui_pet_enclosure_is_not_built"),
                global::I2.Loc.LocalizationManager.GetTranslation(furnitureNameTerm));
            _inventoryUiController.Container.LabelNotifyController.Show(message);
        }

        // PORTED_RVA: 0x504e3b8
        private void NotifyFurnitureFull(string furnitureNameTerm)
        {
            string message = string.Format(
                global::I2.Loc.LocalizationManager.GetTranslation("ui_pet_enclosure_is_full"),
                global::I2.Loc.LocalizationManager.GetTranslation(furnitureNameTerm));
            _inventoryUiController.Container.LabelNotifyController.Show(message);
        }

        // PORTED_RVA: 0x504e200
        private void NotifyNotAtHome()
        {
            _inventoryUiController.Container.LabelNotifyController.Show(global::I2.Loc.LocalizationManager.GetTranslation("lock_home_return_to"));
        }

        // PORTED_RVA: 0x504e558
        private void DeleteButtonPressed()
        {
            if (!_deleteButton.Interactable)
            {
                return;
            }
            ShowConfirmDeleteDialog();
        }

        // PORTED_RVA: 0x504e588
        private void SplitButtonPressed()
        {
            if (!_splitButton.Interactable)
            {
                return;
            }
            CallSplit();
        }

        // PORTED_RVA: 0x504e5b8
        private void FireButtonPressed()
        {
            if (_manager.InputController.InputModel.IsSubmitCommited || _inventoryViewModel == null)
            {
                return;
            }
            global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell selectedCell = _currentSelectedCell;
            if (selectedCell == null || _inventoryUiController == null || !_useButton.Interactable)
            {
                return;
            }
            _manager.InputController.InputModel.CommitSubmit();
            if (CheckUseButtonActive(selectedCell))
            {
                CallUse();
            }
        }

        // PORTED_RVA: 0x504e6b0
        public override void SetIgnoredStackIds(string[] stackIds)
        {
            _inventoryCombiner.SetIgnoredStackIds(stackIds);
            UpdateLootButtons();
            UpdateAdditionalButtons();
        }

        // PORTED_RVA: 0x50496bc
        protected void UpdateLootButtons()
        {
            if (_lootInventories == null)
            {
                return;
            }
            bool isEmpty = CheckLootInventoriesIsEmptyWithIgnoreItems();
            bool canPutIn = !_character.Inventories.IsEmpty() && _lootInventories.IsWritable() && IsCanPutIn();
            if (_inventoryUiController != null && _inventoryUiController.Container.TakeAllButton != null)
            {
                _inventoryUiController.Container.TakeAllButton.ChangeInteractable(!isEmpty);
            }
            if (_inventoryUiController != null && _inventoryUiController.Container.PutAllButton != null)
            {
                _inventoryUiController.Container.PutAllButton.ChangeInteractable(canPutIn);
            }
            if (_inventoryUiController != null && _inventoryUiController.Container.MergeButton != null)
            {
                _inventoryUiController.Container.MergeButton.ChangeInteractable(!isEmpty);
            }
        }

        // PORTED_RVA: 0x504e6fc
        protected bool CheckLootInventoriesIsEmptyWithIgnoreItems()
        {
            if (_lootInventories.IsEmpty())
            {
                return true;
            }
            return global::System.Linq.Enumerable.All(_lootInventories.Cells, cell =>
            {
                if (cell.IsEmpty())
                {
                    return true;
                }
                return CheckIgnore(cell);
            });
        }

        // PORTED_RVA: 0x504e888
        private void OnResourceChanged(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack> selection, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack inventoryStack, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            UpdateSplitButton(_currentSelectedCell);
            bool canRemove = CheckRemoveCell(_currentSelectedCell);
            _deleteButton.ChangeInteractable(canRemove);
            _backpackPanelSortButton.ChangeInteractable(_character.Inventories != null && !_character.Inventories.IsEmpty());
            if (canRemove)
            {
                return;
            }
            if (_manager.ModelView.DialogsModel.OverlayDialogs.IsShow("confirm_delete"))
            {
                _manager.ModelView.DialogsModel.OverlayDialogs.Hide("confirm_delete");
            }
        }

        // PORTED_RVA: 0x504ea34
        protected virtual void UpdateSplitButton(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell inventoryCell)
        {
            bool canSplit = false;
            if (inventoryCell != null && _inventoryViewModel.Slots.TryGetValue(inventoryCell, out global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slot))
            {
                canSplit = slot.Inventories.CheckSplit(slot.InventoryIndex, slot.InventoryCell);
            }
            _splitButton.ChangeInteractable(canSplit);
        }

        // PORTED_RVA: 0x504ebd4
        protected override void OnDoubleClick(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            base.OnDoubleClick(self, oldItem, newItem);
            UpdateLootButtons();
            UpdateAdditionalButtons();
        }

        // PORTED_RVA: 0x504f00c
        protected override void OnSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldCell, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newCell)
        {
            base.OnSelected(self, oldCell, newCell);
            UpdateCurrentCellAndActionButtons(newCell);
        }

        // PORTED_RVA: 0x504f494
        protected override void OnContextMenuSelected(global::Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers.Selection<global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell> self, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell oldItem, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newItem)
        {
            UpdateCurrentCellAndActionButtons(newItem);
        }

        // PORTED_RVA: 0x504f1ac
        private void UpdateCurrentCellAndActionButtons(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell newCell)
        {
            _deleteButton.ChangeInteractable(CheckRemoveCell(newCell));
            if (CheckIgnore(newCell))
            {
                return;
            }
            _currentSelectedCell = newCell;
            bool canUse = CheckUseButtonActive(_currentSelectedCell);
            _useButton.ChangeInteractable(canUse);
            if (canUse)
            {
                global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView stackView = _manager.References.InventoryStackViews[_currentSelectedCell.Stack.Id];
                _useButton.SetLocalizationTerm(stackView.UseBehaviourButtonTextLabel.GetLabel(_manager.Player));
            }
            else
            {
                _useButton.SetLocalizationTerm("ui_inventory_use_button");
            }
            UpdateSplitButton(_currentSelectedCell);
        }

        // PORTED_RVA: 0x504f4a0
        protected override void DropItem(global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotFrom, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotTo, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cellTo)
        {
            base.DropItem(slotFrom, slotTo, cellTo);
            UpdateLootButtons();
            UpdateAdditionalButtons();
        }

        // PORTED_RVA: 0x504fe14
        protected virtual void OnDeleteDialogClose(bool result)
        {
            _deleteDialog = null;
            if (!result || _currentSelectedCell == null || _currentSelectedCell.IsEmpty() || CheckIgnore(_currentSelectedCell))
            {
                return;
            }
            global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slot = _inventoryViewModel.Slots[_currentSelectedCell];
            ManageServerAssociatedStackRemove(slot);
            slot.Inventories.RemoveStack(slot.InventoryIndex, slot.InventoryCell);
            UpdateLootButtons();
            UpdateAdditionalButtons();
        }

        // PORTED_RVA: 0x5050054
        private void ManageServerAssociatedStackRemove(global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slot)
        {
            if (slot == null)
            {
                return;
            }
            global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack = slot.CellModel?.Stack;
            if (stack == null)
            {
                return;
            }
            string stackId = stack.Id;
            if (!_manager.References.ServerAssociatedStacks.IsServerAssociated(stackId))
            {
                return;
            }
            int amount = stack.GetAmount();
            global::System.Collections.Generic.Dictionary<string, object> serverArgs = new global::System.Collections.Generic.Dictionary<string, object>
            {
                { "stack", stackId },
                { "amount", amount }
            };
            global::Assets.Core.Manager.ServerCommands.HybridActionContext context = new global::Assets.Core.Manager.ServerCommands.HybridActionContext(
                global::Models.HybridActions.ServerHybridActionsIds.ServerAssociatedStackRemove,
                global::Extensions.EmptyRaw.Default,
                serverArgs);
            _manager.Player.ServerCommandModel.AddAction(new global::Assets.Core.Manager.ServerCommands.InvokeServerHybridActionCommand(_manager.Player, context));
            _manager.AnalyticsManager.CustomTrack(true, true, "new_base_sync", "inventory_stack", "delete", amount, stackId);
        }

        // PORTED_RVA: 0x50504fc
        protected virtual void StackEquipBehaviour(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack inventoryStack, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slot)
        {
            global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell equipCell = FindEquipInventoryCell(inventoryStack);
            if (equipCell == null || CheckIgnore(equipCell, _currentSelectedCell))
            {
                return;
            }
            global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slotTo = _inventoryViewModel.Slots[equipCell];
            if (slot.Inventories.CheckDragItemTo(slot.InventoryIndex, slot.InventoryCell, slotTo.Inventories, slotTo.InventoryIndex, slotTo.InventoryCell))
            {
                global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack movedStack = slot.CellModel.Stack;
                slot.Inventories.DragItemTo(slot.InventoryIndex, slot.InventoryCell, slotTo.Inventories, slotTo.InventoryIndex, slotTo.InventoryCell);
                _analyticsSender.SendMove(slot.Inventories, movedStack, "use");
            }
            _manager.SoundManager.PlaySound("sounds/other/take_loot");
        }

        // PORTED_RVA: 0x504dce4
        private void StackQuestHelpNoteBehaviour(string stackId)
        {
            global::Assets.Core.Game.Dialogs.OverlayDialogs.Quests.QuestsListDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.OverlayDialogs.Quests.QuestsListDialog>("quests_list");
            if (dialog.IsShow)
            {
                return;
            }
            dialog.Setup(stackId);
            dialog.Show();
        }

        // PORTED_RVA: 0x504da5c
        private void StackBuildBehaviour(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell inventoryCell)
        {
            global::Assets.Core.Models.States.IStates states = _battleController.Character.States;
            states.Activate("cancel_action");
            states.Activate("disable_actions");
            states.Deactivate("player_stealth");
            _battleController.DialogsController.HideDialog();
            _battleController.BattleUiModelView.UiSelection.Item = global::Assets.Core.Game.Battle.UiState.Builder;
            _battleController.BuilderController.ChangeBuilderMode(true);
            _battleController.BattleUiController.Container.BuilderUiController.SetEnableInventory(inventoryCell);
        }

        // PORTED_RVA: 0x504c070
        private bool NotDefecate()
        {
            return _defecateResource.GetAmount() < _defecateResource.Maximum && !_character.States["defecating"].Activated;
        }

        // PORTED_RVA: 0x504c204
        private bool SitOnBike()
        {
            return _character.Transport != null || _character.SitOnBike;
        }

        // PORTED_RVA: 0x504d5fc
        private void StackUseBehaviour(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack inventoryStack, global::Assets.Core.Models.InventoryModels.InventoryStack.View.InventoryStackView inventoryStackView, global::Assets.Core.Game.Dialogs.Inventory.InventoryCellController slot)
        {
            string title = inventoryStackView.Name;
            global::Assets.Core.Models.Users.LocationModel location = _battleController != null ? _battleController.Location : null;
            if (inventoryStackView.Id == "robodog_energy_accumulator")
            {
                string locId = location?.Id;
                _manager.AnalyticsManager.RobodogEnergyAccumulatorUsed(
                    locId,
                    (int)_manager.Player.RobodogModel.EnergyResource.GetAmount(),
                    (int)_manager.Player.RobodogModel.EnergyResource.Maximum);
            }
            inventoryStack.GetDescription().UseBehaviour.Use(_manager.Player, location, _character, slot.Inventories, _manager.References, inventoryStack);
            if (inventoryStackView.ShowUseNotify)
            {
                global::Assets.Core.Any.NotifyHud.UiNotifyHudController hud = _manager.CacheManager.Take<global::Assets.Core.Any.NotifyHud.UiNotifyHudController>(global::Assets.Core.Manager.CacheType.Object, "ui_hud");
                hud.Init(_manager);
                hud.CachedTransform.position = slot.CachedTransform.position;
                string localizedTitle = global::I2.Loc.LocalizationManager.GetTranslation(title);
                hud.Show(string.Format(UseString, localizedTitle), 26, 0f, 1.5f, global::Assets.Core.Any.NotifyHud.NotifyHudType.Neutral);
            }
            if (!string.IsNullOrEmpty(inventoryStackView.SoundUse))
            {
                _manager.SoundManager.PlaySound(inventoryStackView.SoundUse);
            }
            UpdateLootButtons();
            UpdateAdditionalButtons();
        }

        // PORTED_RVA: 0x505090c
        public void TakeAll()
        {
            if (_lootInventories == null || _lootInventories.IsEmpty() || _inventoryViewModel.CurrentDrag.Item != null)
            {
                return;
            }
            CallTakeAll();
        }

        // PORTED_RVA: 0x50509f8
        protected virtual void CallTakeAll()
        {
            _manager.SoundManager.PlaySound("sounds/interface/main_click");
            if (_character.Inventories == null)
            {
                return;
            }
            _manager.Player.AddStateTrigger("take_all_button_clicked");
            bool moved = Move(_lootInventories, _character.Inventories, "take_all");
            if (_lootInventoriesParams.DefaultNotifications && !moved)
            {
                _inventoryUiController.Container.LabelNotifyController.Show(global::I2.Loc.LocalizationManager.GetTranslation("ui_notify_inventory_is_full"));
            }
            OnTakeAll?.Invoke(moved);
        }

        // PORTED_RVA: 0x5050b94
        protected virtual void CallTakeFromTo(int startIndex, int endIndex)
        {
            _manager.SoundManager.PlaySound("sounds/interface/main_click");
            if (_character.Inventories == null)
            {
                return;
            }
            bool moved = Move(_lootInventories, _character.Inventories, startIndex, endIndex, "take_all");
            if (_lootInventoriesParams.DefaultNotifications && !moved)
            {
                _inventoryUiController.Container.LabelNotifyController.Show(global::I2.Loc.LocalizationManager.GetTranslation("ui_notify_inventory_is_full"));
            }
            OnTakeAll?.Invoke(moved);
        }

        // PORTED_RVA: 0x5050e28
        public void MergeLootInventories()
        {
            if (_lootInventories == null || _lootInventories.IsEmpty() || _inventoryViewModel.CurrentDrag.Item != null)
            {
                return;
            }
            CallMerge(_lootInventories, _inventoryUiController.Container.LabelNotifyController);
        }

        // PORTED_RVA: 0x505105c
        public void MergeLootInventories(int startIndex, int endIndex, global::System.Func<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack, global::System.ValueTuple<float, float>> valueProvider = default)
        {
            if (_lootInventories == null || _lootInventories.IsEmpty() || _inventoryViewModel.CurrentDrag.Item != null)
            {
                return;
            }
            CallMerge(_lootInventories, _inventoryUiController.Container.LabelNotifyController, startIndex, endIndex, valueProvider);
        }

        // PORTED_RVA: 0x50512d8
        private void SortBackPackPanelButtonPressed()
        {
            if (_character.Inventories.IsEmpty() || _inventoryViewModel.CurrentDrag.Item != null)
            {
                return;
            }
            CallMerge(_character.Inventories, _inventoryUiController.Container.InventorySortFailLabelNotifyController);
        }

        // PORTED_RVA: 0x5050f20
        private void CallMerge(global::Assets.Core.Models.InventoryModels.IInventories targetInventories, global::Assets.Core.Game.Dialogs.Craft.Controllers.LabelNotifyController sortFailedNotifyController)
        {
            _manager.SoundManager.PlaySound("sounds/interface/main_click");
            if (targetInventories == null)
            {
                return;
            }
            bool combined = _inventoryCombiner.Combine(targetInventories);
            _inventoryCombiner.Sort(targetInventories);
            if (!_lootInventoriesParams.DefaultNotifications || combined)
            {
                return;
            }
            sortFailedNotifyController.Show(global::I2.Loc.LocalizationManager.GetTranslation("ui_inventory_merge_button"));
        }

        // PORTED_RVA: 0x5051178
        private void CallMerge(global::Assets.Core.Models.InventoryModels.IInventories targetInventories, global::Assets.Core.Game.Dialogs.Craft.Controllers.LabelNotifyController sortFailedNotifyController, int startIndex, int endIndex, global::System.Func<global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack, global::System.ValueTuple<float, float>> valueProvider = default)
        {
            _manager.SoundManager.PlaySound("sounds/interface/main_click");
            if (targetInventories == null)
            {
                return;
            }
            bool combined = _inventoryCombiner.Combine(targetInventories);
            _inventoryCombiner.Sort(targetInventories, startIndex, endIndex, valueProvider);
            if (!_lootInventoriesParams.DefaultNotifications || combined)
            {
                return;
            }
            sortFailedNotifyController.Show(global::I2.Loc.LocalizationManager.GetTranslation("ui_inventory_merge_button"));
        }

        // PORTED_RVA: 0x504abe0
        private bool Move(global::Assets.Core.Models.InventoryModels.IInventories fromInventories, global::Assets.Core.Models.InventoryModels.IInventories toInventories, string action = default)
        {
            bool moved = _inventoryCombiner.Move(fromInventories, toInventories, AdditionalCheckMoveInventoryCell, AdditionalCheckDesireMoveInventoryCell, action);
            UpdateLootButtons();
            UpdateAdditionalButtons();
            return moved;
        }

        // PORTED_RVA: 0x5050d0c
        private bool Move(global::Assets.Core.Models.InventoryModels.IInventories fromInventories, global::Assets.Core.Models.InventoryModels.IInventories toInventories, int startIndex, int endIndex, string action = default)
        {
            bool moved = _inventoryCombiner.Move(fromInventories, toInventories, startIndex, endIndex, AdditionalCheckMoveInventoryCell, AdditionalCheckDesireMoveInventoryCell, action);
            UpdateLootButtons();
            UpdateAdditionalButtons();
            return moved;
        }

        // PORTED_RVA: 0x5054ca0
        protected virtual bool AdditionalCheckMoveInventoryCell(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell inventoryCell)
        {
            return true;
        }

        // PORTED_RVA: 0x5054ca8
        protected virtual global::System.ValueTuple<bool, int> AdditionalCheckDesireMoveInventoryCell(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell inventoryCell)
        {
            return (false, 0);
        }

        // PORTED_RVA: 0x5054d00
        private void CallSendToVipStorage()
        {
            global::System.Collections.Generic.IDictionary<string, object> paramsNode = _contentViews[_contentViewId].ParamsNode;
            if (!_moveToVipStorageRequirement.Check(_manager.Player))
            {
                _inventoryUiController.Container.LabelNotifyController.Show(global::I2.Loc.LocalizationManager.GetTranslation(
                    global::Extensions.RawNodeExtension.GetString(paramsNode, "vip_needed_label", string.Empty)));
                return;
            }
            if (_lootInventories.IsEmpty())
            {
                return;
            }
            if (!CanPlaceSmtFromInventory(_lootInventories, _vipStorage))
            {
                _inventoryUiController.Container.LabelNotifyController.Show(global::I2.Loc.LocalizationManager.GetTranslation(
                    global::Extensions.RawNodeExtension.GetString(paramsNode, "vip_storage_full_label", string.Empty)));
                return;
            }
            global::Assets.Core.Game.Dialogs.OverlayDialogs.YesNoDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<global::Assets.Core.Game.Dialogs.OverlayDialogs.YesNoDialog>("yes_no");
            dialog.Setup(
                global::Extensions.RawNodeExtension.GetString(paramsNode, "vip_confirm_caption", string.Empty),
                global::Extensions.RawNodeExtension.GetString(paramsNode, "vip_confirm_description", string.Empty),
                global::Extensions.RawNodeExtension.GetString(paramsNode, "vip_confirm_confirm", string.Empty),
                true);
            dialog.AddOnConfirm(OnSendToVipStorageConfirm);
            dialog.Show();
        }

        // PORTED_RVA: 0x505510c
        private bool CanPlaceSmtFromInventory(global::Assets.Core.Models.InventoryModels.IInventories fromInventories, global::Assets.Core.Models.InventoryModels.IInventories toInventories)
        {
            foreach (global::Assets.Core.Models.InventoryModels.Inventory.IInventory part in fromInventories.InventoryParts)
            {
                foreach (global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell in part.Cells)
                {
                    if (!cell.IsEmpty() && !CheckIgnore(cell) && toInventories.CanPlace(cell.Stack))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // PORTED_RVA: 0x5055608
        private void OnSendToVipStorageConfirm(bool isConfirmed)
        {
            if (!isConfirmed)
            {
                return;
            }
            Move(_lootInventories, _vipStorage);
            _moveToVipStorageReward.Award(_manager.Player);
        }

        // PORTED_RVA: 0x50556f0
        public override void Dispose()
        {
            _manager.ModelView.SecondsRate.OnTick -= UpdateUseButtonState;
            _manager.Player.RemoveStateTrigger("put_all_button_clicked");
            _inventoryViewModel.CurrentDrag.Item = null;
            _inventoryViewModel.CurrentSelected.Item = null;
            _inventoryViewModel.CurrentContextMenu.Item = null;
            _inventoryViewModel.ResourceChanged.Selected -= OnResourceChanged;
            _deleteButton.Dispose();
            _splitButton.Dispose();
            _useButton.Dispose();
            _backpackPanelSortButton.Dispose();
            if (global::Assets.Core.Any.Platform.CurrentLdoePlatform == global::Assets.Core.Manager.LdoePlatform.Pc)
            {
                _inventoryUiController.Container.PcInventoryContextMenuController.Dispose();
            }
            if (_deleteDialog != null)
            {
                if (_deleteDialog.IsShow)
                {
                    _deleteDialog.Hide();
                }
                _deleteDialog = null;
            }
            if (_lootInventories != null)
            {
                _inventoryUiController.Container.TakeAllButton.Dispose();
                _inventoryUiController.Container.MergeButton.Dispose();
                _inventoryUiController.Container.PutAllButton.Dispose();
                _inventoryUiController.Container.VipButton.Dispose();
            }
            if (_inventoryUiController.Container.LabelNotifyController != null)
            {
                _inventoryUiController.Container.LabelNotifyController.Dispose();
            }
            if (_inventoryUiController.Container.InventorySortFailLabelNotifyController != null)
            {
                _inventoryUiController.Container.InventorySortFailLabelNotifyController.Dispose();
            }
            base.Dispose();
            _inventoryUiController = null;
            _battleController = null;
        }

        // PORTED_RVA: 0x5055ec0
        protected virtual void UpdateAdditionalButtons()
        {
        }
    }
}
