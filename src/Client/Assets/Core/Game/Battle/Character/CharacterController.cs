// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using Assets.Core.Any;
using Assets.Core.Any.Addressable;
using Assets.Core.Any.BattlerHud;
using Assets.Core.Any.HpHud;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Character.ExtensionCharacterControllers;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Game.Battle.Location;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects;
using Assets.Core.Game.Battle.Location.MiniMap;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Manager.Audio;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Audio;
using Assets.Core.Models.Avatar;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Avatar.View.AvatarDeathAnimations;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DragBoxObjects.Views;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Location;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Assets.Core.Models.Weapon;
using Assets.Core.Models.Weapon.Views;
using Client.Game.Battle.Location.Roads;
using Client.Models.References;
using Core.Game.Battle.Builder;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using Models.Unit;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Game.Battle.Character
{
    public class CharacterController : ControllerBase, ILocationObjectTargetController
    {
        public readonly Selection<CharacterController> Target = new Selection<CharacterController>();
        public CharacterContainer CharacterContainer;
        private const float DefaultMoveSlopeLimit = 35f;
        private static readonly float SlopeRisePerMeter = Mathf.Tan(DefaultMoveSlopeLimit * Mathf.Deg2Rad);
        protected GameManager _manager;
        private Quaternion _currentRotation = Quaternion.identity;
        private Quaternion _targetRotation = Quaternion.identity;
        protected BattleController _battleController;
        private float _targetSpeed;
        protected IResource _health;
        private float _bootsSpeed;
        private IInventoryCell _weaponCell;
        private AvatarDescription _avatarDescription;
        protected AvatarViewDescription _avatarViewDescription;
        private IState _stealthState;
        private IState _atvIncomingState;
        private IActionDescription _stealthOnAction;
        private IActionDescription _stealthOffAction;
        private const string WeaponBrokenNotify = "notify_weapon_broken";
        private const string DoorPassArea = "DoorPass";
        private const float MoveRotationThreshold = 0.01f;
        private bool _disposed;
        private Coroutine _idleSound;
        private int _propertyName;
        protected bool _inited;
        private CharacterStatusController _characterStatus;
        [SerializeField]
        private float _rotationSpeedModifier = 10f;
        [SerializeField]
        private Vector3 _startOffset = new Vector3(0f, 0.2f, 0f);
        private readonly List<IInventoryCell> _dragBoxCells = new List<IInventoryCell>();
        private bool _skipNextDragBoxDropAnimation;
        private int _layers;
        private PaintObject _paintObject;
        private Stack<StepSoundView> _stepSounds;
        private bool _itemMorph;
        private CharacterControllerEffects _effectsController;
        private bool _followDeathPoint;
        private MainUiHudBattlerController _mainUiHudBattlerController;
        private readonly List<ICharacterExtension> _extensionControllers = new List<ICharacterExtension>();
        private UiHpHudManager _hudsManager;
        private ComponentsObjectController _locationObjectController;
        private string _defaultSoundEnvironment;
        private static readonly int DissolveTex = Shader.PropertyToID("_DissolveTex");
        private static readonly int DissolveMode = Shader.PropertyToID("_DissolveMode");
        private string _weaponKey;
        private CharacterWeaponBreakController _characterWeaponBreakController;
        protected SimpleCancellationToken _cancellationToken = new SimpleCancellationToken();
        private Vector3 _lastPosition = Vector3.positiveInfinity;

        // PORTED_RVA: 0x4ba42d0
        // PORTED_RVA: 0x4ba4380
        public event Action<CharacterController> StartPositionSet;

        // PORTED_RVA: 0x4ba4430
        // PORTED_RVA: 0x4ba44e0
        public event Action<CharacterController> OnDead;

        // PORTED_RVA: 0x4ba4590
        // PORTED_RVA: 0x4ba4640
        public event Action<bool, float> TransparencyEvent;

        // PORTED_RVA: 0x4ba46f0
        public AvatarViewDescription AvatarViewDescription => _avatarViewDescription;

        // PORTED_RVA: 0x4ba46f8
        // PORTED_RVA: 0x4ba4700
        public CharacterModel Model { get; private set; }

        // PORTED_RVA: 0x4ba4708
        // PORTED_RVA: 0x4ba4710
        public CharacterModelView ModelView { get; private set; }

        // PORTED_RVA: 0x4ba4718
        // PORTED_RVA: 0x4ba4720
        public bool IsCinematic { get; set; }

        // PORTED_RVA: 0x4ba4728
        // PORTED_RVA: 0x4ba4730
        public TargetCheckerController<IUseTargetController> UseTargetChecker { get; private set; }

        // PORTED_RVA: 0x4ba4738
        // PORTED_RVA: 0x4ba4740
        public TargetCheckerController<IEnemyTargetController> EnemyTargetChecker { get; private set; }

        // PORTED_RVA: 0x4ba4748
        // PORTED_RVA: 0x4ba4750
        public bool IsDead { get; private set; }

        // PORTED_RVA: 0x4ba4758
        public bool IsExistOnBattle => _inited && _battleController.Characters.ContainsKey(Model);

        // PORTED_RVA: 0x4ba4828
        // PORTED_RVA: 0x4ba4830
        public bool StartPositionIsSet { get; private set; }

        // PORTED_RVA: 0x4ba4838
        public ILocationObject LocationObject => Model;

        // PORTED_RVA: 0x4ba4840
        // PORTED_RVA: 0x4ba4848
        public bool IsHomeBuilder { get; private set; }

        // PORTED_RVA: 0x4ba4850
        public float CurrentSpeed => Model.CurrentSpeed;

        // PORTED_RVA: 0x4ba4868
        private bool IsGroundingDisabled => _avatarDescription.Tags.Contains("disable_grounding");

        // PORTED_RVA: 0x4ba48d8
        public void Init(GameManager manager, BattleController battleController, CharacterModel model)
        {
            _manager = manager;
            _battleController = battleController;
            IsHomeBuilder = _battleController.Location.Description.IsHomeBuilder;
            _hudsManager = new UiHpHudManager(_manager);
            Model = model;
            Model.HidingObjectsDataInstance.Init();
            Model.RestoreDynamicStats();
            _propertyName = Shader.PropertyToID("_Dissolve");
            AttachBounds();
            StartPositionIsSet = false;
            Model.OnChangeUpdatePosition += OnChangeUpdatePosition;
            Model.OnChangePosition += OnChangePosition;
            Model.OnChangeRotation += OnChangeRotation;
            Model.OnHit += OnHit;
            Model.OnCharacterLookAngleChange += OnCharacterLookAngleChange;
            ModelView = new CharacterModelView(_manager.Player.Context, Model);
            _avatarDescription = Model.AvatarDescription;
            _avatarViewDescription = manager.References.AvatarsView[_avatarDescription.Id];
            CharacterContainer.AnimatorController.Init(_manager.LoadManager, Model, _avatarViewDescription, Model.Gender);
            if (_avatarViewDescription.UseBattlerHpBarRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                _mainUiHudBattlerController = _manager.CacheManager.Take<MainUiHudBattlerController>(CacheType.Object, "battler_hp_bar");
                _mainUiHudBattlerController.Init(_manager, Model, _avatarViewDescription);
            }

            _stepSounds = new Stack<StepSoundView>();
            _defaultSoundEnvironment = _battleController.LocationController.ViewDescription.TypeLocation;
            _stepSounds.Push(_manager.References.SoundEnvironmentZones.NamesCache[_defaultSoundEnvironment].SoundsSets[_avatarViewDescription.StepSounds].StepSoundView);

            if (_avatarViewDescription.LeaveTrails.Check(Model, Model.Context.Arguments)
                && _battleController.LocationController.RoadsController.Description.CanCharacterLeaveTrails.Check(Model, Model.Context.Arguments))
            {
                _paintObject = CachedGo.AddComponent<PaintObject>();
                _paintObject.Init(_battleController.LocationController.RoadsController, _manager.References.TraceDescriptions[_avatarDescription.TraceDescriptionIntId]);
            }

            if (Model.DragBox.CellsCount() > 0)
            {
                foreach (IInventoryCell cell in Model.DragBox.Cells)
                {
                    cell.StackAdded += OnDragBoxStackAdded;
                    cell.StackRemoved += OnDragBoxStackRemoved;
                    _dragBoxCells.Add(cell);
                    if (!cell.IsEmpty())
                    {
                        OnDragBoxStackAdded(cell, cell.Stack);
                    }
                }
            }

            Model.DragBox.InventoryAdded += OnDragBoxInventoryAdded;
            Model.DragBox.InventoryRemoved += OnDragBoxInventoryRemoved;

            _weaponCell = ModelView.GetEquipCell("weapon");
            _weaponCell.StackAdded += OnWeaponAdded;
            _weaponCell.StackRemoved += OnWeaponRemoved;
            WeaponStatusListening(_weaponCell.Stack);
            UpdateCurrentWeapon(false, true, true);

            _characterWeaponBreakController = new CharacterWeaponBreakController(Model, _weaponCell);
            _characterWeaponBreakController.Activate();

            _health = Model.Stats["health"];
            _health.AmountChanged += OnHealthChanged;

            _stealthOnAction = References.Instance.Actions["stealth_switch_on"];
            _stealthOffAction = References.Instance.Actions["stealth_switch_off"];
            _atvIncomingState = Model.States["atv_incoming"];
            _stealthState = Model.States["player_stealth"];
            _stealthState.Changed += OnStealthStateChanged;

            foreach (PhysicalCollisionController collisionController in CharacterContainer.PhysicalCollisionControllers)
            {
                collisionController.Init(Model);
                collisionController.OnPreEnter += OnPhysicsPreEnter;
                collisionController.OnEnter += OnPhysicsEnter;
                collisionController.OnStay += OnPhysicsStay;
                collisionController.OnExit += OnPhysicsExit;
            }

            CharacterContainer.UseMarckController.Init(_battleController.BattleContext, this);
            CharacterContainer.EnemyMarckController.Init(_battleController.BattleContext, this);

            UseTargetChecker = new TargetCheckerController<IUseTargetController>(_manager, _battleController.UseTargetController, Model, CharacterContainer.UseMarckController);
            UseTargetChecker.OnVisionChange += OnUseTargetChange;
            EnemyTargetChecker = new TargetCheckerController<IEnemyTargetController>(_manager, _battleController.EnemyTargetController, Model, CharacterContainer.EnemyMarckController);
            EnemyTargetChecker.OnVisionChange += OnEnemyTargetChange;

            if (CharacterContainer.DoorTriggerController != null)
            {
                CharacterContainer.DoorTriggerController.Init(_manager, this);
            }

            AttachDoorOpenerMarker();

            if (CharacterContainer.MiniMapIconCustom != null)
            {
                CharacterContainer.MiniMapIconCustom.SetActive(false);
            }

            if (CharacterContainer.MiniMapIconLoot != null)
            {
                CharacterContainer.MiniMapIconLoot.SetActive(false);
            }

            if (CharacterContainer.MiniMapIconTombstone != null)
            {
                CharacterContainer.MiniMapIconTombstone.SetActive(false);
            }

            if (CharacterContainer.TextName != null)
            {
                CharacterContainer.TextName.enabled = !_avatarViewDescription.HideName;
                CharacterContainer.TextName.text = Model.Name;
            }

            if (_health.GetAmount() <= 0.0)
            {
                SetStartPosition(true);
                Kill(Vector3.back, null, 0, true);
            }

            OnInit();

            if (!IsDead)
            {
                _idleSound = StartCoroutine(IdleSound());
                if (_avatarViewDescription.MovementMode.Count > 0)
                {
                    int index = UnityEngine.Random.Range(0, _avatarViewDescription.MovementMode.Count);
                    CharacterContainer.AnimatorController.SetMoveModes(_avatarViewDescription.MovementMode[index], 4);
                }
            }

            if (CharacterContainer.UrinePixelate != null)
            {
                CharacterContainer.UrinePixelate.enabled = false;
            }

            Model.Animated += OnAnimated;
            Model.AnimationStopped += OnAnimationStopped;
            Model.AnimatorSetInteger += OnAnimatorSetInteger;
            Model.ToolSet += OnToolSet;
            Model.Talk += OnTalk;
            Model.OnSoundPlay += OnSoundPlay;

            _characterStatus = new CharacterStatusController(_manager, this);
            _characterStatus.Init();

            _layers = (1 << LayerMask.NameToLayer("AttackCollider")) | (1 << LayerMask.NameToLayer("Obstacle"));

            if (_manager.Player.Resources["bunker_a_hardmode"].GetAmount() > 0.0 && _itemMorph)
            {
                string skinId = null;
                string nameId = null;
                foreach (KeyValuePair<string, MorphDescriptionView> triggerSkin in _avatarViewDescription.TriggerSkins)
                {
                    if (_battleController.Location.CheckTrigger(triggerSkin.Key))
                    {
                        skinId = triggerSkin.Value.SkinId;
                        nameId = triggerSkin.Value.NameId;
                    }
                }

                if (CharacterContainer.SkinSwitcher != null && !string.IsNullOrEmpty(skinId))
                {
                    CharacterContainer.SkinSwitcher.SwitchTexture(skinId);
                }

                if (!string.IsNullOrEmpty(nameId))
                {
                    Model.SetName(nameId);
                }

                Model.States.Activate("hardmode");
            }

            Model.PartPosition.AddUpdater(GetPartPosition);
            Model.PartRotation.AddUpdater(GetPartRotation);
            Model.WeaponSwitched += OnDefaultWeaponSwitched;
            Model.Inventories.InventoryChanged += OnInventoryChanged;

            _effectsController = new CharacterControllerEffects();
            _effectsController.Init(manager, this);

            if (_avatarViewDescription.IsRare)
            {
                CharacterContainer.AnimatorController.SetAsElite(_manager.References.RareAvatarColors.GetRimColor(Model.AvatarDescription.Id));
            }

            InitCustomMapIcon();

            foreach (ExtensionControllerDescription extensionDesc in _avatarViewDescription.ExtensionControllers)
            {
                if (extensionDesc.Check(_battleController.BattleContext, Model))
                {
                    ICharacterExtension extension = FactoryManager.Factory.Build<ICharacterExtension>(extensionDesc.Type, _manager, _battleController, this, extensionDesc);
                    extension.Activate();
                    _extensionControllers.Add(extension);
                }
            }

            _locationObjectController = new ComponentsObjectController(CharacterContainer, Model, _battleController.BattleContext);
            _locationObjectController.Init();

            if (_avatarViewDescription.Breath)
            {
                SfxInstanceController breathSfx = CharacterContainer.BreathSfx;
                if (breathSfx != null)
                {
                    breathSfx.Stop(0f);
                    if (_battleController.LocationController.ViewDescription.Breath)
                    {
                        breathSfx.Play(null);
                    }
                }
            }

            Model.AvatarDescription.InitOnLocationReward.Award(Model, Model.Context.Arguments);
            _inited = true;
        }

        // PORTED_RVA: 0x4ba86a8
        private Bounds OnUpdateBounds()
        {
            return GetBounds();
        }

        // PORTED_RVA: 0x4ba86e0
        protected virtual Bounds GetBounds()
        {
            Bounds bounds = CharacterContainer.GetBounds();
            Vector3 position = CharacterContainer.DeathTransfrom.position;
            return new Bounds(new Vector3(position.x, 0f, position.z), bounds.size);
        }

        // PORTED_RVA: 0x4ba8428
        private void InitCustomMapIcon()
        {
            string label = _avatarViewDescription.CustomMapIcon.GetLabel(Model, Model.Context.Arguments);
            if (string.IsNullOrEmpty(label))
            {
                return;
            }

            GameObject prefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>(label);
            CharacterContainer.MiniMapIconCustom = UnityEngine.Object.Instantiate(prefab, CharacterContainer.Transfrom);
            if (CharacterContainer.MiniMapIconLive != null)
            {
                MinimapIconController customIcon = CharacterContainer.MiniMapIconCustom.AddComponent<MinimapIconController>();
                MinimapIconController liveIcon = CharacterContainer.MiniMapIconLive.GetComponent<MinimapIconController>();
                customIcon.Copy(liveIcon);
                customIcon.GameObject = CharacterContainer.MiniMapIconCustom;
                CharacterContainer.MiniMapIconLive.SetActive(false);
                CharacterContainer.MiniMapIconCustom.SetActive(!IsDead);
            }
        }

        // PORTED_RVA: 0x4ba8764
        private bool OnPhysicsExit(ILocationObject owner)
        {
            return Model.CallExit(owner);
        }

        // PORTED_RVA: 0x4ba877c
        private void OnInventoryChanged(IInventories inventories)
        {
            if (IsDead)
            {
                UpdateMiniMapIcon(!Model.Inventories.IsEmpty());
            }
        }

        // PORTED_RVA: 0x4ba8934
        private bool OnPhysicsPreEnter(ILocationObject owner)
        {
            return Model.CallPreEnter(owner);
        }

        // PORTED_RVA: 0x4ba894c
        private bool OnPhysicsEnter(ILocationObject owner)
        {
            return Model.CallEnter(owner);
        }

        // PORTED_RVA: 0x4ba8964
        private bool OnPhysicsStay(ILocationObject owner)
        {
            return Model.CallStay(owner);
        }

        // PORTED_RVA: 0x4ba897c
        public void DetachBounds()
        {
            Model.GetProperty<ActualProperty<Bounds>>("bounds").UpdateProperty -= OnUpdateBounds;
        }

        // PORTED_RVA: 0x4ba7840
        public void AttachBounds()
        {
            Model.GetProperty<ActualProperty<Bounds>>("bounds").UpdateProperty += OnUpdateBounds;
        }

        // PORTED_RVA: 0x4ba7b5c
        private void AttachDoorOpenerMarker()
        {
            GameObject trigger = CharacterContainer.CharacterTrigger;
            if (trigger == null || trigger.TryGetComponent<DoorOpenerMarker>(out _))
            {
                return;
            }

            int area = NavMesh.GetAreaFromName(DoorPassArea);
            if (area >= 0 && (_avatarDescription.AreaMask & (1 << area)) != 0)
            {
                trigger.AddComponent<DoorOpenerMarker>();
            }
        }

        // PORTED_RVA: 0x4ba8a58
        private void OnEnemyTargetChange(IEnemyTargetController targetController)
        {
            SetEnemyTarget(targetController?.LocationObject);
        }

        // PORTED_RVA: 0x4ba8b1c
        private void SetEnemyTarget(ILocationObject target)
        {
            Model.EnemyTarget.Item = target;
        }

        // PORTED_RVA: 0x4ba8b7c
        public void SetUseTarget(ILocationObject target)
        {
            Model.UseTarget.Item = target;
        }

        // PORTED_RVA: 0x4ba8bdc
        private void OnUseTargetChange(IUseTargetController targetController)
        {
            SetUseTarget(targetController?.LocationObject);
        }

        // PORTED_RVA: 0x4ba8ca0
        public void DropCharacterFromLocation()
        {
            OnCharacterLeaveLocation();
        }

        // PORTED_RVA: 0x4ba8cac
        private void OnCharacterLookAngleChange(Vector3 targetRotation)
        {
            if (Mathf.Abs(targetRotation.y - Model.Rotation.y) >= 60f)
            {
                targetRotation = Model.Rotation;
            }

            CharacterContainer.AnimatorController.SetGlobalLookAngle(targetRotation);
        }

        // PORTED_RVA: 0x4ba8d38
        private void OnDefaultWeaponSwitched(bool urgentWeaponSet = true)
        {
            WeaponView weaponView = _manager.References.WeaponViews[Model.Weapon.Id];
            bool generate = weaponView.PoolId != _weaponKey;
            UpdateCurrentWeapon(false, urgentWeaponSet, generate);
        }

        // PORTED_RVA: 0x4ba8de8
        private Vector3 GetPartPosition(int partIndex)
        {
            return GetPart(partIndex).position;
        }

        // PORTED_RVA: 0x4ba8f94
        private Vector3 GetPartRotation(int partIndex)
        {
            return GetPart(partIndex).rotation.eulerAngles;
        }

        // PORTED_RVA: 0x4ba8e04
        private Transform GetPart(int partIndex)
        {
            CharacterAnimatorController animator = CharacterContainer.AnimatorController;
            bool hasWeaponContainer = animator.CurrentWeapon != null && animator.WeaponContainer != null;
            bool hasNoRagdoll = animator.Ragdoll == null || animator.Ragdoll.Count == 0;

            if (partIndex == -3)
            {
                if (hasWeaponContainer)
                {
                    return animator.WeaponContainer.ShootTransform;
                }
            }
            else if (partIndex == -2)
            {
                return animator.LeftHandTransform;
            }
            else if (partIndex == -1)
            {
                return animator.RightHandTransform;
            }

            if (hasNoRagdoll)
            {
                return GetDefaultBodyPart();
            }

            return animator.Ragdoll[partIndex].transform;
        }

        // PORTED_RVA: 0x4ba8fb0
        private Transform GetDefaultBodyPart()
        {
            return _avatarViewDescription.UseHitTransformAsDefaultBodyPart
                ? CharacterContainer.HitTransfrom
                : CharacterContainer.DeathTransfrom;
        }

        // PORTED_RVA: 0x4ba8fec
        public void SetHardmode(bool itemHardModeChange)
        {
            _itemMorph = itemHardModeChange;
        }

        // PORTED_RVA: 0x4ba791c
        private void OnDragBoxStackAdded(IInventoryCell cell, IInventoryStack stack)
        {
            RefreshDragBoxVisuals();
        }

        // PORTED_RVA: 0x4ba92d8
        private void OnDragBoxStackRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            bool skip = _skipNextDragBoxDropAnimation;
            _skipNextDragBoxDropAnimation = false;
            RefreshDragBoxVisuals();
            if (!Model.DragBox.IsEmpty())
            {
                return;
            }

            if (!skip)
            {
                CharacterContainer.AnimatorController.DropTheBox(0);
            }

            UpdateCurrentWeapon(false, true, true);
        }

        // PORTED_RVA: 0x4ba8ff4
        private void RefreshDragBoxVisuals()
        {
            CharacterAnimatorController animator = CharacterContainer.AnimatorController;
            int slot = 0;
            foreach (IInventoryCell cell in _dragBoxCells)
            {
                if (!cell.IsEmpty())
                {
                    animator.SetDragBox(slot, cell.Stack.Id);
                    slot++;
                }
            }

            animator.TrimDragBoxes(slot);
        }

        // PORTED_RVA: 0x4ba93d4
        public void SkipNextDragBoxDropAnimation()
        {
            _skipNextDragBoxDropAnimation = true;
        }

        // PORTED_RVA: 0x4ba93e0
        private void OnDragBoxInventoryAdded(IInventories inventories, IInventory inventory)
        {
            foreach (IInventoryCell cell in inventory.Cells)
            {
                if (_dragBoxCells.Contains(cell))
                {
                    continue;
                }

                cell.StackAdded += OnDragBoxStackAdded;
                cell.StackRemoved += OnDragBoxStackRemoved;
                _dragBoxCells.Add(cell);
                if (!cell.IsEmpty())
                {
                    OnDragBoxStackAdded(cell, cell.Stack);
                }
            }
        }

        // PORTED_RVA: 0x4ba989c
        private void OnDragBoxInventoryRemoved(IInventories inventories, IInventory inventory)
        {
            foreach (IInventoryCell cell in inventory.Cells)
            {
                cell.StackAdded -= OnDragBoxStackAdded;
                cell.StackRemoved -= OnDragBoxStackRemoved;
                _dragBoxCells.Remove(cell);
            }
        }

        // PORTED_RVA: 0x4ba9bfc
        public void DragBoxDrop(bool lastPoint = false)
        {
            if (Model.IsDead)
            {
                IInventoryCell cell = Model.DragBox.InventoryParts[0].Cells[0];
                if (!cell.IsEmpty() && _manager.SoundManager != null)
                {
                    DragBoxObjectView view = _manager.References.DragBoxObjectViews[cell.Stack.Id];
                    _manager.SoundManager.PlaySound(view.DropSound);
                }

                Model.DragBoxDrop(_manager.Player, _battleController.Location, Model.Position, Model.Rotation + new Vector3(0f, -180f, 0f));
                return;
            }

            DelayLocationActionDescription actionDesc = References.Instance.LocationActions.Get<DelayLocationActionDescription>("delay_dragbox_drop");
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(actionDesc.Type, actionDesc, _battleController.BattleContext, Model, null);
            _manager.LocationsManager.Current.Actions.AddAction(action);
            CharacterContainer.AnimatorController.DropTheBox(0);
            Vector3 forward = CharacterContainer.Transfrom.rotation * Vector3.forward * 0.74f;
            StartCoroutine(DelayedDragBoxDrop(0.22f, forward));
        }

        // PORTED_RVA: 0x4baa38c
        public bool CheckDragBoxDrop()
        {
            LocationDescription locationDescription = _battleController.Location.Description;
            Quaternion rotation = CharacterContainer.Transfrom.rotation;
            IInventoryCell cell = Model.DragBox.InventoryParts[0].Cells[0];
            DragBoxObjectView view = _manager.References.DragBoxObjectViews[cell.Stack.Id];
            Vector3 forward = rotation * Vector3.forward;
            Vector3 size = view.Size;

            if (Physics.Raycast(Model.Position, forward, view.Size.magnitude, _layers))
            {
                return false;
            }

            if (Physics.OverlapBox(forward + Model.Position, size * 0.5f, rotation, _layers).Length != 0)
            {
                return false;
            }

            if (!CheckBorderPosition(locationDescription, Model.Position.x, Model.Position.z))
            {
                return true;
            }

            return locationDescription.MinBorderX == 0f && locationDescription.MaxBorderX == 0f;
        }

        // PORTED_RVA: 0x4baa2ec
        // PORTED_RVA: 0x4bb0158
        private IEnumerator DelayedDragBoxDrop(float delay, Vector3 forward)
        {
            yield return new WaitForSeconds(delay);
            IInventoryCell cell = Model.DragBox.InventoryParts[0].Cells[0];
            if (!cell.IsEmpty() && _manager.SoundManager != null)
            {
                DragBoxObjectView view = _manager.References.DragBoxObjectViews[cell.Stack.Id];
                _manager.SoundManager.PlaySound(view.DropSound);
            }

            Model.DragBoxDrop(_manager.Player, _battleController.Location, Model.Position + forward, Model.Rotation + new Vector3(0f, -180f, 0f));
        }

        // PORTED_RVA: 0x4baa980
        private void OnAnimated(string anim, int index, string sound, int fx)
        {
            if (!string.IsNullOrEmpty(anim))
            {
                CharacterContainer.AnimatorController.StartAction(Animator.StringToHash(anim), index, 1f);
            }

            if (fx < 0)
            {
                foreach (SfxInstanceController fxPlace in CharacterContainer.FxPlaces)
                {
                    fxPlace.Stop(0f);
                }
            }
            else
            {
                CharacterContainer.FxPlaces[fx].Play(null);
            }

            if (!string.IsNullOrEmpty(sound))
            {
                PlaySound(sound, false);
            }
        }

        // PORTED_RVA: 0x4baabd0
        private void OnAnimationStopped()
        {
            CharacterContainer.AnimatorController.SetActionStopTrigger();
        }

        // PORTED_RVA: 0x4baac04
        private void OnAnimatorSetInteger(string anim, int value)
        {
            if (!string.IsNullOrEmpty(anim))
            {
                CharacterContainer.AnimatorController.AnimatorSetInteger(Animator.StringToHash(anim), value);
            }
        }

        // PORTED_RVA: 0x4baac6c
        private void OnToolSet(string tool)
        {
            CharacterContainer.AnimatorController.SetTool(tool, null, null, null);
        }

        // PORTED_RVA: 0x4baac98
        private void OnTalk(string phrase, NotifyHudType hudType, float duration, bool doTranslateTerm)
        {
            _battleController.BattleUiController.Speech(CachedTransform, hudType, NotifyHudPriority.Normal, phrase, duration, 2f, doTranslateTerm);
        }

        // PORTED_RVA: 0x4baad0c
        private void OnSoundPlay(string sound)
        {
            PlaySound(sound, false);
        }

        // PORTED_RVA: 0x4baad14
        public void AttachWall(WallDamageController wallDamageController)
        {
            Model.TryAttackNext(wallDamageController.Building);
        }

        // PORTED_RVA: 0x4baad38
        public void DetachWall(WallDamageController wallDamageController)
        {
            if (Model.CurrentTargetBuilding == wallDamageController.Building)
            {
                Model.FinishCurrentAttack();
            }
        }

        // PORTED_RVA: 0x4baad70
        private void CancelActions()
        {
            CharacterStateChangeLocationActionDescription cancelDesc =
                (CharacterStateChangeLocationActionDescription)_manager.References.LocationActions["cancel_character_action"];
            CharacterStateActivateLocationAction cancelAction =
                new CharacterStateActivateLocationAction(cancelDesc, _battleController.BattleContext, Model, null);
            _battleController.Location.Actions.AddAction(cancelAction);

            if (_avatarDescription.Id == "player")
            {
                CharacterStateChangeLocationActionDescription disableDesc =
                    (CharacterStateChangeLocationActionDescription)_manager.References.LocationActions["disable_actions"];
                ILocationAction disableAction = FactoryManager.Factory.Build<ILocationAction>(disableDesc.Type, disableDesc, _battleController.BattleContext, Model, null);
                _battleController.Location.Actions.AddAction(disableAction);
            }
        }

        // PORTED_RVA: 0x4ba83b4
        // PORTED_RVA: 0x4bb067c
        private IEnumerator IdleSound()
        {
            if (_avatarViewDescription.AgressionSound.Count == 0 || _avatarViewDescription.AgressionSoundTime.Count < 2)
            {
                yield break;
            }

            while (!IsDead)
            {
                float delay = UnityEngine.Random.Range(_avatarViewDescription.AgressionSoundTime[0], _avatarViewDescription.AgressionSoundTime[1]);
                yield return new WaitForSeconds(delay);
                string sound = _avatarViewDescription.AgressionSound[UnityEngine.Random.Range(0, _avatarViewDescription.AgressionSound.Count)];
                PlaySound(sound, false);
            }
        }

        // PORTED_RVA: 0x4bab0e0
        protected virtual void OnInit()
        {
        }

        // PORTED_RVA: 0x4bab0e4
        private bool CalculateUrgentWeaponSet()
        {
            if (Model.States["busy"].Activated || Model.States["soft_lock"].Activated)
            {
                return false;
            }

            WeaponView weaponView = _manager.References.WeaponViews[Model.Weapon.Id];
            return !string.IsNullOrEmpty(weaponView.PoolId);
        }

        // PORTED_RVA: 0x4bab39c
        private void OnWeaponAdded(IInventoryCell cell, IInventoryStack stack)
        {
            UpdateCurrentWeapon(false, CalculateUrgentWeaponSet(), true);
            WeaponStatusListening(stack);
        }

        // PORTED_RVA: 0x4ba7920
        private void WeaponStatusListening(IInventoryStack stack)
        {
            if (_manager.Player.Character == Model && stack is WeaponInventoryStack weaponStack)
            {
                weaponStack.DurabilityChanged += OnWeaponDurabilityChanged;
                weaponStack.SlotsChanged += OnWeaponSlotsChanged;
            }
        }

        // PORTED_RVA: 0x4bab3d8
        private void OnWeaponRemoved(IInventoryCell cell, IInventoryStack stack)
        {
            UpdateCurrentWeapon(false, CalculateUrgentWeaponSet(), true);
            if (stack != null && _manager.Player.Character == Model)
            {
                DetachWeapon();
            }
        }

        // PORTED_RVA: 0x4bab664
        private void OnWeaponDurabilityChanged(IDurabilityInventoryStack stack, int oldDurability, int newDurability)
        {
            if (newDurability > 0)
            {
                return;
            }

            UpdateCurrentWeapon(true, true, false);
            _battleController.BattleUiController.FollowNotify(new Notify
            {
                Text = LocalizationManager.GetTermTranslation(WeaponBrokenNotify, true, 0, true, false, null, null, true),
                HudType = NotifyHudType.Bad,
                IconColor = Color.white
            }, false);
        }

        // PORTED_RVA: 0x4bab754
        private void OnWeaponSlotsChanged(WeaponInventoryStack stack)
        {
            UpdateCurrentWeapon(false, false, true);
        }

        // PORTED_RVA: 0x4bab764
        protected virtual void OnChangeRotation(Vector3 rotation)
        {
            _targetRotation = Quaternion.Euler(rotation);
            CharacterContainer.AnimatorController.ResetGlobalLoogAngle();
        }

        // PORTED_RVA: 0x4bab7d0
        private void OnChangeUpdatePosition(Vector3 oldPosition, Vector3 newPosition, bool sync, bool strictConfirm, bool adjustYPosition, bool lightweightPhysics)
        {
            if (sync && StartPositionIsSet)
            {
                AdjustPosition(oldPosition, newPosition, strictConfirm, adjustYPosition, lightweightPhysics);
            }
        }

        // PORTED_RVA: 0x4bab7fc
        private void OnChangePosition(Vector3 oldPosition, Vector3 newPosition, bool sync, bool strictConfirm)
        {
            _battleController.Location.HysteresisZoneLocationObject.Process(_battleController.BattleContext, Model, newPosition, oldPosition);
            if (_paintObject != null)
            {
                _paintObject.UpdatePaintTexture();
            }

            Model.UpdateSurface(_battleController.LocationController.RoadsController);
        }

        // PORTED_RVA: 0x4bab908
        protected virtual void AdjustPosition(Vector3 oldPosition, Vector3 newPosition, bool strictConfirm, bool adjustYPosition, bool lightweightPhysics)
        {
            if (CharacterContainer == null || CharacterContainer.CharacterMove == null)
            {
                return;
            }

            Transform transform = CharacterContainer.Transfrom;
            if (strictConfirm)
            {
                Vector3 grounded = TryPutOnTheGroundAtTargetPoint(newPosition, !adjustYPosition);
                transform.position = grounded;
                Model.SetCustomPosition(grounded);
                return;
            }

            float currentY = transform.position.y;
            oldPosition.y = currentY;
            newPosition.y = currentY;
            Vector3 delta = newPosition - oldPosition;

            if (delta.sqrMagnitude > 3f)
            {
                newPosition = TryPutOnTheGroundFromCurrentHeight(newPosition, true);
            }
            else
            {
                if ((transform.position - oldPosition).sqrMagnitude > 0.4f)
                {
                    transform.position = oldPosition;
                }

                if (CharacterContainer.CharacterMove.enabled)
                {
                    if (lightweightPhysics)
                    {
                        newPosition = TryPutOnTheGroundFromCurrentHeight(newPosition, false);
                    }
                    else
                    {
                        if (Math.Abs(CharacterContainer.CharacterMove.slopeLimit - DefaultMoveSlopeLimit) > float.Epsilon)
                        {
                            CharacterContainer.CharacterMove.slopeLimit = DefaultMoveSlopeLimit;
                        }

                        CharacterContainer.Move(delta);
                        newPosition.y = transform.position.y;
                    }
                }
            }

            transform.position = newPosition;
            Model.SetCustomPosition(newPosition);
        }

        // PORTED_RVA: 0x4babc44
        private Vector3 TryPutOnTheGroundAtTargetPoint(Vector3 position, bool forceGrounding)
        {
            if (forceGrounding || !IsGroundingDisabled)
            {
                position = _battleController.LocationController.TryPutOnTheGround(position);
            }

            return position;
        }

        // PORTED_RVA: 0x4babcc0
        private Vector3 TryPutOnTheGroundFromCurrentHeight(Vector3 position, bool forceGrounding)
        {
            if (!forceGrounding && IsGroundingDisabled)
            {
                return position;
            }

            Vector3 current = CharacterContainer.Transfrom.position;
            float dx = position.x - current.x;
            float dz = position.z - current.z;
            float horizontalDist = Mathf.Sqrt(dx * dx + dz * dz);
            float maxRise = CharacterContainer.CharacterMove.stepOffset + horizontalDist * SlopeRisePerMeter;
            return _battleController.LocationController.TryPutOnTheGroundAfterStep(position, current, maxRise);
        }

        // PORTED_RVA: 0x4babe44
        public void DelayedSetStartPosition(bool updatePosition)
        {
            StartCoroutine(CharacterSetStartPosition(updatePosition));
        }

        // PORTED_RVA: 0x4babe64
        // PORTED_RVA: 0x4baffec
        private IEnumerator CharacterSetStartPosition(bool updatePosition)
        {
            yield return Application.isBatchMode ? null : new WaitForEndOfFrame();
            yield return Application.isBatchMode ? null : new WaitForEndOfFrame();
            SetStartPosition(updatePosition);
        }

        // PORTED_RVA: 0x4ba7c58
        public void SetStartPosition(bool updatePosition = true)
        {
            if (updatePosition)
            {
                CharacterContainer.Transfrom.localPosition = TryPutOnTheGroundAtTargetPoint(Model.Position + _startOffset, false);
            }

            _targetRotation = Quaternion.Euler(Model.Rotation);
            _currentRotation = _targetRotation;
            CharacterContainer.Transfrom.localRotation = _currentRotation;
            Model.SetBounds(CharacterContainer.UseCollider.bounds);
            if (_paintObject != null)
            {
                _paintObject.UpdatePaintTexture();
            }

            StartPositionIsSet = true;
            StartPositionSet?.Invoke(this);
        }

        // PORTED_RVA: 0x4babeec
        protected virtual void OnCharacterLeaveLocation()
        {
        }

        // PORTED_RVA: 0x4baa938
        private static bool CheckBorderPosition(LocationDescription locationDescription, float positionX, float positionZ)
        {
            return !(positionX < locationDescription.MaxBorderX
                && positionX > locationDescription.MinBorderX
                && positionZ < locationDescription.MaxBorderZ
                && positionZ > locationDescription.MinBorderZ);
        }

        // PORTED_RVA: 0x4babef0
        private void OnHit(CharacterModel character, int damage, Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, string avatarId)
        {
            if (damage < 1 || string.IsNullOrEmpty(avatarId))
            {
                return;
            }

            CharacterContainer.AnimatorController.StartHitReaction(Model.Position - sourcePosition);
        }

        // PORTED_RVA: 0x4babf8c
        protected virtual void OnHealthChanged(IResource resource, double oldValue, double newValue)
        {
            if (oldValue > 0.0 && newValue <= 0.0)
            {
                Kill(Model.Position - Model.LastHitPosition, Model.LastWeapon, Model.LastHitState, false);
            }

            double diff = oldValue - newValue;
            if (oldValue <= 0.0 && newValue > 0.0)
            {
                Revive();
            }

            if (diff == 0.0 || _atvIncomingState.Activated)
            {
                return;
            }

            if (diff > 0.0)
            {
                string genderKey = "man";
                if (Model.Stats.ContainsKey("gender") && (int)Model.Stats["gender"].GetAmount() != 0)
                {
                    genderKey = "woman";
                }

                List<string> damageSounds = _avatarViewDescription.GetDamage[genderKey];
                if (damageSounds.Count > 0)
                {
                    string sound = damageSounds[UnityEngine.Random.Range(0, damageSounds.Count)];
                    if (!string.IsNullOrEmpty(sound))
                    {
                        PlaySound(sound, false);
                    }
                }
            }

            HpHudType hudType = CalcHpHudType(diff);
            bool hideHud = hudType == HpHudType.Heal
                ? _avatarViewDescription.HideHpGainNotificationsHud
                : _avatarViewDescription.HideHpLossNotificationsHud;
            if (hideHud)
            {
                return;
            }

            string message = Math.Round(Math.Abs(diff)).ToString(CultureInfo.InvariantCulture);
            Canvas hudCanvas = _battleController.BattleUiController.Container.HudCanvas;
            Camera locationCamera = _battleController.CameraSystemController.LocationCamera;
            HpHudSettings settings = Model.IsLastHitCritical ? HpHudSettings.CritDamageSettings : HpHudSettings.StandardSettings;
            _hudsManager.ShowHud(message, hudType, CharacterContainer.Transfrom, hudCanvas, locationCamera, settings, null, false);
        }

        // PORTED_RVA: 0x4bac5bc
        private HpHudType CalcHpHudType(double diff)
        {
            if (diff <= 0.0)
            {
                return HpHudType.Heal;
            }

            bool isCrit = Model.IsLastHitCritical;
            bool isPlayer = _manager.Player.Character == Model;
            HitElementalArmorModifier modifier = Model.LastHitHitElementalArmorModifier;

            return (isCrit, isPlayer, modifier) switch
            {
                (true, true, HitElementalArmorModifier.Reduce) => HpHudType.ReduceDamageCrit,
                (true, true, HitElementalArmorModifier.Unmodified) => HpHudType.DamageCrit,
                (true, true, HitElementalArmorModifier.Boost) => HpHudType.BoostDamageCrit,
                (true, false, HitElementalArmorModifier.Reduce) => HpHudType.ReduceDamageSelfCrit,
                (true, false, HitElementalArmorModifier.Unmodified) => HpHudType.DamageSelfCrit,
                (true, false, HitElementalArmorModifier.Boost) => HpHudType.BoostDamageSelfCrit,
                (false, true, HitElementalArmorModifier.Reduce) => HpHudType.ReduceDamage,
                (false, true, HitElementalArmorModifier.Unmodified) => HpHudType.Damage,
                (false, true, HitElementalArmorModifier.Boost) => HpHudType.BoostDamage,
                (false, false, HitElementalArmorModifier.Reduce) => HpHudType.ReduceDamageSelf,
                (false, false, HitElementalArmorModifier.Unmodified) => HpHudType.DamageSelf,
                (false, false, HitElementalArmorModifier.Boost) => HpHudType.BoostDamageSelf,
                _ => throw new SwitchExpressionException((isCrit, isPlayer, modifier))
            };
        }

        // PORTED_RVA: 0x4bac590
        private void Revive()
        {
            if (_avatarDescription.IsRevive)
            {
                IsDead = false;
            }

            OnRevive();
        }

        // PORTED_RVA: 0x4bac720
        protected virtual void OnRevive()
        {
        }

        // PORTED_RVA: 0x4ba7e0c
        private void Kill(Vector3 direction, WeaponDescription lastWeapon, int lastHitState, bool initKill = false)
        {
            if (IsDead)
            {
                return;
            }

            if (CharacterContainer.TextNameGameObject != null)
            {
                CharacterContainer.TextNameGameObject.SetActive(false);
            }

            IsDead = true;
            _followDeathPoint = _avatarViewDescription.FollowDeathPoint && !initKill;
            MakeBeforeDeathResolves();

            if (!_avatarDescription.IsRevive)
            {
                CallOnDead();
            }

            if (!initKill && !string.IsNullOrEmpty(_avatarViewDescription.DeathSound))
            {
                PlaySound(_avatarViewDescription.DeathSound, false);
            }

            float angle = Vector3.Angle(direction, -CharacterContainer.Transfrom.forward);
            bool isFront = angle >= -90f && angle <= 90f;

            AvatarDeathAnimationsViewDescription deathAnimations = References.Instance.AvatarDeathAnimationViews[_avatarViewDescription.DeathAnimations];
            DeathAnimationView deathAnimationView = null;
            if (lastWeapon != null && deathAnimations.Contains(lastWeapon.Id))
            {
                List<string> anims = deathAnimations.GetDeathAnimations(lastWeapon.Id);
                string animName = anims[UnityEngine.Random.Range(0, anims.Count)];
                string suffix = isFront ? lastHitState.ToString() : "b";
                if (!_manager.References.DeathAnimationViews.TryGetValue(animName + "_" + suffix, out deathAnimationView))
                {
                    deathAnimationView = null;
                }
            }

            EnemyTargetChecker.HideController();
            UseTargetChecker.HideController();
            StartCoroutine(WaitSetPosition(deathAnimationView, initKill));
            Model.States.Activate("cancel_action");

            if (CharacterContainer.DecorPhysicsCollider != null)
            {
                CharacterContainer.DecorPhysicsCollider.enabled = false;
            }

            if (_idleSound != null)
            {
                StopCoroutine(_idleSound);
            }

            _idleSound = null;
        }

        // PORTED_RVA: 0x4bac724
        private void MakeBeforeDeathResolves()
        {
            if (_avatarDescription.BeforeDeathResolvers.Count == 0)
            {
                return;
            }

            Dictionary<string, ILocationActionResolver> resolvers = Model.Context.References.LocationActionResolversDescriptions;
            BattleContext battleContext = _battleController.BattleContext;
            ILocationObject target = GetTarget(_battleController.Location);
            if (!Model.IsPlayerCreated && target == null)
            {
                return;
            }

            foreach (string resolverId in _avatarDescription.BeforeDeathResolvers)
            {
                if (resolvers.TryGetValue(resolverId, out ILocationActionResolver resolver)
                    && resolver.Check(battleContext, Model, target, EmptyReasoner.Default))
                {
                    resolver.Resolve(battleContext, Model, target);
                }
            }
        }

        // PORTED_RVA: 0x4bacb10
        private ILocationObject GetTarget(LocationModel location)
        {
            if (Model.IsPlayerCreated)
            {
                return Model.EnemyTarget.Item;
            }

            if (Model.TargetPlayer)
            {
                return _manager.Player.Character;
            }

            if (string.IsNullOrEmpty(Model.TargetIndex))
            {
                return null;
            }

            return location.Characters.GetItem(Model.TargetIndex);
        }

        // PORTED_RVA: 0x4baca74
        // PORTED_RVA: 0x4bb1958
        private IEnumerator WaitSetPosition(DeathAnimationView deathAnimationView, bool isFirst)
        {
            yield return StartPositionIsSet;
            bool ignoresObstacles = _avatarViewDescription.RagdollIgnoreObstaclesRequirement.Check(Model, Model.Context.Arguments);
            CharacterContainer.AnimatorController.SetRagdollIgnoresObstacles(ignoresObstacles);
            CharacterContainer.AnimatorController.PlayDeath(deathAnimationView, isFirst);
        }

        // PORTED_RVA: 0x4bacbe4
        public void Update()
        {
            if (!_inited || _disposed || !_battleController.IsSystemsWorking)
            {
                return;
            }

            if (!IsDead)
            {
                UseTargetChecker?.Update();
                EnemyTargetChecker?.Update();
            }

            UpdateExtensions(Time.deltaTime);

            if (_followDeathPoint && !CharacterContainer.AnimatorController.RagdollFreezed && StartPositionIsSet)
            {
                Vector3 pos = GetUseTransform().position;
                CharacterContainer.UseMarckController.transform.position = pos;
                CharacterContainer.UseMarckController.Container.ColliderUse.transform.position = pos;
                Model.SetDeathPosition(pos);
                if (CharacterContainer.MiniMapIconLoot != null)
                {
                    Vector3 mapPos = CharacterContainer.MiniMapIconLoot.transform.position;
                    CharacterContainer.MiniMapIconLoot.transform.position = new Vector3(pos.x, mapPos.y, pos.z);
                }
            }

            _effectsController.Update(Time.deltaTime);
            OnUpdate();
        }

        // PORTED_RVA: 0x4bacf74
        private void DebugDrawCharactersCullingRadius()
        {
            LocationDescription desc = _battleController.Location.Description;
            if (!Model.IsPlayerCreated || desc.CharactersCulling == null)
            {
                return;
            }

            _ = CachedTransform.position;
        }

        // PORTED_RVA: 0x4bace64
        private void UpdateExtensions(float deltaTime)
        {
            for (int i = 0; i < _extensionControllers.Count; i++)
            {
                _extensionControllers[i].Update(deltaTime);
            }
        }

        // PORTED_RVA: 0x4bacfcc
        protected virtual void OnUpdate()
        {
        }

        // PORTED_RVA: 0x4bacfd0
        public void SetSpeedTrapState(bool state, float slowSpeed)
        {
            if (state)
            {
                Model.IncSpeedTrapState(slowSpeed);
            }
            else
            {
                Model.DecSpeedTrapState();
            }
        }

        // PORTED_RVA: 0x4bad000
        public void LateUpdate()
        {
            if (!_inited || _disposed)
            {
                return;
            }

            if (!IsDead)
            {
                RepositionName();
            }

            if (IsCinematic)
            {
                return;
            }

            if (CharacterContainer.Transfrom != null && CharacterContainer.AnimatorController != null)
            {
                Quaternion previousRotation = _currentRotation;
                _currentRotation = Quaternion.Lerp(_currentRotation, _targetRotation, Time.deltaTime * _rotationSpeedModifier);
                CharacterContainer.Transfrom.localRotation = _currentRotation;
                CharacterContainer.AnimatorController.SetMoveRotation(GetMoveRotation(previousRotation, _currentRotation));
                Model.ChangeSpeed(Mathf.Lerp(Model.CurrentSpeed, _targetSpeed, Time.deltaTime * 10f));
                CharacterContainer.AnimatorController.SetMoveSpeed(Model.CurrentSpeed);
            }

            OnLateUpdate();
        }

        // PORTED_RVA: 0x4bad3d4
        private static float GetMoveRotation(Quaternion previousRotation, Quaternion currentRotation)
        {
            float delta = Mathf.DeltaAngle(previousRotation.eulerAngles.y, currentRotation.eulerAngles.y);
            if (Mathf.Abs(delta) < MoveRotationThreshold)
            {
                return 0f;
            }

            return Mathf.Clamp(-delta, -1f, 1f);
        }

        // PORTED_RVA: 0x4bad4cc
        public void InstantSetRotation(Quaternion rotation)
        {
            _targetRotation = Quaternion.Euler(0f, rotation.eulerAngles.y, 0f);
            _currentRotation = rotation;
            CharacterContainer.Transfrom.localRotation = _currentRotation;
        }

        // PORTED_RVA: 0x4bad56c
        protected virtual void OnLateUpdate()
        {
        }

        // PORTED_RVA: 0x4bad240
        private void RepositionName()
        {
            if (CharacterContainer.NameTransform == null)
            {
                return;
            }

            CharacterContainer.NameTransform.rotation = _battleController.CameraSystemController.LocationCamera.transform.rotation;
            Vector3 position = CharacterContainer.Transfrom.position;
            if (_lastPosition == position)
            {
                return;
            }

            Camera mainCamera = _battleController.BattleUiController.Container.MainCamera;
            Vector3 screenPos = mainCamera.WorldToScreenPoint(CharacterContainer.NeckTransform.position);
            screenPos.y += 16f;
            CharacterContainer.NameTransform.position = mainCamera.ScreenToWorldPoint(screenPos);
            _lastPosition = position;
        }

        // PORTED_RVA: 0x4bad570
        public void UpdateSpeed()
        {
            _targetSpeed = Model.CurrentDpadSpeed;
            float bootsSpeed = (float)Model.SpeedModifier.GetAmount();
            if (Math.Abs(_bootsSpeed - bootsSpeed) < float.Epsilon)
            {
                return;
            }

            _bootsSpeed = bootsSpeed;
            CharacterContainer.AnimatorController.SetBootsSpeed(bootsSpeed);
        }

        // PORTED_RVA: 0x4ba7a80
        // PORTED_RVA: 0x4bb0884
        public async void UpdateCurrentWeapon(bool broken = false, bool urgentWeaponSet = true, bool generate = false)
        {
            WeaponView weaponView = _manager.References.WeaponViews[Model.Weapon.Id];
            if (broken)
            {
                CharacterContainer.AnimatorController.BreakWeapon(_battleController.LocationController.LocationContainer.LocationTransform, Target.Item);
            }

            await CharacterContainer.AnimatorController.SetWeaponAsync(weaponView.PoolId, this, Model.WeaponStack, false, weaponView.CountRefill, urgentWeaponSet, _cancellationToken);
            if (_cancellationToken.IsCancelled)
            {
                return;
            }

            if (generate)
            {
                await GenerateWeapon();
            }

            if (Model.IsPlayerCreated)
            {
                CharacterContainer.EnemyMarckController.Container.Collider.radius = weaponView.VisionRange;
            }

            if (_weaponKey != weaponView.PoolId)
            {
                _weaponKey = weaponView.PoolId;
                ModelView.CallWeaponUpdated();
            }
        }

        // PORTED_RVA: 0x4bad6a0
        private IAwaiter<Unit> GenerateWeapon()
        {
            if (CharacterContainer.AnimatorController.IsWeaponControllerActivated
                && _weaponCell.Stack is WeaponInventoryStack weaponStack)
            {
                List<KeyValuePair<WeaponGenerationView, bool>> views = new List<KeyValuePair<WeaponGenerationView, bool>>
                {
                    new KeyValuePair<WeaponGenerationView, bool>(CharacterContainer.AnimatorController.WeaponContainer.WeaponGenerationView, true)
                };
                WeaponGenerationData data = new WeaponGenerationData(Model, weaponStack, string.Empty);
                return _battleController.WeaponGenerationController.GenerateWeaponAsync(views, data, true);
            }

            return CompletedAwaiter.Default<Unit>();
        }

        // PORTED_RVA: 0x4bab448
        private void DetachWeapon()
        {
            if (!_weaponCell.IsEmpty() && _weaponCell.Stack is WeaponInventoryStack weaponStack)
            {
                weaponStack.DurabilityChanged -= OnWeaponDurabilityChanged;
                weaponStack.SlotsChanged -= OnWeaponSlotsChanged;
            }
        }

        // PORTED_RVA: 0x4bad990
        protected virtual void CallOnDead()
        {
            OnDead?.Invoke(this);
            if (CharacterContainer.MiniMapIconLive != null)
            {
                CharacterContainer.MiniMapIconLive.SetActive(false);
            }

            if (CharacterContainer.MiniMapIconCustom != null)
            {
                CharacterContainer.MiniMapIconCustom.SetActive(false);
            }

            CallOnUseless();
            CharacterContainer.SetCharacterMoveActive(false);
            Model.FinishCurrentAttack();
            CancelActions();
        }

        // PORTED_RVA: 0x4badab4
        public void CallOnUseless()
        {
            bool active;
            if (!Model.AvatarDescription.ForceDisappear && !Model.Inventories.IsEmpty())
            {
                active = true;
            }
            else
            {
                if (_avatarDescription.Tags.Contains("instant_disappearance"))
                {
                    _battleController.CharacterLeaveLocation(Model);
                }
                else if (_avatarDescription.Tags.Contains("horde") || _avatarDescription.Tags.Contains("dissolve_on_death"))
                {
                    StartCoroutine(WaitLeave());
                }

                active = false;
            }

            UpdateMiniMapIcon(active);
        }

        // PORTED_RVA: 0x4ba884c
        public void UpdateMiniMapIcon(bool active)
        {
            if (!Model.IsPlayerCreated)
            {
                if (CharacterContainer.MiniMapIconLoot != null)
                {
                    CharacterContainer.MiniMapIconLoot.SetSafeActive(active);
                }
            }
            else if (CharacterContainer.MiniMapIconTombstone != null)
            {
                CharacterContainer.MiniMapIconTombstone.SetSafeActive(active);
            }
        }

        // PORTED_RVA: 0x4baab90
        public ISoundUnit PlaySound(string avatarViewRunSound, bool immediate = false)
        {
            return _manager.SoundManager.PlaySound(avatarViewRunSound, CharacterContainer.Transfrom, immediate, 0f);
        }

        // PORTED_RVA: 0x4badcdc
        public void SetTarget(CharacterController characterController)
        {
            Target.Item = characterController;
        }

        // PORTED_RVA: 0x4badd34
        public void TargetHit(int hitState, bool blankShot, string ricochetType)
        {
            CharacterContainer.AnimatorController.PlayWeaponSfx(hitState, Target.Item, blankShot, ricochetType);
        }

        // PORTED_RVA: 0x4baddac
        public void ResourceGather(bool toolIsBroken, bool useDefaultGatheringSfx = true, string overwriteGatheringSfxId = "")
        {
            CharacterContainer.AnimatorController.PlayToolSfx(useDefaultGatheringSfx, overwriteGatheringSfxId);
            if (!toolIsBroken)
            {
                return;
            }

            CharacterContainer.AnimatorController.BreakTool(_battleController.LocationController.LocationContainer.LocationTransform);
            CharacterContainer.AnimatorController.SetTool(null, null, null, null);
        }

        // PORTED_RVA: 0x4bade48
        public virtual Transform GetUseTransform()
        {
            return IsDead ? CharacterContainer.DeathTransfrom : CharacterContainer.Transfrom;
        }

        // PORTED_RVA: 0x4bade7c
        private void OnStealthStateChanged(IState state)
        {
            CharacterContainer.AnimatorController.SetSneakMode(state.Activated);
        }

        // PORTED_RVA: 0x4badf3c
        public bool CheckStealth()
        {
            return _stealthState != null && _stealthState.Activated;
        }

        // PORTED_RVA: 0x4badfec
        public void SetStealthState(bool value)
        {
            if (_stealthState == null)
            {
                return;
            }

            IActionDescription action = value ? _stealthOnAction : _stealthOffAction;
            if (action.Check(Model, null))
            {
                action.Make(Model, null);
            }
        }

        // PORTED_RVA: 0x4bae1f0
        public void TriggerTransparencyEvent(bool isTransparent, float time)
        {
            TransparencyEvent?.Invoke(isTransparent, time);
        }

        // PORTED_RVA: 0x4badc68
        // PORTED_RVA: 0x4bb10d8
        private IEnumerator WaitLeave()
        {
            yield return new WaitForSeconds(_avatarDescription.WaitDissolveTime);
            float timeLeft = _avatarDescription.DissolveTime;
            List<Material> materials = new List<Material>
            {
                CharacterContainer.MeshRenderer.material
            };

            foreach (Renderer renderer in CharacterContainer.AdditionalDissolveRenderers)
            {
                materials.Add(renderer.material);
            }

            foreach (Material material in materials)
            {
                material.SetTexture(DissolveTex, _battleController.CharacterGenerationController.GenerationContainer.DissolveTexture);
                material.SetFloat(DissolveMode, 1f);
                material.SetOverrideTag("CustomShadow", "CharacterDissolve");
                material.SetOverrideTag("XRay", "Dissolve");
                material.SetShaderPassEnabled("XRay", !material.IsKeywordEnabled("DISABLE_XRAY"));
            }

            while (timeLeft > 0f)
            {
                timeLeft -= Time.deltaTime;
                float dissolve = 1f - timeLeft / _avatarDescription.DissolveTime;
                foreach (Material material in materials)
                {
                    material.SetFloat(_propertyName, dissolve);
                }

                yield return new WaitForEndOfFrame();
            }

            _battleController.CharacterLeaveLocation(Model);
            foreach (Material material in materials)
            {
                UnityEngine.Object.Destroy(material);
            }
        }

        // PORTED_RVA: 0x4bae210
        public void PlayEmotion(string emotionId)
        {
            ContentView contentView = _manager.References.ContentViews[emotionId];
            int emotionIndex = contentView.ParamsNode.GetInt("emotion_index", 0);
            CharacterContainer.AnimatorController.ShowEmotion(emotionIndex);
            if (_manager.SoundManager != null && !string.IsNullOrEmpty(contentView.Sound))
            {
                _manager.SoundManager.PlaySound(contentView.Sound);
            }
        }

        // PORTED_RVA: 0x4bae340
        public string GetLocationId()
        {
            if (_battleController != null && _battleController.Location != null)
            {
                return _battleController.Location.Id;
            }

            return string.Empty;
        }

        // PORTED_RVA: 0x4bae3d8
        public void SetTemporaryTrace(TraceDescription newTrace)
        {
            if (_paintObject != null)
            {
                _paintObject.SetTemporaryTrace(newTrace);
            }
        }

        // PORTED_RVA: 0x4bae470
        public void RestoreDefaultTrace()
        {
            if (_paintObject != null)
            {
                _paintObject.RestoreDefaultTrace();
            }
        }

        // PORTED_RVA: 0x4ba336c
        public void ShakeCamera(float shakePower)
        {
            if (!_avatarViewDescription.Shake)
            {
                return;
            }

            float distance = Vector3.Distance(CharacterContainer.Transfrom.position, _battleController.CameraSystemController.Transform.position);
            float factor = Mathf.Clamp01((25f - distance) / 25f);
            _manager.ModelView.CameraModelView.Shake(new CameraModelView.ShakeParams(factor * shakePower, 0.15f, 10f, 1f));
        }

        // PORTED_RVA: 0x4ba34f8
        public void PlaySoundStep(int moveMode)
        {
            if (!_inited || _stepSounds == null)
            {
                return;
            }

            float speed = Model.CurrentSpeed;
            if (speed < 0.1f)
            {
                return;
            }

            if (moveMode == 2)
            {
                if (speed < 0.5f)
                {
                    return;
                }
            }
            else if (moveMode != 1 || speed >= 0.5f)
            {
                return;
            }

            List<string> sounds = CheckStealth() ? _stepSounds.Peek().Step : _stepSounds.Peek().Run;
            if (sounds.Count > 0)
            {
                _manager.SoundManager.PlaySound(sounds[UnityEngine.Random.Range(0, sounds.Count)], CharacterContainer.Transfrom, true, 0f);
            }
        }

        // PORTED_RVA: 0x4bae4f4
        public void EnterSoundEnvironmentZone(int zone)
        {
            _stepSounds.Push(_manager.References.SoundEnvironmentZones[zone].SoundsSets[_avatarViewDescription.StepSounds].StepSoundView);
        }

        // PORTED_RVA: 0x4bae5c4
        public void ExitSoundEnvironmentZone(int zone)
        {
            if (_stepSounds.Count > 1)
            {
                _stepSounds.Pop();
            }
        }

        // PORTED_RVA: 0x4bae638
        public void ShowQuestHud(string message, string sprite)
        {
            _hudsManager.ShowHud(
                message,
                HpHudType.Quest,
                CharacterContainer.Transfrom,
                _battleController.BattleUiController.Container.HudCanvas,
                _battleController.CameraSystemController.LocationCamera,
                HpHudSettings.StandardDelaySettings,
                sprite,
                false);
        }

        // PORTED_RVA: 0x4bae71c
        public override void Dispose()
        {
            _cancellationToken.Cancel();
            _characterWeaponBreakController.Deactivate();
            if (_inited)
            {
                _hudsManager.Dispose();
            }

            if (_mainUiHudBattlerController != null)
            {
                _mainUiHudBattlerController.Dispose();
            }

            Model.HidingObjectsDataInstance.Dispose();
            StopAllCoroutines();
            IsDead = false;

            foreach (ICharacterExtension extension in _extensionControllers)
            {
                extension.Deactivate();
            }

            _extensionControllers.Clear();
            _effectsController.Dispose();
            if (_characterStatus != null)
            {
                _characterStatus.Dispose();
            }

            ModelView.Dispose();
            DetachBounds();

            UseTargetChecker.OnVisionChange -= OnUseTargetChange;
            EnemyTargetChecker.OnVisionChange -= OnEnemyTargetChange;
            SetUseTarget(null);
            SetEnemyTarget(null);

            Model.Inventories.InventoryChanged -= OnInventoryChanged;
            Model.Animated -= OnAnimated;
            Model.AnimationStopped -= OnAnimationStopped;
            Model.AnimatorSetInteger -= OnAnimatorSetInteger;
            Model.ToolSet -= OnToolSet;
            Model.Talk -= OnTalk;
            Model.OnSoundPlay -= OnSoundPlay;

            if (_stealthState != null)
            {
                _stealthState.Changed -= OnStealthStateChanged;
            }

            _health.AmountChanged -= OnHealthChanged;
            DetachWeapon();

            Model.DragBox.InventoryAdded -= OnDragBoxInventoryAdded;
            Model.DragBox.InventoryRemoved -= OnDragBoxInventoryRemoved;
            foreach (IInventoryCell cell in _dragBoxCells)
            {
                cell.StackAdded -= OnDragBoxStackAdded;
                cell.StackRemoved -= OnDragBoxStackRemoved;
            }

            _dragBoxCells.Clear();
            _weaponCell.StackAdded -= OnWeaponAdded;
            _weaponCell.StackRemoved -= OnWeaponRemoved;
            Model.WeaponSwitched -= OnDefaultWeaponSwitched;
            Model.OnCharacterLookAngleChange -= OnCharacterLookAngleChange;
            Model.OnChangeUpdatePosition -= OnChangeUpdatePosition;
            Model.OnChangePosition -= OnChangePosition;
            Model.OnChangeRotation -= OnChangeRotation;
            Model.OnHit -= OnHit;
            Model.PartPosition.RemoveUpdater(GetPartPosition);
            Model.PartRotation.RemoveUpdater(GetPartRotation);

            foreach (PhysicalCollisionController collisionController in CharacterContainer.PhysicalCollisionControllers)
            {
                collisionController.Dispose();
                collisionController.OnPreEnter -= OnPhysicsPreEnter;
                collisionController.OnEnter -= OnPhysicsEnter;
                collisionController.OnStay -= OnPhysicsStay;
                collisionController.OnExit -= OnPhysicsExit;
            }

            CharacterContainer.UseMarckController.Dispose();
            CharacterContainer.EnemyMarckController.Dispose();
            if (CharacterContainer.DoorTriggerController != null)
            {
                CharacterContainer.DoorTriggerController.Dispose();
            }

            UseTargetChecker.Dispose();
            EnemyTargetChecker.Dispose();

            if (CharacterContainer.AnimatorController != null)
            {
                CharacterContainer.AnimatorController.Dispose();
            }

            if (CharacterContainer.UrinePixelate != null)
            {
                CharacterContainer.UrinePixelate.Dispose();
            }

            if (_locationObjectController != null)
            {
                _locationObjectController.Dispose();
            }

            if (_avatarViewDescription.Breath)
            {
                SfxInstanceController breathSfx = CharacterContainer.BreathSfx;
                if (breathSfx != null)
                {
                    breathSfx.Stop(0f);
                }
            }

            _inited = false;
            _disposed = true;
        }

        // PORTED_RVA: 0x4bafc58
        public float GetUseRadius()
        {
            float radius = Math.Abs(CharacterContainer.UseRadius) >= 0.01f
                ? CharacterContainer.UseRadius
                : CharacterContainer.GetRadius();
            return Math.Max(0.7f, radius);
        }

        // PORTED_RVA: 0x4bafd14
        public CharacterController()
        {
        }
    }
}
