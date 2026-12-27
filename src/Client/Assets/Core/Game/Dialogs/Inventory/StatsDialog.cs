// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StatsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Any.Addressable;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.Dialogs.Inventory.Containers;
using Assets.Core.Game.Dialogs.PlayerPerks;
using Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.Characters.Skins.Descriptions.View;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.Content;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.Description;
using Assets.Core.Models.Weapon.Views;
using Assets.Core.UI.Common.ResourceView;
using Assets.Core.UI.Common.ResourceView.Formatters;
using Client.UI.Common.ResourceView;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using LdoeClient.Models;
using Models.Unit;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class StatsDialog : DialogController, ICancelHandler, IEventSystemHandler
    {
        public InventoryUiController InventoryUiController;
        private IExperienceResource _experience;
        private IResource _moveSpeedModifier;
        private IResource _attackSpeedModifier;
        private StatsDialogDescription _description;
        private ConsumableResource _hungerResource;
        private ConsumableResource _defecateResource;
        private ConsumableResource _cleanlinessResource;
        private ConsumableResource _thirstResource;
        private IInventoryCell _weaponInventoryCell;
        private WeaponInventoryStack _weaponStack;
        private StatsContainer _statsContainer;
        private InventoryButtonsHandler _buttonsHandler;
        private CharacterModelView _characterModelView;
        private bool _inited;
        private CharacterContainer _uiCharacterContainer;
        private CharacterModel _playerCharacter;
        private GameObject _characterGo;
        private WeaponGenerationController _generator;
        private readonly List<WeaponGenerationView> _generationViews = new List<WeaponGenerationView>();
        private IResource _claimedPerkPointsResource;
        private readonly List<KeyValuePair<double, List<string>>> _perksAvailable = new List<KeyValuePair<double, List<string>>>();
        private EquipmentSkinIconController _skinIconController;
        private readonly IList<GameObject> _customPreviews = new List<GameObject>();
        private SimpleCancellationToken _shownCancellationToken;
        private SimpleCancellationToken _lifetimeCancellationToken;
        private Awaiter<Unit> _initAwaiter = new Awaiter<Unit>();
        private bool _isInitCompleted;
        private CharacterGenerationData _currentView;
        private CharacterGenerationData _desireView;
        private IAwaiter<Unit> _framesWaiter = CompletedAwaiter.Default<Unit>();
        private int _bodypartsUpdateVersion;
        private bool _isFrameModeTemporarilyReset;
        private bool _isReadyForShow;
        private bool _isApplicationPaused;
        private readonly Dictionary<string, ResourceViewController> _statControllers = new Dictionary<string, ResourceViewController>();
        private readonly Dictionary<string, IResource> _statResources = new Dictionary<string, IResource>();
        private readonly List<StatLabelComponent> _statComponents = new List<StatLabelComponent>();
        private const string _damageStatId = "damage";
        private const string _moveSpeedModifierStatId = "stat_ui_move_speed_modifier";
        private const string _attackSpeedModifierStatId = "stat_ui_attack_speed_modifier";
        private const int _statsDialogCacheVariant = 1;

        public override string DialogId
        {
            // PORTED_RVA: 0x5072b40
            get => "stats";
        }

        // PORTED_RVA: 0x5072b80
        protected override GameObject GetRoot()
        {
            return InventoryUiController.Container.InventoryUiGo;
        }

        // PORTED_RVA: 0x5072ba4
        protected override async void OnInit()
        {
            _lifetimeCancellationToken?.Cancel();
            SimpleCancellationToken lifetimeToken = new SimpleCancellationToken();
            _lifetimeCancellationToken = lifetimeToken;
            _shownCancellationToken?.Cancel();
            _shownCancellationToken = new SimpleCancellationToken();
            Awaiter<Unit> initAwaiter = new Awaiter<Unit>();
            _initAwaiter = initAwaiter;
            _isInitCompleted = false;

            try
            {
                _playerCharacter = Player.Character;
                ContentView contentView = Manager.References.ContentViews["stats_dialog"];
                _description = new StatsDialogDescription(string.Empty, contentView.ParamsNode);
                _statsContainer = InventoryUiController.Container.StatsContainer;
                _characterModelView = SceneController.CharacterModelView;

                await UpdateCharacterUiModel();
                if (lifetimeToken.IsCancelled || SceneController == null || _uiCharacterContainer == null)
                {
                    return;
                }

                _statsContainer.WaterLevelLabel.InitCache();
                _statsContainer.FoodLevelLabel.InitCache();
                _statsContainer.DefecateLevelLabel.InitCache();

                _experience = Player.Resources.Get<IExperienceResource>("experience");
                _claimedPerkPointsResource = Manager.Player.Resources[Manager.References.PlayerPerks.ClaimedPerkPointsResourceId];
                UpdateLevel();
                OnSetPlayerName(Player.Name);

                _defecateResource = _playerCharacter.Stats.Get<ConsumableResource>("defecate");
                UpdateDefecate(0);
                _cleanlinessResource = _playerCharacter.Stats.Get<ConsumableResource>("cleanliness");
                _hungerResource = _playerCharacter.Stats.Get<ConsumableResource>("hunger");
                UpdateHunger(0);
                _thirstResource = _playerCharacter.Stats.Get<ConsumableResource>("thirst");
                UpdateThirst(0);

                _statsContainer.HealthController.Init(Manager);
                _statsContainer.HealthController.AttachCharacter(Manager.Player.Character);

                foreach (ResourceViewDescription resDesc in Manager.References.StatsViewDescriptions.Values)
                {
                    if (!resDesc.ShowInStatsDialog)
                    {
                        continue;
                    }

                    StatLabelComponent prefab = resDesc.StatType == "resist" ? _statsContainer.ResistLabelPrefab : _statsContainer.StatLabelPrefab;
                    Transform parent = resDesc.StatType == "resist" ? _statsContainer.ResistContainer : _statsContainer.StatContainer;
                    StatLabelComponent statComponent = Instantiate(prefab, parent, false);

                    if (!_playerCharacter.Stats.TryGetValue(resDesc.StatId, out IResource resource))
                    {
                        Dictionary<string, object> emptyNode = new Dictionary<string, object>();
                        StaticResourceDescription staticDesc = new StaticResourceDescription(resDesc.StatId, emptyNode);
                        resource = new StaticResource(resDesc.StatId, staticDesc, emptyNode, null);
                    }

                    ResourceViewTooltipInfo tooltipInfo = new ResourceViewTooltipInfo(resDesc.TooltipCaption, resDesc.TooltipDescription, true);
                    IResourceViewFormatter formatter = resDesc.IsInteger
                        ? (IResourceViewFormatter)new SimpleResourceViewFormatter(tooltipInfo)
                        : new FloatResourceViewFormatter(tooltipInfo);

                    ResourceViewController controller = new ResourceViewController(Manager, statComponent, formatter, resource.AsStatProvider(), true);
                    controller.Activate();

                    _statControllers.Add(resDesc.StatId, controller);
                    _statResources.Add(resDesc.StatId, resource);
                    _statComponents.Add(statComponent);
                }

                _generator = SceneController.WeaponGeneration;
                _weaponInventoryCell = InventoryUiController.GetWeaponCell();
                if (!_weaponInventoryCell.IsEmpty())
                {
                    SetNewWeaponStackListening(_weaponInventoryCell.Stack);
                    GenerateWeapon();
                }

                _moveSpeedModifier = _playerCharacter.SpeedModifier;
                _attackSpeedModifier = _playerCharacter.Stats["attack_speed_modifier"];
                _skinIconController = new EquipmentSkinIconController(BodyPartTypes.BACKPACK, Manager, _statsContainer.BackpackPatternIcon);
                _skinIconController.Init();
                _statsContainer.SuitButtonController.Init(Manager);

                Attach();
                UpdateDamageStat();
                UpdateMoveSpeedStat();
                UpdateAttackSpeedStat();

                _inited = true;
                _isInitCompleted = true;
            }
            finally
            {
                initAwaiter.Complete(Unit.unit);
            }
        }

        // PORTED_RVA: 0x5072c4c
        private async IAwaiter<Unit> UpdateCharacterUiModel()
        {
            SimpleCancellationToken lifetimeToken = _lifetimeCancellationToken;
            if (!await WaitForPreviewSetupSafePoint(_shownCancellationToken, lifetimeToken))
            {
                return Unit.unit;
            }

            string prefabName = _playerCharacter.Stats["gender"].GetAmount() == 0.0
                ? "prefab_character_man_ui"
                : "prefab_character_woman_ui";

            BundleLoader loader = Manager.LoadManager.GetLoader(LoaderType.Character);
            GameObject prefab = null;
            for (int attempt = 0; attempt < 5 && prefab == null; attempt++)
            {
                if (!await WaitForPreviewSetupSafePoint(_shownCancellationToken, lifetimeToken))
                {
                    return Unit.unit;
                }

                prefab = loader.Get<GameObject>(prefabName);
                if (prefab == null && attempt < 4)
                {
                    await AsyncExtensions.WaitForFrames(1);
                }
            }

            if (lifetimeToken.IsCancelled)
            {
                return Unit.unit;
            }

            if (prefab == null)
            {
                if (IsShow)
                {
                    CloseDialog();
                }
                return Unit.unit;
            }

            ReleasePreviewBody();
            if (_characterGo != null)
            {
                if (_uiCharacterContainer != null)
                {
                    _uiCharacterContainer.AnimatorController.UnsetWeapon();
                }
                Destroy(_characterGo);
            }

            _characterGo = Instantiate(prefab, InventoryUiController.Container.StatsContainer.CharacterPlacer, false);
            _uiCharacterContainer = _characterGo.GetComponent<CharacterContainer>();
            _uiCharacterContainer.AnimatorController.Init(_playerCharacter, _playerCharacter.Gender);

            _shownCancellationToken?.Cancel();
            _shownCancellationToken = new SimpleCancellationToken();

            await UpdateBodyparts(true);
            if (!await WaitForPreviewSetupSafePoint(_shownCancellationToken, lifetimeToken))
            {
                return Unit.unit;
            }

            WeaponView weaponView = Manager.References.WeaponViews[_playerCharacter.Weapon.Id];
            await _uiCharacterContainer.AnimatorController.SetWeaponAsync(weaponView.PoolId, null, _playerCharacter.WeaponStack, true, 0, true, _shownCancellationToken);

            if (!lifetimeToken.IsCancelled && (_shownCancellationToken == null || !_shownCancellationToken.IsCancelled))
            {
                _statsContainer.PerksButton.Init(Manager);
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x5072d1c
        private void Attach()
        {
            _characterModelView.OnEquipmentChanged += OnEquipmentChanged;
            _characterModelView.WeaponUpdated += OnWeaponUpdated;
            _characterModelView.UpdateBodyParts += OnUpdateBodyParts;
            Player.OnSetPlayerName += OnSetPlayerName;
            _experience.LevelChanged += OnLevelChanged;
            _claimedPerkPointsResource.AmountChanged += OnPerkPointsChanged;
            _hungerResource.AmountChanged += OnHungerChanged;
            _thirstResource.AmountChanged += OnThirstChanged;
            _defecateResource.AmountChanged += OnDefecateChanged;
            _cleanlinessResource.AmountChanged += OnCleanlinessChanged;
            _weaponInventoryCell.StackRemoved += OnWeaponRemoved;
            _moveSpeedModifier.AmountChanged += MoveSpeedModifierOnChanged;
            _playerCharacter.MoveBlendChanged += OnMoveBlendChanged;
            _attackSpeedModifier.AmountChanged += AttackSpeedModifierOnChanged;
            _statsContainer.LevelUpButton.onClick.AddListener(OnLevelUp);
        }

        // PORTED_RVA: 0x5073404
        private void Detach()
        {
            _characterModelView.OnEquipmentChanged -= OnEquipmentChanged;
            _characterModelView.WeaponUpdated -= OnWeaponUpdated;
            _characterModelView.UpdateBodyParts -= OnUpdateBodyParts;
            Player.OnSetPlayerName -= OnSetPlayerName;
            _experience.LevelChanged -= OnLevelChanged;
            _claimedPerkPointsResource.AmountChanged -= OnPerkPointsChanged;
            _hungerResource.AmountChanged -= OnHungerChanged;
            _thirstResource.AmountChanged -= OnThirstChanged;
            _defecateResource.AmountChanged -= OnDefecateChanged;
            _cleanlinessResource.AmountChanged -= OnCleanlinessChanged;
            _weaponInventoryCell.StackRemoved -= OnWeaponRemoved;
            _moveSpeedModifier.AmountChanged -= MoveSpeedModifierOnChanged;
            _playerCharacter.MoveBlendChanged -= OnMoveBlendChanged;
            _attackSpeedModifier.AmountChanged -= AttackSpeedModifierOnChanged;
            _statsContainer.LevelUpButton.onClick.RemoveListener(OnLevelUp);
        }

        // PORTED_RVA: 0x5073afc
        private void AttachWeaponStack()
        {
            if (_weaponStack == null)
            {
                return;
            }

            _weaponStack.DurabilityChanged += OnWeaponDurabilityChanged;
            _weaponStack.SlotsChanged += OnWeaponSlotsChanged;
        }

        // PORTED_RVA: 0x5073c18
        private void DetachWeaponStack()
        {
            if (_weaponStack == null)
            {
                return;
            }

            _weaponStack.DurabilityChanged -= OnWeaponDurabilityChanged;
            _weaponStack.SlotsChanged -= OnWeaponSlotsChanged;
        }

        // PORTED_RVA: 0x5073d34
        private void OnUpdateBodyParts()
        {
            UpdateBodyparts();
        }

        // PORTED_RVA: 0x5073fa8
        private void OnLevelUp()
        {
            Manager.ModelView.DialogsModel.OverlayDialogs.Get<PerksDialog>("perks").Show();
        }

        // PORTED_RVA: 0x5074048
        private void OnEquipmentChanged(TagInventoryCell equipInventoryCell)
        {
            if (equipInventoryCell.Tag.Equals("weapon") || equipInventoryCell.Tag.Equals("quick") || equipInventoryCell.Tag.Equals("second_quick"))
            {
                UpdateCurrentWeaponAsync();
            }
            else
            {
                UpdateBodyparts();
            }
        }

        // PORTED_RVA: 0x5074134
        private async void UpdateCurrentWeaponAsync()
        {
            await UpdateCurrentWeaponForShowAsync();
        }

        // PORTED_RVA: 0x50741dc
        private async IAwaiter<Unit> UpdateCurrentWeaponForShowAsync()
        {
            SimpleCancellationToken lifetimeToken = _lifetimeCancellationToken;
            if (!await WaitForPreviewSetupSafePoint(_shownCancellationToken, lifetimeToken))
            {
                return Unit.unit;
            }

            if (_playerCharacter.Weapon == null)
            {
                return Unit.unit;
            }

            WeaponView weaponView = Manager.References.WeaponViews[_playerCharacter.Weapon.Id];
            _shownCancellationToken?.Cancel();
            _shownCancellationToken = new SimpleCancellationToken();

            if (!await WaitForPreviewSetupSafePoint(_shownCancellationToken, lifetimeToken))
            {
                return Unit.unit;
            }

            await _uiCharacterContainer.AnimatorController.SetWeaponAsync(weaponView.PoolId, null, _playerCharacter.WeaponStack, true, 0, true, _shownCancellationToken);

            if (!lifetimeToken.IsCancelled && (_shownCancellationToken == null || !_shownCancellationToken.IsCancelled))
            {
                SetNewWeaponStackListening(_playerCharacter.WeaponStack);
                UpdateCurrentWeapon(_playerCharacter.WeaponStack);
            }

            return Unit.unit;
        }

        // PORTED_RVA: 0x50742a8
        private async IAwaiter<bool> WaitForPreviewSetupSafePoint(SimpleCancellationToken cancellationToken, SimpleCancellationToken lifetimeCancellationToken)
        {
            await AsyncExtensions.WaitForFrames(1);
            await AsyncExtensions.WaitForConditionAsync(() => IsPreviewSetupCancelled(cancellationToken) || (!_isApplicationPaused && (Application.isBatchMode || Application.isFocused)));
            return !IsPreviewSetupCancelled(cancellationToken);
        }

        // PORTED_RVA: 0x50743a8
        private bool IsPreviewSetupCancelled(SimpleCancellationToken cancellationToken)
        {
            if (_lifetimeCancellationToken != null && _lifetimeCancellationToken.IsCancelled)
            {
                return true;
            }
            if (cancellationToken != null && cancellationToken.IsCancelled)
            {
                return true;
            }
            return _isInitCompleted && !IsShow;
        }

        // PORTED_RVA: 0x5073d3c
        private IAwaiter<Unit> UpdateBodyparts(bool force = false)
        {
            _desireView = GetPreviewView();
            if (!force && _currentView.Equals(_desireView))
            {
                return CompletedAwaiter.Default<Unit>();
            }

            if (_framesWaiter.IsCompleted)
            {
                SceneController.CharacterGeneration.ReleaseBody(_currentView, false);
                _bodypartsUpdateVersion++;
                _framesWaiter = UpdateBodypartsInternal(_bodypartsUpdateVersion);
            }

            return _framesWaiter;
        }

        // PORTED_RVA: 0x50743e4
        private CharacterGenerationData GetPreviewView()
        {
            CharacterGenerationData preview = new CharacterGenerationData(Manager, _characterModelView, false, true, true);
            preview.SetCacheVariant(_statsDialogCacheVariant);
            return preview;
        }

        // PORTED_RVA: 0x5074454
        private async IAwaiter<Unit> UpdateBodypartsInternal(int updateVersion)
        {
            DestroyPreviousCustomPreviews();
            if (updateVersion == _bodypartsUpdateVersion && _desireView.Clothes != null)
            {
                _currentView = _desireView;
                SceneController.CharacterGeneration.GenerateBody(_uiCharacterContainer.MeshRenderer, _currentView, true);
                if (updateVersion == _bodypartsUpdateVersion && (_shownCancellationToken == null || !_shownCancellationToken.IsCancelled))
                {
                    CreateCustomPreviewForAllSkins();
                }
            }
            return Unit.unit;
        }

        // PORTED_RVA: 0x507452c
        private void DestroyPreviousCustomPreviews()
        {
            foreach (GameObject preview in _customPreviews)
            {
                Destroy(preview);
            }
            _customPreviews.Clear();
        }

        // PORTED_RVA: 0x5074870
        private void CreateCustomPreviewForAllSkins()
        {
            foreach (CharacterSkin skin in _characterModelView.SkinsView.EquipedSkins)
            {
                CreateCustomPreviewObject(skin.ViewDescription, _uiCharacterContainer.AnimatorController.CustomBackpackTransform);
            }
        }

        // PORTED_RVA: 0x5074b58
        private void CreateCustomPreviewObject(ICharacterSkinViewDescription skinView, Transform parentTransform)
        {
            if (skinView.CustomSkinPreviewSettings.IsEmpty)
            {
                return;
            }

            GameObject prefab = Manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(skinView.CustomSkinPreviewSettings.PrefabId);
            GameObject preview = Instantiate(prefab, parentTransform);
            preview.transform.localPosition += skinView.CustomSkinPreviewSettings.PositionOffset;
            preview.transform.localRotation = Quaternion.Euler(skinView.CustomSkinPreviewSettings.RotationOffset);
            _customPreviews.Add(preview);
        }

        // PORTED_RVA: 0x507508c
        private void UpdateThirst(int state)
        {
            _statsContainer.WaterLevelLabel.SetAmount((int)(_thirstResource.Maximum - _thirstResource.GetAmount()), state > 0);
        }

        // PORTED_RVA: 0x507511c
        private void OnThirstChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateThirst(-(int)(newValue - oldValue));
        }

        // PORTED_RVA: 0x5075140
        private void UpdateHunger(int state)
        {
            _statsContainer.FoodLevelLabel.SetAmount((int)(_hungerResource.Maximum - _hungerResource.GetAmount()), state > 0);
        }

        // PORTED_RVA: 0x50751d0
        private void OnHungerChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateHunger(-(int)(newValue - oldValue));
        }

        // PORTED_RVA: 0x50751f4
        private void UpdateDefecate(int state)
        {
            _statsContainer.DefecateLevelLabel.SetAmount((int)(_defecateResource.Maximum - _defecateResource.GetAmount()), state > 0);
        }

        // PORTED_RVA: 0x5075284
        private void UpdateCleanliness(int state)
        {
        }

        // PORTED_RVA: 0x5075288
        private void OnDefecateChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateDefecate(-(int)(newValue - oldValue));
        }

        // PORTED_RVA: 0x50752ac
        private void OnCleanlinessChanged(IResource resource, double oldValue, double newValue)
        {
        }

        // PORTED_RVA: 0x50752b0
        private void SetNewWeaponStackListening(IInventoryStack stack)
        {
            if (stack is WeaponInventoryStack weaponStack && _weaponStack != weaponStack)
            {
                DetachWeaponStack();
                _weaponStack = weaponStack;
                AttachWeaponStack();
            }
        }

        // PORTED_RVA: 0x507535c
        private void MoveSpeedModifierOnChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateMoveSpeedStat();
        }

        // PORTED_RVA: 0x50754f4
        private void OnMoveBlendChanged()
        {
            UpdateMoveSpeedStat();
        }

        // PORTED_RVA: 0x50754f8
        private void AttackSpeedModifierOnChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateAttackSpeedStat();
        }

        // PORTED_RVA: 0x5075684
        private void OnWeaponRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            DetachWeaponStack();
            _weaponStack = null;
            UpdateDamageStat();
            UpdateAttackSpeedStat();
        }

        // PORTED_RVA: 0x5075898
        private void OnWeaponDurabilityChanged(IDurabilityInventoryStack stack, int oldDurability, int newDurability)
        {
            UpdateDamageStat();
        }

        // PORTED_RVA: 0x507589c
        private void OnWeaponSlotsChanged(WeaponInventoryStack stack)
        {
            GenerateWeapon();
            UpdateDamageStat();
            UpdateAttackSpeedStat();
        }

        // PORTED_RVA: 0x50758a0
        private void UpdateCurrentWeapon(IInventoryStack stack)
        {
            GenerateWeapon();
            UpdateDamageStat();
            UpdateAttackSpeedStat();
        }

        // PORTED_RVA: 0x50756b4
        private void UpdateDamageStat()
        {
            if (!_statResources.TryGetValue(_damageStatId, out IResource damageStat))
            {
                return;
            }

            int damage = StatsCalculatorHelper.GetWeaponDamageInt(_playerCharacter, _playerCharacter.Weapon, _playerCharacter.WeaponStack, StatsCalculatorHelper.GetWeaponAttackArguments(_playerCharacter));
            if ((int)damageStat.GetAmount() != damage)
            {
                damageStat.SetAmount(damage);
            }
        }

        // PORTED_RVA: 0x5075360
        private void UpdateMoveSpeedStat()
        {
            if (_statResources.TryGetValue(_moveSpeedModifierStatId, out IResource moveSpeedStat))
            {
                int moveSpeed = StatsCalculatorHelper.GetMoveSpeed(_playerCharacter);
                if ((int)moveSpeedStat.GetAmount() != moveSpeed)
                {
                    moveSpeedStat.SetAmount(moveSpeed);
                }
            }
        }

        // PORTED_RVA: 0x50754fc
        private void UpdateAttackSpeedStat()
        {
            if (_statResources.TryGetValue(_attackSpeedModifierStatId, out IResource attackSpeedStat))
            {
                float attackSpeed = StatsCalculatorHelper.GetAttackSpeedCalculated(_playerCharacter);
                if (attackSpeed != (float)attackSpeedStat.GetAmount())
                {
                    attackSpeedStat.SetAmount(attackSpeed);
                }
            }
        }

        // PORTED_RVA: 0x5075bc4
        private void OnWeaponUpdated()
        {
            if (_weaponStack == null)
            {
                return;
            }

            GenerateWeapon();
            UpdateDamageStat();
            UpdateAttackSpeedStat();
        }

        // PORTED_RVA: 0x50758c0
        private void GenerateWeapon()
        {
            _generationViews.Clear();
            if (_weaponStack == null)
            {
                return;
            }

            EquipmentController currentWeapon = _uiCharacterContainer.AnimatorController.CurrentWeapon;
            if (currentWeapon == null)
            {
                return;
            }

            _generationViews.Add(currentWeapon.WeaponContainer.WeaponGenerationView);
            List<KeyValuePair<WeaponGenerationView, bool>> views = System.Linq.Enumerable.ToList(
                System.Linq.Enumerable.Select(_generationViews, generationView => new KeyValuePair<WeaponGenerationView, bool>(generationView, true)));
            WeaponView weaponView = Manager.References.WeaponViews[_playerCharacter.Weapon.Id];
            _generator.GenerateWeaponAsync(views, new WeaponGenerationData(Manager.Player.Character, _weaponStack, weaponView.UiMaterialAddressablePath));
        }

        // PORTED_RVA: 0x5075bd4
        private void UpdateLevel()
        {
            if (!IsShow)
            {
                return;
            }

            int level = _experience.CurrentLevelIndex + 1;
            _statsContainer.LevelNumberLabel.text = level < 10 ? "0" + level.ToString() : level.ToString();
            bool showLevelUp = NeedsShowLevelUp();
            _statsContainer.LevelUpButtonGo.SetSafeActive(showLevelUp);
            _statsContainer.PerksButton.RootGo.SetSafeActive(!showLevelUp);
        }

        // PORTED_RVA: 0x5076038
        private void OnLevelChanged(IResource resource, int oldValue, int newValue)
        {
            UpdateLevel();
        }

        // PORTED_RVA: 0x5075d50
        private bool NeedsShowLevelUp()
        {
            double points = Manager.References.Amounts[Manager.References.PlayerPerks.PointsAmountId].Amount.Generate(Player, Player.Context.Arguments);
            if (points <= 0.0)
            {
                return false;
            }

            PlayerPerksHelper.GetAvailablePerkIds(Manager.Player, Manager.Player.Perks, _perksAvailable);
            int availableCount = _perksAvailable.Count;
            _perksAvailable.Clear();
            if (availableCount <= 0)
            {
                return false;
            }

            return _description.LevelUpAvailable.Check(Player, Player.Context.Arguments);
        }

        // PORTED_RVA: 0x507603c
        private void OnPerkPointsChanged(IResource resource, double oldvalue, double newvalue)
        {
            UpdateLevel();
        }

        // PORTED_RVA: 0x5076040
        private void OnSetPlayerName(string newName)
        {
            if (Player.Context.SyncModels.UserModel.IsBattleTagExist)
            {
                IUserModel userModel = Player.Context.SyncModels.UserModel;
                _statsContainer.NameLabel.text = Utils.TextHelper.NoParseBattleTag(userModel.TagName, userModel.TagIndex, "#747471");
            }
            else
            {
                _statsContainer.NameLabel.text = Utils.TextHelper.NoParseText(newName);
            }
        }

        // PORTED_RVA: 0x50762e8
        protected override async void OnShow()
        {
            _isApplicationPaused = false;
            _isFrameModeTemporarilyReset = false;
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            if (_statsContainer != null)
            {
                _statsContainer.Root.SetActive(false);
            }
            KeepLocationVisibleUntilDialogReady();

            await _initAwaiter;
            if (IsShowAborted())
            {
                return;
            }

            if (!_isInitCompleted)
            {
                CloseDialog();
                return;
            }

            _isReadyForShow = true;
            OnSetPlayerName(Player.Name);
            InventoryUiController.Show();
            InventoryUiController.Container.CloseButton.onClick.AddListener(CloseDialog);
            SetInventoryRaycastsBlocked(true);
            InventoryUiController.Container.TakeAllButton?.SetActive(false);
            InventoryUiController.Container.MergeButton?.SetActive(false);
            InventoryUiController.Container.PutAllButton?.SetActive(false);
            InventoryUiController.Container.VipButton?.SetActive(false);
            UpdateLevel();
            InventoryUiController.Container.InventoryUiGo.SetActive(true);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(true);
            ResetStatLabels();
            _statsContainer.Root.SetActive(true);

            await PrepareDialogForShowAsync();
            if (IsShowAborted())
            {
                return;
            }

            if (IsPreviewSetupCancelled(_shownCancellationToken))
            {
                CloseDialog();
                return;
            }

            _buttonsHandler = new InventoryStatsButtonsHandler(Manager, SceneController, InventoryUiController, UiController, new InventoryButtonsHandlerLootInventoriesParams(_playerCharacter.Equip));
            SetInventoryRaycastsBlocked(false);
            _uiCharacterContainer.AnimatorController.UpdateMovementMode();
            _uiCharacterContainer.AnimatorController.SetWeaponIK(false);
            Manager.Context.InputModel.General.Inventory.ButtonUpEventSource.Callback += OnCancel;

            if (_isFrameModeTemporarilyReset)
            {
                Manager.ModelView.UiFrameModelView.SetFrameMode(DialogDescription.IsDrawOnlyUpperUi, DialogDescription.IsSetUiCameraMode);
                _isFrameModeTemporarilyReset = false;
            }

            SetActiveCameraDrag(false);
            SceneController.SetEnableFog(false);
            UpdateLevel();
            UpdateDamageStat();
            UpdateMoveSpeedStat();
            UpdateAttackSpeedStat();
        }

        // PORTED_RVA: 0x5076390
        private bool IsShowAborted()
        {
            return !IsShow || _buttonsHandler != null;
        }

        // PORTED_RVA: 0x50763b0
        private void SetInventoryRaycastsBlocked(bool blocked)
        {
            InventoryUiController.Container.RootCanvasGroup.blocksRaycasts = !blocked;
        }

        // PORTED_RVA: 0x50763e4
        private async IAwaiter<Unit> PrepareDialogForShowAsync()
        {
            _shownCancellationToken = new SimpleCancellationToken();
            await UpdateCharacterUiModel();
            if (!IsShow)
            {
                return Unit.unit;
            }

            await UpdateCurrentWeaponForShowAsync();
            return Unit.unit;
        }

        // PORTED_RVA: 0x50764ac
        private async void KeepLocationVisibleUntilDialogReady()
        {
            await AsyncExtensions.WaitForFrames(1);
            if (IsShow && !_isReadyForShow)
            {
                Manager.ModelView.UiFrameModelView.ResetFrameMode();
                _isFrameModeTemporarilyReset = true;
            }
        }

        // PORTED_RVA: 0x5076554
        protected override void OnHide()
        {
            _isFrameModeTemporarilyReset = false;
            _isReadyForShow = false;
            _shownCancellationToken?.Cancel();
            SetActiveCameraDrag(true);
            SceneController.SetEnableFog(true);
            ResetStatLabels();
            InventoryUiController.Hide();
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            _buttonsHandler?.Dispose();
            _buttonsHandler = null;
            SetInventoryRaycastsBlocked(false);
            InventoryUiController.HideTooltip();
            InventoryUiController.Container.InventoryUiGo.SetActive(false);
            InventoryUiController.Container.BackpackSlotsController.Container.Root.SetActive(false);
            Manager.Context.InputModel.General.Inventory.ButtonUpEventSource.Callback -= OnCancel;
            _statsContainer.Root.SetActive(false);
        }

        // PORTED_RVA: 0x5076864
        protected override void OnNativeReturn()
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x50767e4
        private void ResetStatLabels()
        {
            if (!_isInitCompleted)
            {
                return;
            }

            _statsContainer.HealthController.Reset();
            _statsContainer.WaterLevelLabel.Reset();
            _statsContainer.FoodLevelLabel.Reset();
            _statsContainer.DefecateLevelLabel.Reset();
        }

        // PORTED_RVA: 0x507686c
        public void OnCancel(BaseEventData eventData)
        {
            CloseDialog();
        }

        // PORTED_RVA: 0x5076874
        protected override void OnDispose()
        {
            _lifetimeCancellationToken?.Cancel();
            _shownCancellationToken?.Cancel();
            ReleasePreviewBody();

            if (_inited)
            {
                Detach();
                DetachWeaponStack();
                ResetStatLabels();
                _skinIconController.Dispose();
                _statsContainer.SuitButtonController.Dispose();
                _statsContainer.HealthController.Dispose();

                foreach (ResourceViewController controller in _statControllers.Values)
                {
                    controller.Deactivate();
                }

                foreach (StatLabelComponent component in _statComponents)
                {
                    Destroy(component.gameObject);
                }

                _statComponents.Clear();
                _statControllers.Clear();
                _statResources.Clear();
                _inited = false;
            }

            _shownCancellationToken?.Cancel();
            DestroyPreviousCustomPreviews();
            InventoryUiController.Container.CloseButton.onClick.RemoveListener(CloseDialog);
            _buttonsHandler?.Dispose();
            _buttonsHandler = null;

            EquipmentController currentWeapon = _uiCharacterContainer == null ? null : _uiCharacterContainer.AnimatorController.CurrentWeapon;
            if (currentWeapon != null && currentWeapon.CachedGo != null)
            {
                currentWeapon.Dispose();
            }

            _statsContainer.PerksButton.Dispose();
        }

        // PORTED_RVA: 0x5076d90
        private void ReleasePreviewBody()
        {
            _bodypartsUpdateVersion++;
            _shownCancellationToken?.Cancel();
            DestroyPreviousCustomPreviews();

            CharacterGenerationController charGen = SceneController?.CharacterGeneration;
            if (_currentView.Clothes != null && charGen != null)
            {
                charGen.ReleaseBody(_currentView, true);
            }

            _desireView = default;
            _currentView = default;
            _framesWaiter = CompletedAwaiter.Default<Unit>();
        }

        // PORTED_RVA: 0x5076f74
        private void OnApplicationPause(bool pause)
        {
            _isApplicationPaused = pause;
        }

        // PORTED_RVA: 0x5076f7c
        public StatsDialog()
        {
        }
    }
}
