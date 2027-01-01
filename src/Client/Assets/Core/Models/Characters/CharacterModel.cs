// PORTED_CLASS: Assets.Core.Models.Characters.CharacterModel
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Any.NotifyHud;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Manager.GameEvents.Data;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Avatar;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Characters.Skins;
using Assets.Core.Models.DamageRules;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour;
using Assets.Core.Models.DomainSpecificLanguage.BehaviourContainer;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.ElementalDamageRules.HitProxy;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryItemBehaviour;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Assets.Core.Models.Location;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.Description;
using Assets.Core.Models.State;
using Assets.Core.Models.States;
using Assets.Core.Models.Tool;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using Client.Game.Battle.Location.Roads;
using Client.Models.Behaviour;
using Extensions;
using Kefir.Blackboard;
using UnityEngine;

namespace Assets.Core.Models.Characters
{
    public sealed class CharacterModel : LocationObjectModel, IEffectsOwner
    {
        public CharacterModelHitHandler OnBeforeHit;
        public CharacterModelHitHandler OnHit;
        private bool _isDead;
        public readonly UpdateParamProperty<Vector3, int> PartPosition = new UpdateParamProperty<Vector3, int>(Vector3.zero);
        public readonly UpdateParamProperty<Vector3, int> PartRotation = new UpdateParamProperty<Vector3, int>(Vector3.zero);
        public readonly HashSet<string> WeaponDamageFilter = new HashSet<string>();
        private const string CharacterId = "character_";
        private readonly Vector3Property _position;
        private readonly Vector3Property _rotation;
        private Vector3Property _spawnPosition;
        private readonly Dictionary<string, Vector3> _pointsOfInterest = new Dictionary<string, Vector3>();
        private readonly IResource _canUse;
        private readonly IResource _attitude;
        private readonly Dictionary<string, double> _behaviourVars;
        private readonly global::Kefir.Blackboard.Blackboard _blackboard = new global::Kefir.Blackboard.Blackboard();
        private string _savedBlackboardBehaviourId;
        private readonly List<RecoveryResource> _updateRecoveryResource = new List<RecoveryResource>();
        private readonly List<ConsumableResource> _updateConsumableResource = new List<ConsumableResource>();
        private readonly ActualProperty<Bounds> _boundsProperty;
        private readonly IDictionary<TargetType, IRaidTarget> _targets;
        private readonly ActualVector3Property _speedProperty;
        private readonly MaximumMoveBlendCalculator _maximumMoveBlendCalculator;
        private readonly IResource _health;
        private readonly IResource _minHealth;
        private readonly IState _blockHits;
        private readonly HitInfo _lastHitInfo = new HitInfo();
        private bool _targetPlayer;
        private string _targetIndex;
        private string _behaviourId;
        private float _maximumMoveBlend;
        private TagInventoryCell _weaponCell;
        private bool _isWeaponActivated;
        private IDeathReason _deathReason = new DeathReason();
        private Dictionary<string, string> _triggersAssociation;
        private IAttackTypeController _elementalAttackController = EmptyElementalAttackController.Instance;
        private bool _defaultConsumableRunning;
        private bool _areDynamicStatsAlreadyRestored;
        private bool _isAttached;
        private bool _isDisposed;
        private IHitProxy _hitProxy;

        // PORTED_RVA: 0x5e393fc
        // PORTED_RVA: 0x5e39534
        public event CharacterAnimationHandler Animated;

        // PORTED_RVA: 0x5e3966c
        // PORTED_RVA: 0x5e397a4
        public event CharacterStopAnimationHandler AnimationStopped;

        // PORTED_RVA: 0x5e398dc
        // PORTED_RVA: 0x5e39a14
        public event CharacterAnimatorSetIntegerHandler AnimatorSetInteger;

        // PORTED_RVA: 0x5e39b4c
        // PORTED_RVA: 0x5e39c84
        public event CharacterToolHandler ToolSet;

        // PORTED_RVA: 0x5e39dbc
        // PORTED_RVA: 0x5e39ef4
        public event CharacterSpeechHandler Talk;

        // PORTED_RVA: 0x5e3a02c
        // PORTED_RVA: 0x5e3a164
        public event CharacterLookAngle OnCharacterLookAngleChange;

        // PORTED_RVA: 0x5e3a29c
        // PORTED_RVA: 0x5e3a3d4
        public event CharacterModelHandler OnMakeDrop;

        // PORTED_RVA: 0x5e3a50c
        // PORTED_RVA: 0x5e3a644
        public event CharacterModelHandler Died;

        // PORTED_RVA: 0x5e3a77c
        // PORTED_RVA: 0x5e39324
        public event CharacterSoundHandler OnSoundPlay;

        // PORTED_RVA: 0x5e379a4
        // PORTED_RVA: 0x5e37c24
        public event Action<bool> WeaponSwitched;

        // PORTED_RVA: 0x5e37ea4
        // PORTED_RVA: 0x5e380ec
        public event Action MoveBlendChanged;

        // PORTED_RVA: 0x5e38334
        // PORTED_RVA: 0x5e385b4
        public event Action<Vector3, Vector3, bool, bool> OnChangePosition;

        // PORTED_RVA: 0x5e38834
        // PORTED_RVA: 0x5e38ab4
        public event Action<Vector3, Vector3, bool, bool, bool, bool> OnChangeUpdatePosition;

        // PORTED_RVA: 0x5e38d34
        // PORTED_RVA: 0x5e38fb4
        public event Action<Vector3> OnChangeRotation;

        // PORTED_RVA: 0x5e374d4
        // PORTED_RVA: 0x5e3771c
        public event Action BehaviourChanged;

        // PORTED_RVA: 0x5e374cc
        // PORTED_RVA: 0x5e374d0
        public event Action BehaviourVarChanged;

        // PORTED_RVA: 0x5e374c4
        // PORTED_RVA: 0x5e374c8
        public event Action TransportChanged;

        // PORTED_RVA: 0x5e37244
        // PORTED_RVA: 0x5e37248
        public event Action<string, float> ImpactApplied;

        public CharacterGender Gender { get; private set; }

        // PORTED_RVA: 0x5e3a84c
        public override bool IsDead => _isDead;

        // PORTED_RVA: 0x5e3a854
        public bool IsDisposed => _isDisposed;

        public bool SitOnBike { get; set; }
        public string PlaceholderName { get; set; }
        public int AggressionLevel { get; set; }
        public bool InitedPosition { get; private set; }

        // PORTED_RVA: 0x5e3a8a4
        public override Vector3 Position => _position.Value;

        // PORTED_RVA: 0x5e3a8c0
        public Vector3 Rotation => _rotation.Value;

        // PORTED_RVA: 0x5e3a8dc
        // PORTED_RVA: 0x5e3a954
        public Vector3? SpawnPosition
        {
            get => _spawnPosition != null ? _spawnPosition.Value : (Vector3?)null;
            set
            {
                if (_spawnPosition == null)
                {
                    _spawnPosition = AddProperty("spawn_position", new Vector3Property(value.Value));
                }
            }
        }

        public double TsCreate { get; private set; }
        public int PrefabIndex { get; private set; }
        public string Name { get; private set; }
        public double NextAttackTs { get; private set; }
        public TransportModel Transport { get; private set; }
        public IResourceCollection Stats { get; }
        public StatsBehaviours StatsBehaviours { get; }
        public IInventories Inventories { get; }
        public IInventories Equip { get; }
        public Dictionary<string, TagInventoryCell> TaggedEquip { get; private set; }
        public IInventories DragBox { get; }
        public Effects.Effects Effects { get; }
        public IStates States { get; }
        public PrimitiveProperty<Vector3[]> Path { get; }
        public IResource SpeedModifier { get; }
        public IResource RootEffectCount { get; }
        public float CurrentDpadSpeed { get; private set; }
        public IBehaviour Behaviour { get; private set; }
        public WeaponDescription DefaultWeaponDescription { get; }
        public WeaponDescription CurrentDefaultWeaponDescription { get; private set; }
        public ToolDescription DefaultToolDescription { get; }
        public bool IsPlayerCreated { get; private set; }
        public string LocationCharacterId { get; private set; }

        // PORTED_RVA: 0x5e3ab90
        public Attitude Attitude => (Attitude)(int)_attitude.GetAmount();

        // PORTED_RVA: 0x5e3ac50
        public bool CanUse => _canUse.GetAmount() > 0.0;

        public float CurrentSpeed { get; private set; }
        // LDOE_PATCH: Non-persistent runtime hit-stagger slow multiplier (enemies only, never saved)
        public float RuntimeHitSlowMultiplier { get; set; } = 1f;
        public Selection<ILocationObject> EnemyTarget { get; }
        public Selection<ILocationObject> UseTarget { get; }
        public Selection<ILocationObject> CurrentTarget { get; }
        public ActualProperty<bool> IsAiDriven { get; }

        // PORTED_RVA: 0x5e3ad30
        public Bounds Bounds => _boundsProperty.Value;

        // PORTED_RVA: 0x5e3ad74
        public bool IsLastHitCritical => _lastHitInfo.AdditionalInfo.Item3;

        // PORTED_RVA: 0x5e3ad90
        public HitElementalArmorModifier LastHitHitElementalArmorModifier => _lastHitInfo.HitElementalArmorModifier;

        // PORTED_RVA: 0x5e3ada8
        public bool LastHitIsManualSelected => _lastHitInfo.IsManualSelected;

        // PORTED_RVA: 0x5e3adc0
        public Vector3 LastHitPosition => _lastHitInfo.AdditionalInfo.Item1;

        // PORTED_RVA: 0x5e3addc
        public WeaponDescription LastWeapon => _lastHitInfo.HitOwner.Item2;

        // PORTED_RVA: 0x5e3adf4
        public int LastHitState => _lastHitInfo.AdditionalInfo.Item2;

        // PORTED_RVA: 0x5e3ae0c
        public CharacterModel LastHitCharacter => _lastHitInfo.HitOwner.Item1;

        // PORTED_RVA: 0x5e3ae24
        public string LastHitOverrideWeaponId => _lastHitInfo.OverrideWeaponIdForAnalytic;

        // PORTED_RVA: 0x5e3ae3c
        public bool IsManualSelected => Context?.Player?.Character?.ManualTarget == this;

        public CharacterModel ManualTarget { get; private set; }
        public bool WasHitByPlayer { get; private set; }

        // PORTED_RVA: 0x5e3aea4
        public bool TargetPlayer => _targetPlayer;

        // PORTED_RVA: 0x5e3aeac
        public string TargetIndex => _targetIndex;

        // PORTED_RVA: 0x5e3aeb4
        public IDeathReason DeathReason => _deathReason;

        public IBuilding CurrentTargetBuilding { get; private set; }
        public Queue<IBuilding> AttackQueue { get; private set; } = new Queue<IBuilding>();
        public CharacterSkins Skins { get; }

        // PORTED_RVA: 0x5e3aef4
        public IInventoryStack WeaponStack => _weaponCell?.Stack;

        // PORTED_RVA: 0x5e3af0c
        public IInventoryCell WeaponCell => _weaponCell;

        // PORTED_RVA: 0x5e3af14
        public WeaponDescription Weapon => GetWeaponDescription();

        // PORTED_RVA: 0x5e3af64
        public bool IsWeaponActivated => _weaponCell.IsEmpty() || _isWeaponActivated;

        public RotationClamp RotationClamp { get; private set; } = RotationClamp.CreateEmpty();
        public HashSet<string> Parties { get; }
        public AvatarDescription AvatarDescription { get; }

        // PORTED_RVA: 0x5e3afe4
        public bool IsCompanion => Context?.References?.Companions?.TryGetByAvatar(AvatarDescription?.Id, out _) ?? false;

        public double DeathTs { get; private set; }
        public bool DropMade { get; private set; }
        public CharacterHidingObjectsData HidingObjectsDataInstance { get; } = new CharacterHidingObjectsData();
        public ModelProperty<IElementalArmorModel> ElementalArmor { get; private set; }

        // PORTED_RVA: 0x5e3b10c
        public IElementalAttackDescription ElementalAttack => _elementalAttackController.ElementalAttack;

        public SurfaceModifiersApplicator SurfaceModifiersApplicator { get; }

        // PORTED_RVA: 0x5e3b1b4
        public SurfaceDescription SurfaceDescription => SurfaceModifiersApplicator?.SurfaceDescription;

        public Queue<ILocationAction> LocationActionsHistory { get; } = new Queue<ILocationAction>();

        // PORTED_RVA: 0x5e3b1d4
        public int Health => (int)_health.GetAmount();

        // PORTED_RVA: 0x5e3b294
        public global::Kefir.Blackboard.Blackboard Blackboard => _blackboard;

        // PORTED_RVA: 0x5e3b29c
        public CharacterModel(
            string uId,
            AvatarDescription avatarDescription,
            EntityContext context,
            IDictionary<string, object> initNode,
            bool isPlayerCreated = false,
            bool isOwnedByPlayer = false)
            : base(CharacterId + uId, context, context.References.LocationObjectDescriptions[avatarDescription.LocationObjectId], initNode)
        {
            AvatarDescription = avatarDescription;
            if (AvatarDescription.UseSkins)
            {
                Skins = new CharacterSkins(context, initNode.TryGetNode("skins"));
            }
            else
            {
                Skins = new EmptySkins(context);
            }

            Parties = initNode.GetHashSetString("parties");
            IsPlayerCreated = isPlayerCreated;
            IsPlayerCreated = initNode.GetBool("is_player_created", IsPlayerCreated);
            WasHitByPlayer = initNode.GetBool("was_hit_by_player", false);

            IDictionary<string, object> behaviourVarsNode = initNode.TryGetNode("behaviour_vars");
            _behaviourVars = new Dictionary<string, double>();
            if (behaviourVarsNode != null)
            {
                foreach (KeyValuePair<string, object> pair in behaviourVarsNode)
                {
                    _behaviourVars[pair.Key] = Convert.ToDouble(pair.Value);
                }
            }

            IDictionary<string, object> blackboardNode = initNode.TryGetNode("blackboard");
            if (blackboardNode.Count > 0)
            {
                _savedBlackboardBehaviourId = BlackboardSerializer.Default.Read(blackboardNode, _blackboard);
            }

            Name = initNode.GetString("name", string.Empty);
            LocationCharacterId = initNode.GetString("luid", string.Empty);
            Path = AddProperty("path", new NonSerializableProperty<Vector3[]>(null));

            IDictionary<string, object> statsNode = initNode.TryGetNode("stats");
            Stats = AddProperty(
                "stats",
                new ResourceCollection(
                    context.References.Stats.Select(resourceDescription =>
                        resourceDescription.Value.BuildResource(this, statsNode))));

            foreach (IResourceDescription resourceDescription in AvatarDescription.StatDescriptions.Values)
            {
                IResource statResource = resourceDescription.BuildResource(this, statsNode);
                Stats[resourceDescription.Id] = statResource;
            }

            Effects = AddProperty("effects", new Effects.Effects(this, context.References.Effects, initNode.TryGetNode("effects")));
            Effects.Changed += OnEffectsChanged;

            StatsBehaviours = AddProperty(
                "stats_behaviours",
                new StatsBehaviours(Stats, AvatarDescription.OverrideStatsBehaviours, initNode.TryGetNode("stats_behaviours")));

            RootEffectCount = Stats["root_effect_count"];
            _health = Stats["health"];
            _health.AmountChanged += OnHealthAmountChanged;
            _isDead = _health.GetAmount() <= 0.0;

            Inventories = AddProperty("inventories", new Inventories(this, IsDead || isOwnedByPlayer, initNode.TryGetNode("inventories")));
            Inventories.InventoryChanged += OnInventoriesChanged;

            Equip = AddProperty("equip", new Inventories(this, IsDead || isOwnedByPlayer, initNode.TryGetNode("equip")));
            Equip.InventoryChanged += OnEquipChanged;
            SetupWeaponCell();
            UpdateTaggedEquip();

            IDictionary<string, object> dragBoxNode = initNode.TryGetNode("drag_box");
            DragBox = AddProperty("drag_box", new Inventories(this, IsDead || isOwnedByPlayer, dragBoxNode));
            DragBox.InventoryChanged += OnDragBoxChanged;

            States = AddProperty("states", new States.States(this, context.References.States, initNode.TryGetNode("states")));
            States.Changed += OnStatesChanged;

            double _ = Context.TsNow.Now;
            TsCreate = initNode.GetDouble("ts_create");
            InitedPosition = initNode.GetBool("inited_position", false);

            List<float> positionList = initNode.GetFloatList("position");
            Vector3 initialPos = positionList.Count < 3
                ? Vector3.zero
                : new Vector3(positionList[0], positionList[1], positionList[2]);
            _position = AddProperty("position", new Vector3Property(initialPos));

            _boundsProperty = AddProperty("bounds", new ActualProperty<Bounds>(default(Bounds)));
            _speedProperty = AddProperty("speed", new ActualVector3Property(Vector3.zero));
            _speedProperty.UpdateProperty += UpdateSpeedProperty;

            List<float> rotationList = initNode.GetFloatList("rotation");
            Vector3 initialRot = rotationList.Count < 3
                ? Vector3.zero
                : new Vector3(rotationList[0], rotationList[1], rotationList[2]);
            _rotation = AddProperty("rotation", new Vector3Property(initialRot));

            List<float> spawnPositionList = initNode.GetFloatList("spawn_position");
            if (spawnPositionList.Count >= 3)
            {
                Vector3 initialSpawnPos = new Vector3(spawnPositionList[0], spawnPositionList[1], spawnPositionList[2]);
                _spawnPosition = AddProperty("spawn_position", new Vector3Property(initialSpawnPos));
            }
            else
            {
                _spawnPosition = null;
            }

            IDictionary<string, object> poiNode = initNode.TryGetNode("points_of_interest");
            foreach (string poiKey in poiNode.Keys)
            {
                List<float> poiCoords = poiNode.GetFloatList(poiKey);
                _pointsOfInterest.Add(poiKey, new Vector3(poiCoords[0], poiCoords[1], poiCoords[2]));
            }

            PrefabIndex = initNode.GetInt("prefab_index", 0);
            DefaultWeaponDescription = avatarDescription.DefaultWeapon;
            DefaultToolDescription = avatarDescription.DefaultTool;
            CurrentDefaultWeaponDescription = DefaultWeaponDescription;

            string behaviourId = initNode.GetString("behaviour", string.Empty);
            IBehaviourDescription behaviourDescription;
            if (!string.IsNullOrEmpty(behaviourId) && Context.References.Behaviours.TryGetValue(behaviourId, out IBehaviourContainer container))
            {
                _behaviourId = behaviourId;
                behaviourDescription = container.Behaviour;
            }
            else
            {
                _behaviourId = string.Empty;
                behaviourDescription = avatarDescription.Behaviour;
            }

            Behaviour = behaviourDescription.GetBehaviour();

            if (!string.IsNullOrEmpty(avatarDescription.DragBoxId) && dragBoxNode.Count == 0)
            {
                InitDragBox(avatarDescription);
            }

            _triggersAssociation = initNode.TryGetDictionary("triggers");
            SpeedModifier = Stats["move_speed_modifier"];
            _attitude = Stats["attitude"];
            _canUse = Stats["can_use"];
            UpdateRecoveryStats();

            DeathTs = initNode.GetDouble("death_ts", 0.0);
            DropMade = initNode.GetBool("drop_made", false);

            ElementalArmor = new ModelProperty<IElementalArmorModel>(EmptyElementalArmorModel.Instance);
            SetProperty("elemental_armor", ElementalArmor);

            IDictionary<string, object> armorNode = initNode.TryGetNode("elemental_armor");
            bool hasArmorNode = initNode.ContainsKey("elemental_armor");
            SetArmor(armorNode.GetString("type", string.Empty), armorNode, !hasArmorNode);

            _minHealth = Stats["min_health"];
            _blockHits = States["block_hits"];

            _targets = new Dictionary<TargetType, IRaidTarget>();
            _targets[TargetType.Loot] = null;
            _targets[TargetType.Put] = null;
            _targets[TargetType.Siege] = null;
            _targets[TargetType.SiegeLootTarget] = null;

            EnemyTarget = new Selection<ILocationObject>();
            UseTarget = new Selection<ILocationObject>();
            CurrentTarget = new Selection<ILocationObject>();

            IResource genderStat = Stats["gender"];
            genderStat.AmountChanged += OnGenderChanged;
            UpdateGender(genderStat);

            SurfaceModifiersApplicator = IsPlayerCreated ? new SurfaceModifiersApplicator(context, this, Stats) : null;
            _maximumMoveBlendCalculator = new MaximumMoveBlendCalculator(this);
            Attach();
            IsAiDriven = AddProperty("ai_driven", new ActualProperty<bool>(true));
            _maximumMoveBlend = GetMaximumMoveBlend();
            Effects.Init();
            RecreateElementalAttackController();
        }

        // PORTED_RVA: 0x5e401d8
        public void FinishCurrentAttack()
        {
            CurrentTargetBuilding = null;
            if (AttackQueue.Count > 0)
            {
                CurrentTargetBuilding = AttackQueue.Dequeue();
            }
        }

        // PORTED_RVA: 0x5e40270
        public void TryAttackNext(IBuilding building)
        {
            if (CurrentTargetBuilding == null)
            {
                CurrentTargetBuilding = building;
                return;
            }

            if (!AttackQueue.Contains(building))
            {
                AttackQueue.Enqueue(building);
            }
        }

        // PORTED_RVA: 0x5e3f41c
        private void UpdateRecoveryStats()
        {
            foreach (IResource stat in Stats.Values)
            {
                if (stat is RecoveryResource recovery)
                {
                    _updateRecoveryResource.Add(recovery);
                }
                else if (stat is ConsumableResource consumable)
                {
                    _updateConsumableResource.Add(consumable);
                }
            }
        }

        // PORTED_RVA: 0x5e3ff9c
        public void Attach()
        {
            if (_isDisposed || _isAttached)
            {
                return;
            }

            _isAttached = true;
            _maximumMoveBlendCalculator.MaximumMoveBlendChanged += OnMaximumMoveBlendChanged;
            _maximumMoveBlendCalculator.Attach();
        }

        // PORTED_RVA: 0x5e40538
        public void Detach()
        {
            if (!_isAttached)
            {
                return;
            }

            _isAttached = false;
            _maximumMoveBlendCalculator.MaximumMoveBlendChanged -= OnMaximumMoveBlendChanged;
            _maximumMoveBlendCalculator.Detach();
        }

        // PORTED_RVA: 0x5e40088
        private void RecreateElementalAttackController()
        {
            _elementalAttackController.Deactivate();
            _elementalAttackController = new ElementalAttackTypeController(this, _weaponCell);
            _elementalAttackController.Activate();
        }

        // PORTED_RVA: 0x5e407f0
        public void Dispose()
        {
            if (_isDisposed)
            {
                return;
            }

            _isDisposed = true;
            Context.ProducerScopes.NotifyOwnerGone(this);
            _blackboard.Parent = null;
            Detach();
            _maximumMoveBlendCalculator.Dispose();
        }

        // PORTED_RVA: 0x5e408c0
        public void RestoreDynamicStats()
        {
            if (_areDynamicStatsAlreadyRestored)
            {
                return;
            }

            foreach (global::Assets.Core.Models.Resources.DynamicResource.DynamicResource dynamicStat in Stats.Values.OfType<global::Assets.Core.Models.Resources.DynamicResource.DynamicResource>())
            {
                dynamicStat.RestoreModifiers();
            }

            _areDynamicStatsAlreadyRestored = true;
        }

        // PORTED_RVA: 0x5e40c1c
        public override void SetUId(string uid)
        {
            base.SetUId(CharacterId + uid);
        }

        // PORTED_RVA: 0x5e40c84
        private void OnGenderChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateGender(resource);
        }

        // PORTED_RVA: 0x5e3fba8
        private void UpdateGender(IResource resource)
        {
            Gender = (CharacterGender)(int)resource.GetAmount();
        }

        // PORTED_RVA: 0x5e40c88
        public void SetSpeedProperty(Vector3 speedVector)
        {
            _speedProperty.Value = speedVector;
        }

        // PORTED_RVA: 0x5e40ca4
        public void SetBounds(Bounds bounds)
        {
            _boundsProperty.Value = bounds;
        }

        // PORTED_RVA: 0x5e40ce8
        public void IncSpeedTrapState(float slowSpeed)
        {
            _maximumMoveBlendCalculator.IncSpeedTrapState(slowSpeed);
            OnMaximumMoveBlendChanged();
        }

        // PORTED_RVA: 0x5e40db0
        public void DecSpeedTrapState()
        {
            _maximumMoveBlendCalculator.DecSpeedTrapState();
            OnMaximumMoveBlendChanged();
        }

        // PORTED_RVA: 0x5e40df0
        public void ClearSpeedTrapState()
        {
            _maximumMoveBlendCalculator.ClearSpeedTrapState();
        }

        // PORTED_RVA: 0x5e3ed44
        private void UpdateTaggedEquip()
        {
            TaggedEquip = new Dictionary<string, TagInventoryCell>();
            foreach (IInventory part in Equip.InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    TagInventoryCell tagCell = (TagInventoryCell)cell;
                    TaggedEquip[tagCell.Tag] = tagCell;
                }
            }
        }

        // PORTED_RVA: 0x5e40e20
        public void SetNextAttackTs(double nextTs)
        {
            NextAttackTs = nextTs;
        }

        // PORTED_RVA: 0x5e40e28
        public void SetLookAngle(Vector3 lookAngle)
        {
            OnCharacterLookAngleChange?.Invoke(lookAngle);
        }

        // PORTED_RVA: 0x5e40e44
        internal void SetName(string name)
        {
            Name = name;
        }

        // PORTED_RVA: 0x5e40e54
        private void OnHealthAmountChanged(IResource resource, double oldValue, double newValue)
        {
            bool wasDead = IsDead;
            _isDead = newValue <= 0.0;
            if (IsDead && DeathTs == 0.0)
            {
                ResetDeathTs();
            }

            if (!wasDead && IsDead)
            {
                OnDied();
            }
        }

        // PORTED_RVA: 0x5e40ef4
        public void ResetDeathTs()
        {
            DeathTs = Context.TsNow.Now;
        }

        // PORTED_RVA: 0x5e411cc
        public void ResetCreateTs()
        {
            TsCreate = Context.TsNow.Now;
        }

        // PORTED_RVA: 0x5e4127c
        public void DragBoxDrop(Player player, LocationModel location, Vector3 position, Vector3 rotation)
        {
            if (DragBox.IsEmpty())
            {
                return;
            }

            IInventoryStack stack = DragBox.InventoryParts[0].Cells[0].Stack;
            new ConsumeInventoryItemBehaviour(EmptyRaw.Default).Use(player, location, this, DragBox, Context.References, stack);
            location.DragBoxDrop(stack, position, rotation);
        }

        // PORTED_RVA: 0x5e3eb8c
        private void SetupWeaponCell()
        {
            _weaponCell = Equip.Cells.OfType<TagInventoryCell>().FirstOrDefault(cell => cell.Tag == "weapon");
        }

        // PORTED_RVA: 0x5e4160c
        public void SetWeaponActivated(bool isActivated)
        {
            _isWeaponActivated = isActivated;
        }

        // PORTED_RVA: 0x5e41614
        public void SetTriggerAssociations(Dictionary<string, string> association)
        {
            _triggersAssociation = association;
        }

        // PORTED_RVA: 0x5e41624
        public string GetTrigger(string key)
        {
            _triggersAssociation.TryGetValue(key, out string result);
            return result ?? key;
        }

        // PORTED_RVA: 0x5e4169c
        public void CallPhrase(string phrase, NotifyHudType hudType, float duration, bool doTranslateTerm = true)
        {
            Talk?.Invoke(phrase, hudType, duration, doTranslateTerm);
        }

        // PORTED_RVA: 0x5e416bc
        public void CallAnimation(string animation, int animationIndex, string sound, int fx)
        {
            Animated?.Invoke(animation, animationIndex, sound, fx);
        }

        // PORTED_RVA: 0x5e416d8
        public void CallAnimationStop()
        {
            AnimationStopped?.Invoke();
        }

        // PORTED_RVA: 0x5e416f4
        public void CallAnimatorSetInteger(string animation, int value)
        {
            AnimatorSetInteger?.Invoke(animation, value);
        }

        // PORTED_RVA: 0x5e41710
        public void CallSetTool(string tool)
        {
            ToolSet?.Invoke(tool);
        }

        // PORTED_RVA: 0x5e4172c
        public void SetVar(string key, double value)
        {
            _behaviourVars[key] = value < 0.0 ? 0.0 : value;
            BehaviourVarChanged?.Invoke();
        }

        // PORTED_RVA: 0x5e417c4
        public void CallPlaySound(string sound)
        {
            OnSoundPlay?.Invoke(sound);
        }

        // PORTED_RVA: 0x5e417e0
        private void CallDied()
        {
            Died?.Invoke(this);
        }

        // PORTED_RVA: 0x5e41800
        public void NotifyImpactApplied(string impactId, float amount)
        {
            ImpactApplied?.Invoke(impactId, amount);
        }

        // PORTED_RVA: 0x5e4181c
        public double GetVar(string key)
        {
            return _behaviourVars.GetValueOrDefault(key);
        }

        // PORTED_RVA: 0x5e41878
        public bool ContainsVar(string key)
        {
            return _behaviourVars.ContainsKey(key);
        }

        // PORTED_RVA: 0x5e418d0
        public void ClearVars()
        {
            _behaviourVars.Clear();
        }

        // PORTED_RVA: 0x5e41920
        public void AddTarget(TargetType actionType, IRaidTarget target)
        {
            _targets[actionType] = target;
        }

        // PORTED_RVA: 0x65ccd18
        public T GetTarget<T>(TargetType actionType) where T : IRaidTarget
        {
            return (T)_targets[actionType];
        }

        // PORTED_RVA: 0x5e419dc
        public void ClearTarget(TargetType targetType)
        {
            _targets[targetType] = null;
        }

        // PORTED_RVA: 0x5e41a8c
        public void ClearLastHitCharacter()
        {
            _lastHitInfo.ResetHitOwner();
        }

        // PORTED_RVA: 0x5e41b38
        public void SetManualTarget(CharacterModel target)
        {
            ManualTarget = target;
        }

        // PORTED_RVA: 0x5e3af18
        private WeaponDescription GetWeaponDescription()
        {
            return GetCurrentWeaponItemDescription().GetWeaponDescription(this, Context.Arguments);
        }

        // PORTED_RVA: 0x5e41b48
        public WeaponItemDescription GetCurrentWeaponItemDescription()
        {
            string weaponId = "empty";
            if (_weaponCell != null && !_weaponCell.IsEmpty())
            {
                if (_weaponCell.Stack is IDurabilityInventoryStack durabilityStack)
                {
                    if (durabilityStack.Durability > 0 || !durabilityStack.DurabilityStackDescription.Brokeable)
                    {
                        weaponId = durabilityStack.Id;
                    }
                }
                else
                {
                    InventoryStackDescription description = _weaponCell.Stack.GetDescription();
                    AnalyticsManager.TrackClientError("error_id_19_reason_stack_" + description.Id, string.Empty);
                }
            }

            return Context.References.Items.Get<WeaponItemDescription>(weaponId);
        }

        // PORTED_RVA: 0x5e41e4c
        public void Init(string name, double tsCreate, int prefabIndex, IEntity location, IEntity player, string luid = "")
        {
            Name = name;
            TsCreate = tsCreate;
            PrefabIndex = prefabIndex;
            LocationCharacterId = luid;

            global::Assets.Core.Models.Arguments.Arguments initArgs = new global::Assets.Core.Models.Arguments.Arguments();
            if (player != null)
            {
                initArgs.AddString("luid", luid);
                initArgs.AddEntity("location", location);
                initArgs.AddEntity("player", player);

                ResourceCollection playerResources = player.Get<ResourceCollection>("resources");
                int playerLevel = playerResources.Get<IExperienceResource>("experience").CurrentLevelIndex + 1;
                initArgs.AddDouble("player_level", playerLevel);

                initArgs.AddDouble("player_first_loot", player.Get<ResourceCollection>("resources").Get<StaticResource>("player_first_loot").GetAmount());
                initArgs.AddDouble("player_first_loot_second_floor", player.Get<ResourceCollection>("resources").Get<StaticResource>("player_first_loot_second_floor").GetAmount());
                initArgs.AddDouble("bunker_chopper_tank_gift", player.Get<ResourceCollection>("resources").Get<StaticResource>("bunker_chopper_tank_gift").GetAmount());
            }

            AvatarDescription.PreCreationReward.Award(this, initArgs);

            global::Assets.Core.Models.Arguments.Arguments statArgs = new global::Assets.Core.Models.Arguments.Arguments();
            statArgs.AddEntity("character", this);
            foreach (KeyValuePair<string, IAmount> statPair in AvatarDescription.Stats)
            {
                IResource statResource = Stats[statPair.Key];
                double amount = statPair.Value.Generate(Context.Player, statArgs);
                statResource.SetAmount(amount);
            }

            string inventoryId = AvatarDescription.InventoryId;
            InventoryDescription inventoryDescr = Context.References.Inventories[inventoryId];
            Inventory inventory = new Inventory(this, inventoryId, 0, inventoryDescr, Inventories.Owned, EmptyRaw.Default);
            Inventories.AddInventory(inventory);

            string equipId = AvatarDescription.EquipId;
            InventoryDescription equipDescr = Context.References.Inventories[equipId];
            Inventory equip = new Inventory(this, equipId, 0, equipDescr, Equip.Owned, EmptyRaw.Default);
            Equip.AddInventory(equip);

            UpdateTaggedEquip();

            if (!string.IsNullOrEmpty(AvatarDescription.DragBoxId))
            {
                InitDragBox(AvatarDescription);
            }

            InitInventory(Equip, AvatarDescription.EquipItems);
            InitInventory(Inventories, AvatarDescription.InventoryItems);
            SetupWeaponCell();

            Behaviour = AvatarDescription.Behaviour.GetBehaviour();
            LocationModel locationModel = location as LocationModel;
            ApplyBlackboardParent(locationModel?.Blackboard);
            AvatarDescription.CreationReward.Award(this, initArgs);
            TryAwardItemPerkAvatarBonus(player);
            RecreateElementalAttackController();
        }

        // PORTED_RVA: 0x5e43508
        private void TryAwardItemPerkAvatarBonus(IEntity player)
        {
            ItemPerkBonusAwarder.TryAward(Context.References.ItemPerkBonuses.Avatars, AvatarDescription.Id, player, Inventories);
        }

        // PORTED_RVA: 0x5e43550
        public void AddLocationActionToHistory(ILocationAction action)
        {
            LocationActionsHistory.Enqueue(action);
            if (LocationActionsHistory.Count > 10)
            {
                LocationActionsHistory.Dequeue();
            }
        }

        // PORTED_RVA: 0x5e3f17c
        private void InitDragBox(AvatarDescription avatarDescription)
        {
            if (DragBox.InventoryParts.Count > 0)
            {
                return;
            }

            string dragBoxId = avatarDescription.DragBoxId;
            InventoryDescription dragBoxDescr = Context.References.Inventories[dragBoxId];
            Inventory dragBox = new Inventory(this, dragBoxId, 0, dragBoxDescr, DragBox.Owned, EmptyRaw.Default);
            DragBox.AddInventory(dragBox);
        }

        // PORTED_RVA: 0x5e435f0
        public void SetBehaviour(string behaviourId)
        {
            bool notInited = Behaviour == null || !Behaviour.Inited;
            if (!notInited)
            {
                Behaviour.Dispose(this);
            }

            _behaviourId = behaviourId;
            Behaviour = Context.References.Behaviours[_behaviourId].Behaviour.GetBehaviour();
            ApplyBlackboardParent(Context.Location?.Blackboard);
            _blackboard.ClearTransient();
            SeedBlackboardDefaults();
            if (!notInited)
            {
                Behaviour.Init(this);
            }

            BehaviourChanged?.Invoke();
        }

        // PORTED_RVA: 0x5e43a38
        public void InitBehaviour()
        {
            if (_savedBlackboardBehaviourId != null && _savedBlackboardBehaviourId != _behaviourId)
            {
                _blackboard.ClearTransient();
            }

            _savedBlackboardBehaviourId = null;
            ApplyBlackboardParent(Context.Location?.Blackboard);
            SeedBlackboardDefaults();
            Behaviour.Init(this);
        }

        // PORTED_RVA: 0x65ccf80
        public void SetBlackboardValue<T>(string key, T value)
        {
            BlackboardVariable variable = _blackboard.GetVariable(key);
            bool changed;
            if (variable == null)
            {
                changed = true;
            }
            else if (variable is BlackboardVariable<T> typedVariable)
            {
                changed = !EqualityComparer<T>.Default.Equals(typedVariable.Value, value);
            }
            else
            {
                changed = false;
            }

            _blackboard.SetValue(key, value);
            if (changed && IsSerializableBlackboardKey(key))
            {
                CryptoManager.SetDirty();
            }
        }

        // PORTED_RVA: 0x5e43b48
        private bool IsSerializableBlackboardKey(string key)
        {
            string blackboardDataId = Behaviour != null ? Behaviour.GetBlackboardDataId() : null;
            if (!string.IsNullOrEmpty(blackboardDataId) && Context.References.Blackboards.TryGetValue(blackboardDataId, out BlackboardDataDescription dataDescription))
            {
                return dataDescription.Data.IsSerializable(key);
            }

            return false;
        }

        // PORTED_RVA: 0x5e43988
        private void SeedBlackboardDefaults()
        {
            if (Behaviour == null)
            {
                return;
            }

            string blackboardDataId = Behaviour.GetBlackboardDataId();
            if (!string.IsNullOrEmpty(blackboardDataId) && Context.References.Blackboards.TryGetValue(blackboardDataId, out BlackboardDataDescription dataDescription))
            {
                dataDescription.Data.ApplyDefaults(_blackboard);
            }
        }

        // PORTED_RVA: 0x5e434b4
        private void ApplyBlackboardParent(global::Kefir.Blackboard.Blackboard locationBlackboard)
        {
            if (IsBlackboardLinkedToProducer())
            {
                return;
            }

            _blackboard.Parent = LinksToLocationScope() ? locationBlackboard : null;
        }

        // PORTED_RVA: 0x5e43c1c
        private bool IsBlackboardLinkedToProducer()
        {
            IBlackboardValues parent = _blackboard.Parent;
            return parent != null && parent.GetType() != typeof(global::Kefir.Blackboard.Blackboard);
        }

        // PORTED_RVA: 0x5e43cc0
        private bool LinksToLocationScope()
        {
            string blackboardDataId = Behaviour != null ? Behaviour.GetBlackboardDataId() : null;
            if (string.IsNullOrEmpty(blackboardDataId))
            {
                return false;
            }

            if (Context.References.Blackboards.TryGetValue(blackboardDataId, out BlackboardDataDescription dataDescription))
            {
                return dataDescription.ParentScope == BlackboardParentScope.Location;
            }

            return false;
        }

        // PORTED_RVA: 0x5e42d90
        private void InitInventory(IInventories inventories, IEnumerable<AvatarInventoryItemDescription> initData)
        {
            foreach (AvatarInventoryItemDescription itemData in initData)
            {
                string stackId = itemData.ItemId;
                int count = UnityEngine.Random.Range(itemData.MinAmount, itemData.MaxAmount + 1);
                InventoryStackDescription stackDescription = Context.References.InventoryStacks[stackId];
                IInventoryStack stack = FactoryManager.Factory.Build<IInventoryStack>(stackDescription.Type, stackId, stackDescription, EmptyRaw.Default);
                if (stack is IDurabilityInventoryStack durabilityStack)
                {
                    int maxDurability = durabilityStack.GetMaximumDurability();
                    durabilityStack.ChangeDurability(count - maxDurability);
                }
                else
                {
                    stack.ChangeAmount(count);
                }

                inventories.Add(stack);
            }
        }

        // PORTED_RVA: 0x5e43d7c
        public void ServerUpdate(double tsNow)
        {
            foreach (ConsumableResource consumable in _updateConsumableResource)
            {
                consumable.Update(tsNow);
            }

            foreach (RecoveryResource recovery in _updateRecoveryResource)
            {
                recovery.Update();
            }
        }

        // PORTED_RVA: 0x5e43fcc
        public void UpdateSurface(IRoadsController roadsController)
        {
            SurfaceModifiersApplicator?.UpdateSurface(roadsController);
        }

        // PORTED_RVA: 0x5e43fe0
        public void Move(Vector3 position, Vector3 rotation, bool sendEvent = true, bool strictConfirm = false, bool lightweightPhysics = false)
        {
            SetPosition(position, sendEvent, strictConfirm, true, lightweightPhysics);
            SetRotation(rotation, sendEvent);
        }

        // PORTED_RVA: 0x5e4422c
        public void SetPosition(Vector3 position, bool sendEvent = true, bool strictConfirm = false, bool adjustYPosition = true)
        {
            SetPosition(position, sendEvent, strictConfirm, adjustYPosition, false);
        }

        // PORTED_RVA: 0x5e44038
        private void SetPosition(Vector3 position, bool sendEvent, bool strictConfirm, bool adjustYPosition, bool lightweightPhysics)
        {
            Vector3 oldPosition = _position.Value;
            _position.Value = position;
            if (sendEvent)
            {
                OnChangeUpdatePosition?.Invoke(oldPosition, position, true, strictConfirm, adjustYPosition, lightweightPhysics);
            }

            OnChangePosition?.Invoke(oldPosition, _position.Value, sendEvent, strictConfirm);
        }

        // PORTED_RVA: 0x5e44234
        public void SetCustomPosition(Vector3 position)
        {
            _position.Value = position;
        }

        // PORTED_RVA: 0x5e44250
        public void SetDeathPosition(Vector3 position)
        {
            Vector3 oldPosition = _position.Value;
            _position.Value = position;
            OnChangePosition?.Invoke(oldPosition, _position.Value, false, false);
        }

        // PORTED_RVA: 0x5e44178
        public void SetRotation(Vector3 rotation, bool sendEvent = true)
        {
            Vector3 clampedRotation = RotationClamp.Clamp(rotation);
            _rotation.Value = clampedRotation;
            if (sendEvent)
            {
                OnChangeRotation?.Invoke(clampedRotation);
            }
        }

        // PORTED_RVA: 0x5e443b8
        public void SetRotationClamp(RotationClamp clamp)
        {
            RotationClamp = clamp;
            SetRotation(_rotation.Value, true);
        }

        // PORTED_RVA: 0x5e44400
        public void ClearRotationClamp()
        {
            RotationClamp = RotationClamp.CreateEmpty();
        }

        // PORTED_RVA: 0x5e4446c
        public void InitPosition()
        {
            InitedPosition = true;
        }

        // PORTED_RVA: 0x5e44478
        public void ChangeSpeed(float speed)
        {
            CurrentSpeed = speed;
        }

        // PORTED_RVA: 0x5e44480
        private Vector3 UpdateSpeedProperty()
        {
            return Quaternion.Euler(_rotation.Value) * Vector3.forward * CurrentSpeed;
        }

        // PORTED_RVA: 0x5e4456c
        public int StraightHit(int damage, HitSource hitSource = HitSource.None)
        {
            if (_blockHits.Activated)
            {
                return 0;
            }

            _lastHitInfo.SetStraight(hitSource);
            return InnerHit(damage, Position, null, 0, string.Empty);
        }

        // PORTED_RVA: 0x5e449c4
        public int Hit(
            int damage,
            Vector3 sourcePosition,
            IElementalAttackDescription elementalAttack,
            WeaponDescription weaponDescription,
            int hitState,
            CharacterModel character = null,
            HitSource hitSource = HitSource.None,
            bool critical = false,
            WeaponInventoryStack weaponStack = null,
            string sourceLabel = null,
            string overrideWeaponIdForAnalytic = null)
        {
            if (_blockHits.Activated)
            {
                return 0;
            }

            if (_hitProxy != null && _hitProxy.CheckActive())
            {
                _hitProxy.Hit(damage, sourcePosition, elementalAttack, weaponDescription, hitState, character, hitSource, critical, weaponStack, sourceLabel);
                return 0;
            }

            if (weaponDescription == null || WeaponDamageFilter.Count == 0 || WeaponDamageFilter.Contains(weaponDescription.Id))
            {
                HitElementalArmorModifier modifier = ElementalArmor.Value.CalculateElementalArmorModifierType(elementalAttack);
                _lastHitInfo.Set(hitSource, sourcePosition, hitState, critical, character, weaponDescription, modifier, IsManualSelected, weaponStack, overrideWeaponIdForAnalytic);

                if (character != null && !WasHitByPlayer)
                {
                    if (character.IsPlayerCreated || character.AvatarDescription.Tags.Contains("kill_as_player"))
                    {
                        WasHitByPlayer = true;
                    }
                }

                if (weaponDescription == null || !weaponDescription.IgnoredPenetrationTypes.Contains(WeaponDescription.PenetrationType.ElementalArmor))
                {
                    float calculatedDamage = ElementalArmor.Value.CalculateDamage(damage, elementalAttack);
                    damage = (int)Math.Round(calculatedDamage);
                }
            }
            else
            {
                damage = 0;
            }

            string avatarId = (character != null ? character.AvatarDescription.Id : null) ?? string.Empty;
            return InnerHit(damage, sourcePosition, weaponDescription, hitState, avatarId);
        }

        // PORTED_RVA: 0x5e447a8
        private int InnerHit(int damage, Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, string avatarId)
        {
            int dealtDamage = 0;
            if (damage > 0)
            {
                int currentHealth = (int)_health.GetAmount();
                int newHealth = ProcessHealthAmount(damage, currentHealth);
                dealtDamage = currentHealth - newHealth;
                if (dealtDamage != 0)
                {
                    OnBeforeHit?.Invoke(this, dealtDamage, sourcePosition, weaponDescription, hitState, avatarId);
                    _health.SetAmount(newHealth);
                }
            }

            AggressionLevel++;
            OnHit?.Invoke(this, dealtDamage, sourcePosition, weaponDescription, hitState, avatarId);
            return dealtDamage;
        }

        // PORTED_RVA: 0x5e45230
        public int Heal(int healAmount)
        {
            int currentHealth = (int)_health.GetAmount();
            if (healAmount != 0)
            {
                OnBeforeHit?.Invoke(this, -healAmount, Position, null, 0, string.Empty);
                _health.SetAmount(currentHealth + healAmount);
            }

            OnHit?.Invoke(this, -healAmount, Position, null, 0, string.Empty);
            return healAmount;
        }

        // PORTED_RVA: 0x5e450b4
        private int ProcessHealthAmount(int damage, int healthAmount)
        {
            int minHealth = (int)_minHealth.GetAmount();
            int clampedMin = minHealth;
            if (IsPlayerCreated)
            {
                Player player = Context.Player;
                if (minHealth < 2)
                {
                    clampedMin = 1;
                }

                if (player.GlobalMapMovement.IsInsideLocation)
                {
                    clampedMin = minHealth;
                }
            }

            int result = healthAmount - damage;
            if (result <= clampedMin)
            {
                result = clampedMin;
            }

            return result;
        }

        // PORTED_RVA: 0x5e4541c
        public void SwitchDefaultWeapon(string weaponId, bool urgentSet = true)
        {
            CurrentDefaultWeaponDescription = Context.References.Weapons[weaponId];
            WeaponSwitched?.Invoke(urgentSet);
        }

        // PORTED_RVA: 0x5e454cc
        private void CallWeaponSwitched(bool urgentSet)
        {
            WeaponSwitched?.Invoke(urgentSet);
        }

        // PORTED_RVA: 0x5e454ec
        public void SetPlayerTarget()
        {
            _targetPlayer = true;
            _targetIndex = null;
        }

        // PORTED_RVA: 0x5e45508
        public void SetTarget(string index)
        {
            _targetPlayer = false;
            _targetIndex = index;
        }

        // PORTED_RVA: 0x5e4551c
        public void ClearTarget()
        {
            _targetPlayer = false;
            _targetIndex = null;
        }

        // PORTED_RVA: 0x5e45534
        public void ClearUseTarget()
        {
            UseTarget.Item = null;
        }

        // PORTED_RVA: 0x5e45588
        public bool CheckPointOfInterest(string key)
        {
            return _pointsOfInterest.ContainsKey(key);
        }

        // PORTED_RVA: 0x5e455e0
        public Vector3 GetPointOfInterest(string key)
        {
            return _pointsOfInterest[key];
        }

        // PORTED_RVA: 0x5e45638
        public void SetPointOfInterest(string key, Vector3 position)
        {
            _pointsOfInterest[key] = position;
        }

        // PORTED_RVA: 0x5e456b8
        public void RemovePointOfInterest(string key)
        {
            _pointsOfInterest.Remove(key);
        }

        // PORTED_RVA: 0x5e45710
        private void OnInventoriesChanged(IInventories inventories)
        {
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5e45718
        private void OnEquipChanged(IInventories inventories)
        {
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5e45720
        private void OnDragBoxChanged(IInventories inventories)
        {
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5e45728
        private void OnEffectsChanged(global::Assets.Core.Models.Effects.IEffects effects)
        {
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5e45730
        private void OnStatesChanged(IStates states)
        {
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5e451c8
        private void CallBeforeHit(int damage, Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, string avatarId)
        {
            OnBeforeHit?.Invoke(this, damage, sourcePosition, weaponDescription, hitState, avatarId);
        }

        // PORTED_RVA: 0x5e451fc
        private void CallHit(int damage, Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, string avatarId)
        {
            OnHit?.Invoke(this, damage, sourcePosition, weaponDescription, hitState, avatarId);
        }

        // PORTED_RVA: 0x5e45738
        public void CallMakeDrop()
        {
            OnMakeDrop?.Invoke(this);
        }

        // PORTED_RVA: 0x5e45758
        public void SetParties(string partyId)
        {
            Parties.Add(partyId);
        }

        // PORTED_RVA: 0x5e3f89c
        public void SetArmor(string armorId, IDictionary<string, object> initNode, bool needEnable)
        {
            ElementalDamageRulesDescription rules = Context.References.ElementalDamageRules;
            IElementalArmorDescription armorDescription = rules.GetArmor(armorId);
            IElementalArmorModel armorModel = FactoryManager.Factory.Build<IElementalArmorModel>(armorDescription.Type, rules, armorDescription, initNode);
            ElementalArmor.Value = armorModel;
            if (needEnable)
            {
                armorModel.Enable(string.Empty);
            }
        }

        // PORTED_RVA: 0x5e457b0
        public void UnsetMakeDrop()
        {
            DropMade = false;
        }

        // PORTED_RVA: 0x5e40fa4
        private void OnDied()
        {
            global::Assets.Core.Models.Arguments.Arguments arguments = new global::Assets.Core.Models.Arguments.Arguments();
            arguments.AddEntity("character", this);
            arguments.AddEntity("location", Context.Location);

            _deathReason = new DeathReason(
                Context,
                _lastHitInfo.HitSource,
                _lastHitInfo.HitOwner.Item1,
                _lastHitInfo.HitOwner.Item2,
                _lastHitInfo.HitOwner.Item3,
                _lastHitInfo.OverrideWeaponIdForAnalytic);

            if (!DropMade)
            {
                CheckAndMakeDrop(arguments);
            }

            Context.ModelView.GameEventsManager.TriggerEvent(new EntityKilledEventData(AvatarDescription.Id));
            Context.Player.PlayerBattleModel.CharacterDeath(this, _deathReason, Position);
            Died?.Invoke(this);
        }

        // PORTED_RVA: 0x5e45a10
        private void CheckAndMakeDrop(IArguments arguments)
        {
            if (!CheckToCreateDrop())
            {
                return;
            }

            DropMade = true;
            Player _ = Context.Player;
            LocationModel location = Context.Location;
            DragBoxDrop(_, location, Position, Rotation);
            if (IsPlayerCreated)
            {
                return;
            }

            AvatarDescription.DeathReward.Award(Context.Player, arguments);
            MakeInventoryDrop(Context.Player, Inventories, Equip, Inventories);
        }

        // PORTED_RVA: 0x5e45c10
        public void MakeInventoryDrop(Player player, IInventories fromInventories, IInventories fromEquipInventories, IInventories resultInventories)
        {
            int itemsCount = fromInventories.OccupiedCellsCount() + fromEquipInventories.OccupiedCellsCount();
            string deadInventoryId = GetDeadInventory(itemsCount);
            InventoryDescription inventoryDescription = Context.References.Inventories[deadInventoryId];
            bool owned = GameManager.Instance.Player == player;
            Inventory deadInventory = new Inventory(this, deadInventoryId, 0, inventoryDescription, owned, EmptyRaw.Default);

            IEnumerable<IInventoryStack> inventoryLoot = GetLootFromInventories(fromInventories, new HashSet<string>());
            IEnumerable<IInventoryStack> equipLoot = GetLootFromInventories(fromEquipInventories, AvatarDescription.DisableDropEquip);
            List<IInventoryStack> allLoot = inventoryLoot.Union(equipLoot).ToList();

            CleanDisabledDrop(fromEquipInventories);
            resultInventories.RemoveInventories();
            resultInventories.AddInventory(deadInventory);

            IInventories reviveStash = player.GetReviveStash();
            foreach (IInventoryStack stack in allLoot)
            {
                if (IsPlayerCreated && stack.GetDescription().Tags.Contains("revive_stash"))
                {
                    reviveStash.Add(stack);
                }
                else
                {
                    resultInventories.Add(stack);
                }
            }

            OnMakeDrop?.Invoke(this);
        }

        // PORTED_RVA: 0x5e462f0
        private string GetDeadInventory(int itemsCount)
        {
            if (!string.IsNullOrEmpty(AvatarDescription.DeadInventoryId))
            {
                return AvatarDescription.DeadInventoryId;
            }

            IDictionary<string, int> deadInventories = Context.References.DeadInventories;
            foreach (string key in deadInventories.Keys)
            {
                if (deadInventories[key] >= itemsCount)
                {
                    return key;
                }
            }

            return string.Empty;
        }

        // PORTED_RVA: 0x5e466e4
        private IEnumerable<IInventoryStack> GetLootFromInventories(IInventories inventories, HashSet<string> disableDrop)
        {
            foreach (IInventory part in inventories.InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (!cell.IsEmpty() && !disableDrop.Contains(cell.Stack.Id))
                    {
                        yield return cell.Stack.Clone();
                    }
                }
            }
        }

        // PORTED_RVA: 0x5e46780
        private void CleanDisabledDrop(IInventories targetEquip)
        {
            HashSet<string> disableDrop = AvatarDescription.DisableDropEquip;
            List<IInventoryCell> cellsToClear = new List<IInventoryCell>();
            foreach (IInventory part in targetEquip.InventoryParts)
            {
                foreach (IInventoryCell cell in part.Cells)
                {
                    if (!cell.IsEmpty() && disableDrop.Contains(cell.Stack.Id))
                    {
                        cellsToClear.Add(cell);
                    }
                }
            }

            foreach (IInventoryCell cell in cellsToClear)
            {
                cell.Clear();
            }
        }

        // PORTED_RVA: 0x5e45bc8
        private bool CheckToCreateDrop()
        {
            return !DropMade && IsDead && !AvatarDescription.ForceDisappear;
        }

        // PORTED_RVA: 0x5e46e94
        public void ForceDisableConsumableRunning()
        {
            SetConsumableRunning(false);
        }

        // PORTED_RVA: 0x5e47180
        public void ResetConsumableRunningState()
        {
            Player player = Context.Player;
            if (!player.GlobalMapMovement.IsInsideLocation)
            {
                SetConsumableRunning(false);
                return;
            }

            LocationDescription location = Context.Player.GlobalMapMovement.GetLocation();
            LocationViewDescription viewDescription = Context.References.LocationsView[location.Id];
            SetConsumableRunning(viewDescription.IsUserConsumer);
        }

        // PORTED_RVA: 0x5e46e9c
        private void SetConsumableRunning(bool isRunning)
        {
            Stats.Get<ConsumableResource>("hunger").IsRunning = isRunning;
            Stats.Get<ConsumableResource>("thirst").IsRunning = isRunning;
            Stats.Get<ConsumableResource>("defecate").IsRunning = isRunning;
            Stats.Get<ConsumableResource>("cleanliness").IsRunning = isRunning;
        }

        // PORTED_RVA: 0x5e47254
        public void ClearDpadSpeed()
        {
            CurrentDpadSpeed = 0f;
        }

        // PORTED_RVA: 0x5e4725c
        public void SetDpadSpeed(float dpadSpeed)
        {
            float maxBlend = GetMaximumMoveBlend();
            CurrentDpadSpeed = dpadSpeed >= maxBlend ? maxBlend : dpadSpeed;
        }

        // PORTED_RVA: 0x5e47288
        public void SetTransport(TransportModel transportModel)
        {
            Transport = transportModel;
            TransportChanged?.Invoke();
        }

        // PORTED_RVA: 0x5e40050
        public float GetMaximumMoveBlend()
        {
            return _maximumMoveBlendCalculator.GetMaximumMoveBlend();
        }

        // PORTED_RVA: 0x5e472f8
        public float GetSpeed()
        {
            // LDOE_PATCH: Apply non-persistent hit-stagger slow multiplier
            return CurrentDpadSpeed * AvatarDescription.MoveSpeed * (float)SpeedModifier.GetAmount() * RuntimeHitSlowMultiplier;
        }

        // PORTED_RVA: 0x5e40d30
        private void OnMaximumMoveBlendChanged()
        {
            float newBlend = GetMaximumMoveBlend();
            if (Math.Abs(_maximumMoveBlend - newBlend) > 0.001f)
            {
                _maximumMoveBlend = newBlend;
                MoveBlendChanged?.Invoke();
            }
        }

        // PORTED_RVA: 0x5e473c4
        public bool CheckTool(IGatheredObject resource)
        {
            return resource.ToolFinder.CheckTool(this);
        }

        // PORTED_RVA: 0x5e474e4
        public bool CanBeStunned()
        {
            if (AvatarDescription.Tags.Contains("stun_resist"))
            {
                return false;
            }

            if (States.ContainsKey("stun_resist") && States["stun_resist"].Activated)
            {
                return false;
            }

            return !IsDead;
        }

        // PORTED_RVA: 0x5e476f4
        public void ChangeArmorDurability(int diffAmount, bool checkBlockHits = true)
        {
            if (checkBlockHits && _blockHits.Activated)
            {
                return;
            }

            if (_hitProxy != null && _hitProxy.CheckActive())
            {
                return;
            }

            bool isPlayerCharacter = UId == Context.Player.Character.UId;
            int absDiff = Math.Abs(diffAmount);
            foreach (IDurabilityInventoryStack armorStack in Equip.GetStacksByTag<IDurabilityInventoryStack>("armor"))
            {
                armorStack.ChangeDurability(diffAmount);
                if (armorStack.Durability == 0 && armorStack.DurabilityStackDescription.Brokeable)
                {
                    Equip.RemoveStack(armorStack);
                }

                if (isPlayerCharacter)
                {
                    Context.AnalyticsManager.LocationsAnalyticsAggregatorController.CustomTrack("armor", absDiff, string.Empty);
                }
            }
        }

        // PORTED_RVA: 0x5e47e08
        public Vector3 GetPointToFollow(Vector3 ownerPosition)
        {
            if (Transport != null)
            {
                return Transport.GetClosestPointToFollow(ownerPosition);
            }

            return Position;
        }

        // PORTED_RVA: 0x5e47e30
        public void SetHitProxy(IHitProxy hitProxy)
        {
            _hitProxy = hitProxy;
        }

        // PORTED_RVA: 0x5e47e40
        public void ResetDriveStates()
        {
            States.Deactivate("drive");
            States.Deactivate("drive_atv");
            States.Deactivate("drive_motorcycle");
            States.Deactivate("push_bike");
            _hitProxy = null;
        }

        // PORTED_RVA: 0x5e48098
        public void ResetHitProxy()
        {
            _hitProxy = null;
        }

        // PORTED_RVA: 0x5e480ac
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("name", Name);
            writer.NextValue();
            writer.WriteKeyValue("stats", Stats);
            writer.NextValue();
            writer.WriteKeyValue("inventories", Inventories);
            writer.NextValue();
            writer.WriteKeyValue("equip", Equip);
            writer.NextValue();
            writer.WriteKeyValue("drag_box", DragBox);
            writer.NextValue();
            writer.WriteKeyValue("effects", Effects);
            writer.NextValue();
            writer.WriteKeyValue("states", States);
            writer.NextValue();
            writer.WriteKeyValue("ts_create", TsCreate);
            writer.NextValue();
            writer.WriteKeyValue("is_player_created", IsPlayerCreated);
            writer.NextValue();
            writer.WriteKeyValue("was_hit_by_player", WasHitByPlayer);
            writer.NextValue();
            writer.WriteKeyValue("inited_position", InitedPosition);
            writer.NextValue();
            writer.WriteKeyValue("position", _position);
            writer.NextValue();
            writer.WriteKeyValue("rotation", _rotation);
            writer.NextValue();
            if (_spawnPosition != null)
            {
                writer.WriteKeyValue("spawn_position", _spawnPosition);
                writer.NextValue();
            }

            writer.WriteKeyValue("prefab_index", PrefabIndex);
            writer.NextValue();
            writer.WriteKeyValue("luid", LocationCharacterId);
            writer.NextValue();
            writer.WriteKeyValue("points_of_interest", _pointsOfInterest);
            writer.NextValue();
            writer.WriteKeyValue("triggers", _triggersAssociation);
            if (!string.IsNullOrEmpty(_behaviourId))
            {
                writer.NextValue();
                writer.WriteKeyValue("behaviour", _behaviourId);
            }

            writer.NextValue();
            writer.WriteKeyValue("parties", Parties);
            writer.NextValue();
            writer.WriteKeyValue("behaviour_vars", _behaviourVars);
            if (Behaviour != null)
            {
                string blackboardDataId = Behaviour.GetBlackboardDataId();
                if (!string.IsNullOrEmpty(blackboardDataId) && Context.References.Blackboards.TryGetValue(blackboardDataId, out BlackboardDataDescription dataDescription))
                {
                    BlackboardDataSerializationPolicy policy = new BlackboardDataSerializationPolicy(dataDescription.Data, _blackboard);
                    if (BlackboardSerializer.Default.HasValues(_blackboard, policy))
                    {
                        writer.NextValue();
                        writer.WriteKey("blackboard");
                        BlackboardSerializer.Default.Write(writer, _blackboard, policy, _behaviourId);
                    }
                }
            }

            writer.NextValue();
            writer.WriteKeyValue("death_ts", DeathTs);
            writer.NextValue();
            writer.WriteKeyValue("drop_made", DropMade);
            writer.NextValue();
            writer.WriteKeyValue("skins", Skins);
            writer.NextValue();
            writer.WriteKeyValue("location_object_id", LocationObjectId);
            if (!string.IsNullOrEmpty(LocationBlackboardKey))
            {
                writer.NextValue();
                writer.WriteKeyValue("location_blackboard_key", LocationBlackboardKey);
            }

            if (ElementalArmor.Value.IsSerializable)
            {
                writer.NextValue();
                writer.WriteKeyValue("elemental_armor", ElementalArmor.Value);
            }

            writer.WriteDictionaryEnd();
        }
    }
}
