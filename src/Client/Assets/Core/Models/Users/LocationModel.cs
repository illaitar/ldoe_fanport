// PORTED_CLASS: Assets.Core.Models.Users.LocationModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Grid;
using Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget;
using Assets.Core.Models.Builder.Rooms;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DataItems;
using Assets.Core.Models.DecorObjects;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.Requirement.RequirementObserver;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Location;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.Spawners;
using Assets.Core.Models.LocationCampfires;
using Assets.Core.Models.LocationEvent;
using Assets.Core.Models.LootObjects;
using Assets.Core.Models.Minigames;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.Transport;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using Client.Manager.NavMeshLinkStorage;
using Client.Models.Location;
using Core.Models.Builder;
using Extensions;
using Framework.Legacy.Core.Either;
using Kefir.Blackboard;
using Models.Unit;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;
using SelfRaidRewardResult = Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult.SelfRaidRewardResult;

namespace Assets.Core.Models.Users
{
    public sealed class LocationModel : Entity.Entity, ILocationNoiseData
    {
        private static readonly NavMeshPath NavMeshPath;
        public const int DefaultAreaMask = 21;
        private readonly ITsNow _tsNow;
        private string _activeGroundSettingsId;
        private MajorMinorPointOfInterestModel _lastCheckpointPointOfInterest;
        private readonly DebugDictionary<string, ILocationEvent> _events;
        private readonly Queue<SelfRaidRewardResult> _raidResults;
        private readonly DebugDictionary<string, bool> _triggers;
        private readonly DebugDictionary<string, bool> _tempTriggers;
        private readonly DebugDictionary<string, List<CharacterModel>> _parties;
        private readonly DebugDictionary<string, Vector3> _pointsOfInterest;
        private readonly DebugDictionary<ComponentParamId, string> _componentParamCache;
        private readonly global::Assets.Core.Models.Arguments.Arguments _arguments;
        private readonly List<LocationObjectModel> _objectsForRemoveOnLeaveLocation;
        private readonly List<IRequirementObserver> _siegeModeObservers;
        private bool _isAvatarsInZonesSpawned;
        private string _observedSiegeMode;
        public const float NavMeshOffsetSafetyMargin = 0.001f;
        public const float FallbackMaxOffsetFromNavmesh = 0.051f;
        private float _defaultMaxOffsetFromNavmesh;

        // PORTED_RVA: 0x5f7f998
        // PORTED_RVA: 0x5f7fa34
        public event LocationModelTriggerChangeHandler TriggerChanged;

        // PORTED_RVA: 0x5f7fad0
        // PORTED_RVA: 0x5f7fb6c
        public event LocationModelCreateDragBoxHandler NewDragBox;

        // PORTED_RVA: 0x5f7fc08
        // PORTED_RVA: 0x5f7fcb8
        public event Action<string, CharacterModel> PartyChanged;

        // PORTED_RVA: 0x5f7fd68
        public LocationEntityActions Actions { get; }

        // PORTED_RVA: 0x5f7fd70
        public LocationEntityActions ControlActions { get; }

        // PORTED_RVA: 0x5f7fd78
        public HysteresisZoneLocationObject HysteresisZoneLocationObject { get; }

        // PORTED_RVA: 0x5f7fd80
        public LocationComponentsManager LocationComponents { get; }

        // PORTED_RVA: 0x5f7fd88
        public LocationMinigames Minigames { get; }

        // PORTED_RVA: 0x5f7fd90
        public DynamicLoadingObjectsModel DynamicLoadingObjectsModel { get; }

        // PORTED_RVA: 0x5f7fd98
        public HidingObjects HidingObjects { get; }

        // PORTED_RVA: 0x5f7fda0
        public SbyteDataItems SbyteDataItems { get; }

        // PORTED_RVA: 0x5f7fda8
        public IntDataItems IntDataItems { get; }

        // PORTED_RVA: 0x5f7fdb0
        public FloatDataItems FloatDataItems { get; }

        // PORTED_RVA: 0x5f7fdb8
        public VectorDataItems VectorDataItems { get; }

        // PORTED_RVA: 0x5f7fdc0
        public IResourceCollection Resources { get; }

        // PORTED_RVA: 0x5f7fdc8
        public Dictionary<TargetType, List<IRaidTarget>> RaidObjects { get; }

        // PORTED_RVA: 0x5f7fdd0
        public BattleContext BattleContext { get; }

        // PORTED_RVA: 0x5f7fdd8
        public ResourceObjects.ResourceObjects ResourceObjects { get; }

        // PORTED_RVA: 0x5f7fde0
        public LocationObjects LocationObjects { get; }

        // PORTED_RVA: 0x5f7fde8
        public LootObjects.LootObjects LootObjects { get; }

        // PORTED_RVA: 0x5f7fdf0
        public DecorObjects.DecorObjects DecorObjects { get; }

        // PORTED_RVA: 0x5f7fdf8
        public DragBoxObjects.DragBoxObjects DragBoxObjects { get; }

        // PORTED_RVA: 0x5f7fe00
        public Characters.Characters Characters { get; }

        // PORTED_RVA: 0x5f7fe08
        public IndexedTransportModels LocationTransports { get; }

        // PORTED_RVA: 0x5f7fe10
        public LocationCampfiresCollection LocationCampfires { get; }

        // PORTED_RVA: 0x5f7fe18
        public global::Kefir.Blackboard.Blackboard Blackboard { get; }

        // PORTED_RVA: 0x5f7fe20
        public IBuilderModel BuilderModel { get; }

        // PORTED_RVA: 0x5f7fe28
        public IDictionary<string, ILocationEvent> Events => _events;

        // PORTED_RVA: 0x5f7fe30
        public IRoomsModel RoomsModel { get; }

        // PORTED_RVA: 0x5f7fe38
        public RoomBreachTracker RoomBreachTracker { get; }

        // PORTED_RVA: 0x5f7fe40
        public WallDecorBreakTracker WallDecorBreakTracker { get; }

        // PORTED_RVA: 0x5f7fe48
        public LocationDescription Description { get; }

        // PORTED_RVA: 0x5f7fe50
        public LocationViewDescription ViewDescription { get; }

        // PORTED_RVA: 0x5f7fe58
        public int Seed { get; }

        // PORTED_RVA: 0x5f7fe60
        public string LifecycleId { get; }

        // PORTED_RVA: 0x5f7fe68
        // PORTED_RVA: 0x5f7fe78
        public Vector3 NoiseShiftA { get; private set; }

        // PORTED_RVA: 0x5f7fe88
        // PORTED_RVA: 0x5f7fe90
        public float NoiseScaleA { get; private set; }

        // PORTED_RVA: 0x5f7fe98
        // PORTED_RVA: 0x5f7fea8
        public Vector3 NoiseShiftB { get; private set; }

        // PORTED_RVA: 0x5f7feb8
        // PORTED_RVA: 0x5f7fec0
        public float NoiseScaleB { get; private set; }

        // PORTED_RVA: 0x5f7fec8
        // PORTED_RVA: 0x5f7fed8
        public Vector3 NoiseShiftC { get; private set; }

        // PORTED_RVA: 0x5f7fee8
        // PORTED_RVA: 0x5f7fef0
        public float NoiseScaleC { get; private set; }

        // PORTED_RVA: 0x5f7fef8
        public Vector3 NoiseRgbIntensity => Description.NoiseRgbIntensity;

        // PORTED_RVA: 0x5f7ff18
        // PORTED_RVA: 0x5f7ff20
        public double LastUpdate { get; private set; }

        // PORTED_RVA: 0x5f7ff28
        // PORTED_RVA: 0x5f7ff30
        public bool NeedDrawTransportPointer { get; private set; }

        // PORTED_RVA: 0x5f7ff38
        public IntPrivate Version { get; }

        // PORTED_RVA: 0x5f7ff40
        public Dictionary<string, ValueTuple<LocationSpawnScenario, string>> ActiveScenarios { get; }

        // PORTED_RVA: 0x5f7ff48
        public Dictionary<string, MajorMinorPointOfInterestModel> ActiveMajorMinorPointsOfInterests { get; }

        // PORTED_RVA: 0x5f7ff50
        public Dictionary<string, UltraMinorPointOfInterestModel> ActiveUltraMinorPointsOfInterests { get; }

        // PORTED_RVA: 0x5f7ff58
        // PORTED_RVA: 0x5f7ff60
        public Dictionary<string, ValueTuple<LocationTransportDescription, string>> TransportsToSpawn { get; private set; }

        // PORTED_RVA: 0x5f7ff70
        public Dictionary<string, Vector3> EntranceSlots { get; }

        // PORTED_RVA: 0x5f7ff78
        // PORTED_RVA: 0x5f7ff80
        public Dictionary<string, IAmount> EntranceHeights { get; private set; }

        // PORTED_RVA: 0x5f7ff90
        public IArguments Arguments => _arguments;

        // PORTED_RVA: 0x5f7ff98
        public LocationSpawnHelper SpawnHelper { get; }

        // PORTED_RVA: 0x5f7ffa0
        public LocationSpawnerModel SpawnerModel { get; }

        // PORTED_RVA: 0x5f7ffa8
        public LocationSpawnerService SpawnerService { get; }

        // PORTED_RVA: 0x5f7ffb0
        // PORTED_RVA: 0x5f7ffb8
        public LocationGenerationState GenerationState { get; set; }

        // PORTED_RVA: 0x5f7c038
        public bool IsFirstCreated => GenerationState != LocationGenerationState.GenerationCompleted;

        // PORTED_RVA: 0x5f7ffc0
        public bool IsRadioDefenceActive => CheckTrigger("radio_defence_active");

        // PORTED_RVA: 0x5f800a4
        public string SiegeMode
        {
            get
            {
                foreach (SiegeModeDescription siegeMode in Description.SiegeModes)
                {
                    if (siegeMode.Requirement.Check(this, _arguments))
                    {
                        return siegeMode.Mode;
                    }
                }
                return Description.DefaultSiegeMode;
            }
        }

        // PORTED_RVA: 0x5f8dde4
        static LocationModel()
        {
            NavMeshPath = new NavMeshPath();
        }

        // PORTED_RVA: 0x5f80424
        public LocationModel(string id, EntityContext context, IEntity player, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context)
        {
            Blackboard = new global::Kefir.Blackboard.Blackboard();
            _events = new DebugDictionary<string, ILocationEvent>();
            _raidResults = new Queue<SelfRaidRewardResult>();
            _tempTriggers = new DebugDictionary<string, bool>();
            _parties = new DebugDictionary<string, List<CharacterModel>>();
            _pointsOfInterest = new DebugDictionary<string, Vector3>();
            _componentParamCache = new DebugDictionary<ComponentParamId, string>();
            EntranceSlots = new Dictionary<string, Vector3>();
            _objectsForRemoveOnLeaveLocation = new List<LocationObjectModel>();
            _siegeModeObservers = new List<IRequirementObserver>();
            _defaultMaxOffsetFromNavmesh = FallbackMaxOffsetFromNavmesh;

            _tsNow = tsNow;
            Description = Context.References.Locations[id];
            ViewDescription = Context.References.LocationsView[id];
            NeedDrawTransportPointer = Description.NeedDrawTransportPointer;

            GenerationState = (LocationGenerationState)initNode.GetInt("generation_state", 0);

            IDictionary<string, object> poiNode = initNode.TryGetNode("points_of_interest");
            foreach (string key in poiNode.Keys)
            {
                _pointsOfInterest.Add(key, LoadVector3(poiNode.GetFloatList(key), Vector3.zero));
            }

            Version = new IntPrivate(initNode.GetInt("version", 0));

            int defaultSeed = (int)Description.Seed.Generate(Context.Player, Context.Arguments);
            if (defaultSeed == -1)
            {
                defaultSeed = Random.Range(0, int.MaxValue);
            }
            Seed = initNode.GetInt("seed", defaultSeed);

            LifecycleId = initNode.GetString("lifecycle_id", Guid.NewGuid().ToString());

            _triggers = new DebugDictionary<string, bool>();
            IDictionary<string, object> triggersNode = initNode.TryGetNode("triggers");
            foreach (string key in triggersNode.Keys)
            {
                _triggers.Add(key, triggersNode.GetBool(key, false));
            }

            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
            _arguments.AddEntity("player", player);
            _arguments.AddEntity("location", this);

            _activeGroundSettingsId = initNode.GetString("active_ground_settings_id", "");
            if (string.IsNullOrEmpty(_activeGroundSettingsId))
            {
                _activeGroundSettingsId = ViewDescription.GroundSettings.CalcGroundSettingsId(Context.Player, _arguments);
            }

            GroundSettingsDescription groundSettings = GetActiveGroundSettings();
            NoiseShiftA = LoadVector3(initNode.GetFloatList("noise_shift_a"), groundSettings.GenerateNoiseShiftA(this));
            NoiseScaleA = initNode.GetFloat("noise_scale_a", groundSettings.GenerateNoiseScaleA(this));
            NoiseShiftB = LoadVector3(initNode.GetFloatList("noise_shift_b"), groundSettings.GenerateNoiseShiftB(this));
            NoiseScaleB = initNode.GetFloat("noise_scale_b", groundSettings.GenerateNoiseScaleB(this));
            NoiseShiftC = LoadVector3(initNode.GetFloatList("noise_shift_c"), groundSettings.GenerateNoiseShiftC(this));
            NoiseScaleC = initNode.GetFloat("noise_scale_c", groundSettings.GenerateNoiseScaleC(this));

            SpawnHelper = new LocationSpawnHelper(this);

            Characters = AddProperty("characters", new Characters.Characters(this, tsNow, context, initNode.TryGetNode("characters")));
            foreach (CharacterModel character in Characters)
            {
                foreach (string party in character.Parties)
                {
                    if (!_parties.TryGetValue(party, out List<CharacterModel> partyList))
                    {
                        partyList = new List<CharacterModel>();
                        _parties[party] = partyList;
                    }
                    partyList.Add(character);
                }
            }

            LocationObjects = AddProperty("location_objects", new LocationObjects(this, context, initNode.TryGetNode("location_objects")));
            LootObjects = AddProperty("loot_objects", new LootObjects.LootObjects(this, tsNow, new LootObjectsContext(context), initNode.TryGetNode("loot_objects")));
            ResourceObjects = AddProperty("resource_objects", new ResourceObjects.ResourceObjects(this, tsNow, new ResourceObjectContext(context.References), initNode.TryGetNode("resource_objects")));
            DragBoxObjects = AddProperty("drag_box_objects", new DragBoxObjects.DragBoxObjects(this, tsNow, new DragBoxObjectsContext(context), initNode.TryGetNode("drag_box_objects")));
            LocationTransports = AddProperty("transports", new IndexedTransportModels(this, tsNow, new TransportModelsContext(context), initNode.TryGetNode("transports")));
            LocationCampfires = AddProperty("campfires", new LocationCampfiresCollection(this, tsNow, new LocationCampfireContext(context), initNode.TryGetNode("campfires")));

            BuilderModel = AddProperty("builder", new BuilderModel(Description.Builder, Description.GridSizeX, Description.GridSizeZ, player, tsNow, initNode.TryGetNode("builder")));
            RoomsModel = AddProperty("rooms", Description.Builder.BuildRoomsModel(context, context.References, this));
            RoomBreachTracker = new RoomBreachTracker(context, BuilderModel, Description);
            WallDecorBreakTracker = new WallDecorBreakTracker(BuilderModel, Context.Player, this);

            LastUpdate = initNode.GetDouble("last_update", 0.0);

            Resources = AddProperty("resources", new ResourceCollection(Description.Resources.Select(resourceDescription => resourceDescription.Value.BuildResource(this, initNode.TryGetNode("resources")))));

            SbyteDataItems = new SbyteDataItems(initNode.TryGetNode("sbyte_data"));
            IntDataItems = new IntDataItems(initNode.TryGetNode("int_data"));
            FloatDataItems = new FloatDataItems(initNode.TryGetNode("float_data"));
            VectorDataItems = new VectorDataItems(initNode.TryGetNode("vector_data"));

            ClearDeadCharacters();
            ClearStashedDeadCharacters();

            RaidObjects = new Dictionary<TargetType, List<IRaidTarget>>
            {
                [TargetType.Siege] = new List<IRaidTarget>(),
                [TargetType.SiegeLootTarget] = new List<IRaidTarget>(),
                [TargetType.Loot] = new List<IRaidTarget>()
            };

            BattleContext = new BattleContext(
                Context.Player,
                Context.SyncContext,
                this,
                Context.References,
                Context.AnalyticsManager,
                tsNow,
                Context.ModelView,
                Context.Engine,
                Context.SyncUserNow,
                Context.LocationsManager);

            Actions = AddProperty("actions", new LocationEntityActions());
            ControlActions = AddProperty("location_control_actions", new LocationEntityActions());
            HysteresisZoneLocationObject = new HysteresisZoneLocationObject("hysteresis_zone", Description);
            Minigames = new LocationMinigames();
            DynamicLoadingObjectsModel = new DynamicLoadingObjectsModel();
            LocationComponents = new LocationComponentsManager(Context.References, this, initNode.TryGetNode("components"));

            ActiveScenarios = CreateActiveScenarios(initNode.GetHashSetString("active_scenarios"));
            ActiveMajorMinorPointsOfInterests = initNode.TryGetNode("active_major_minor_points_of_interests")
                .ToDictionary(x => x.Key, x => new MajorMinorPointOfInterestModel(x.Key, x.Value.AsNode()));
            _lastCheckpointPointOfInterest = ActiveMajorMinorPointsOfInterests.GetValueOrDefault(initNode.GetString("last_checkpoint_point_of_interest", ""));
            ActiveUltraMinorPointsOfInterests = initNode.TryGetNode("active_ultra_minor_points_of_interests")
                .ToDictionary(x => x.Key, x => new UltraMinorPointOfInterestModel(x.Value.AsNode()));

            DecorObjects = new DecorObjects.DecorObjects();
            SpawnHelper.SpawnDecorObjects(ActiveScenarios.Values.GetDecorObjects(ViewDescription.DecorObjects, ViewDescription.DecorPlaces), ActiveUltraMinorPointsOfInterests);

            EnsureBuilderGridSpawn();
            TransportsToSpawn = CreateTransportsToSpawn();
            PopulateEntranceSlotsToPointsOfInterests();
            RebuildEntranceSlots();
            EntranceHeights = CreateEntranceHeights();

            HidingObjects = new HidingObjects(this, initNode.TryGetNode("hiding_objects_settings"));
            _isAvatarsInZonesSpawned = initNode.GetBool("is_avatars_in_zones_spawned", false);
            SpawnerModel = new LocationSpawnerModel(initNode.TryGetNode("spawners"), initNode.GetBool("spawners_work_done", false));
            SpawnerService = new LocationSpawnerService(this, SpawnerModel);

            if (initNode.Count > 0)
            {
                SpawnHelper.SpawnEvents(ActiveScenarios.Values.GetLocationEvents(Description.Events), _events);
            }

            Characters.Removed += ClearPartiesOnCharacterRemoved;

            Dictionary<string, (LocationSpawnScenario, string)> CreateActiveScenarios(HashSet<string> activeScenarioIds)
            {
                var result = new Dictionary<string, (LocationSpawnScenario, string)>(activeScenarioIds.Count);
                foreach (string activeScenarioId in activeScenarioIds)
                {
                    (string scenarioId, string pointOfInterestId) = ParseActiveScenarioId(activeScenarioId);
                    LocationSpawnScenario scenario = Context.References.LocationSpawnScenarios[scenarioId];
                    result.Add(scenarioId, (scenario, pointOfInterestId));
                }
                return result;
            }
        }

        // PORTED_RVA: 0x5f83494
        private void EnsureBuilderGridSpawn()
        {
            string builderGridId = Description.Builder?.BuilderGridId;
            if (string.IsNullOrEmpty(builderGridId) || !Context.References.BuilderGrids.ContainsKey(builderGridId))
            {
                return;
            }

            IBuilderGridDescription resolvedGrid = BuilderModel.ResolvedGrid;
            if (!resolvedGrid.HasLockMechanism)
            {
                return;
            }

            foreach (string scenarioId in resolvedGrid.SpawnScenarioIds)
            {
                if (string.IsNullOrEmpty(scenarioId) || BuilderModel.IsSpawnScenarioDone(scenarioId))
                {
                    continue;
                }

                if (Context.References.LocationSpawnScenarios.TryGetValue(scenarioId, out LocationSpawnScenario scenario) && scenario.LocationObjects != null)
                {
                    var locationObjects = new List<(string, LocationObjectGenerateDescription, string, string)>();
                    foreach (KeyValuePair<string, LocationObjectGenerateDescription> kvp in scenario.LocationObjects)
                    {
                        locationObjects.Add((kvp.Key, kvp.Value, string.Empty, scenarioId));
                    }
                    if (locationObjects.Count > 0)
                    {
                        SpawnHelper.SpawnLocationObjects(locationObjects);
                    }
                }

                BuilderModel.MarkSpawnScenarioDone(scenarioId);
            }
        }

        // PORTED_RVA: 0x5f84800
        public void Init(List<string> requestedScenarioIds = null)
        {
            Version.SetValue(Description.Version);
            Description.CreationReward.Award(this, _arguments);
            ActivateScenarios(requestedScenarioIds);
            BuilderModel.InitBuilderFromDescription(this);
            LocationComponents.InitComponentsFromDescription();
            LastUpdate = _tsNow.Now;
        }

        // PORTED_RVA: 0x5f849f0
        private void ActivateScenarios(List<string> requestedScenarioIds)
        {
            ActivateLocationScenarios();
            ActivatePointsOfInterestsScenarios();
            SpawnScenariosObjects();

            // PORTED_RVA: 0x5f84a58
            void ActivateLocationScenarios()
            {
                ActiveScenarios.Clear();
                foreach (string scenarioId in Description.LocationScenarioSpawnRules.GetSpawnScenarioIds(Context.Player, _arguments, requestedScenarioIds))
                {
                    LocationSpawnScenario scenario = Context.References.LocationSpawnScenarios[scenarioId];
                    ActiveScenarios.Add(scenarioId, (scenario, string.Empty));
                }
            }

            // PORTED_RVA: 0x5f84e50
            void ActivatePointsOfInterestsScenarios()
            {
                ActiveMajorMinorPointsOfInterests.Clear();
                ActiveUltraMinorPointsOfInterests.Clear();

                IEnumerable<(LocationSpawnScenario scenario, MajorMinorPointOfInterestModel.Data pointOfInterest)> generatedMajorMinor =
                    Context.Player.PointOfInterestProvider.GeneratePointsOfInterests(this, _arguments, out IReadOnlyList<UltraMinorPointOfInterestModel.Data> ultraMinorPoints);

                foreach ((LocationSpawnScenario scenario, MajorMinorPointOfInterestModel.Data pointOfInterest) in generatedMajorMinor)
                {
                    ActiveScenarios.Add(CreateActiveScenarioId(scenario.Id, pointOfInterest.Description.Id), (scenario, pointOfInterest.Description.Id));
                    ActiveMajorMinorPointsOfInterests.Add(pointOfInterest.Description.Id, new MajorMinorPointOfInterestModel(pointOfInterest));
                }

                if (ultraMinorPoints != null)
                {
                    foreach (UltraMinorPointOfInterestModel.Data ultraMinor in ultraMinorPoints)
                    {
                        ActiveUltraMinorPointsOfInterests.Add(ultraMinor.InstanceId, new UltraMinorPointOfInterestModel(ultraMinor));
                    }
                }

                string bigPoints = string.Join(",", ActiveMajorMinorPointsOfInterests.Values
                    .Where(point => point.Description.SizeType == MajorMinorPointOfInterestDescription.Size.Major)
                    .Select(point => point.Description.Id));

                string mediumPoints = string.Join(",", ActiveMajorMinorPointsOfInterests.Values
                    .Where(point => point.Description.SizeType == MajorMinorPointOfInterestDescription.Size.Minor)
                    .Select(point => point.Description.Id));

                int creationCount = Context.Player.PlayerStorages.GetModel("location_creation_counts").PropertiesNode.GetInt(Id, 0);
                Context.AnalyticsManager.CustomTrack(true, false, "map_generated", "map_generated_big", bigPoints, creationCount, "");
                Context.AnalyticsManager.CustomTrack(true, false, "map_generated", "map_generated_medium", mediumPoints, creationCount, "");
            }

            // PORTED_RVA: 0x5f859cc
            void SpawnScenariosObjects()
            {
                foreach ((LocationSpawnScenario scenario, string _) in ActiveScenarios.Values)
                {
                    scenario.SpawnReward.Award(this, _arguments);
                }

                var scenarios = ActiveScenarios.Values;
                ResourceObjects.AddItems(SpawnHelper.GetResourceObjects(scenarios.GetResourceObjects(Description.ResourceObjects)));
                SpawnLootObjects();
                DragBoxObjects.AddItems(SpawnHelper.GetDragBoxObjects(scenarios.GetDragBoxes(Description.DragBoxObjects)));
                LocationCampfires.AddItems(LocationSpawnHelper.GetCampfires(Description.Campfires));
                TransportsToSpawn = CreateTransportsToSpawn();
                SpawnHelper.SpawnTransports(TransportsToSpawn);
                SpawnHelper.SpawnLocationObjects(scenarios.GetLocationObjects(Description.LocationObjects));
                SpawnHelper.SpawnDecorObjects(scenarios.GetDecorObjects(ViewDescription.DecorObjects, ViewDescription.DecorPlaces), ActiveUltraMinorPointsOfInterests);
                SpawnHelper.SpawnAvatars(scenarios.GetAvatars(Description.Avatars));
                SpawnHelper.SpawnEvents(scenarios.GetLocationEvents(Description.Events), _events);
                PopulateEntranceSlotsToPointsOfInterests();
                RebuildEntranceSlots();
                EntranceHeights = CreateEntranceHeights();

                // PORTED_RVA: 0x5f8de60
                void SpawnLootObjects()
                {
                    SpawnLootObject(SpawnHelper.GetLootObjects(scenarios.GetLootObjects(Description.LootObjects), LootObjects));
                }
            }
        }

        // PORTED_RVA: 0x5f85e20
        public void SpawnLootObject(IEnumerable<ValueTuple<ValueTuple<LootObjectModel, string>, string>> lootObjects)
        {
            var poiLootIds = new Dictionary<string, HashSet<string>>();
            foreach (((LootObjectModel model, string uid), string pointOfInterestId) in lootObjects)
            {
                LootObjects.AddItem(model, uid);
                if (!string.IsNullOrEmpty(pointOfInterestId))
                {
                    if (!poiLootIds.TryGetValue(pointOfInterestId, out HashSet<string> ids))
                    {
                        ids = new HashSet<string>();
                        poiLootIds.Add(pointOfInterestId, ids);
                    }
                    ids.Add(uid);
                }
            }

            foreach (KeyValuePair<string, HashSet<string>> kvp in poiLootIds)
            {
                ActiveMajorMinorPointsOfInterests[kvp.Key].SetLootObjects(kvp.Value);
            }
        }

        // PORTED_RVA: 0x5f86394
        public void SpawnAvatarsInZones()
        {
            if (_isAvatarsInZonesSpawned)
            {
                return;
            }

            _isAvatarsInZonesSpawned = true;
            IEnumerable<LocationCharacterDescription> avatars = ActiveScenarios.Values.GetAvatars(Description.Avatars);
            IEnumerable<(string, SpawnZoneDescription, string)> spawnZones = ActiveScenarios.Values.GetSpawnZones(Description.SpawnZones);
            SpawnHelper.SpawnAvatarsInZones(avatars, spawnZones, Seed);
        }

        // PORTED_RVA: 0x5f86460
        public void RunSpawners()
        {
            SpawnerService.RunSpawners();
        }

        // PORTED_RVA: 0x5f86478
        public bool RunSpawner(string spawnerId, bool isSerialized = true)
        {
            return SpawnerService.RunSpawner(spawnerId, isSerialized);
        }

        // PORTED_RVA: 0x5f86494
        private void ClearPartiesOnCharacterRemoved(IndexedCollection<CharacterModel, CharactersContext> collection, CharacterModel character)
        {
            foreach (string partyId in character.Parties)
            {
                if (_parties.TryGetValue(partyId, out List<CharacterModel> party))
                {
                    party.Remove(character);
                    CallPartyChanged(partyId, character);
                }
            }
        }

        // PORTED_RVA: 0x672ed8c
        public T GetLocationComponent<T>(string componentId) where T : ILocationComponent
        {
            return LocationComponents.GetLocationComponent<T>(componentId);
        }

        // PORTED_RVA: 0x5f86678
        public void AddPointOfInterest(string id, Vector3 point)
        {
            _pointsOfInterest[id] = point;
        }

        // PORTED_RVA: 0x5f866f8
        public bool RemovePointOfInterest(string id)
        {
            return _pointsOfInterest.Remove(id);
        }

        // PORTED_RVA: 0x5f86750
        public ValueTuple<bool, Vector3> GetPointOfInterest(string id)
        {
            if (_pointsOfInterest.TryGetValue(id, out Vector3 point))
            {
                return (true, point);
            }
            return (false, Vector3.zero);
        }

        // PORTED_RVA: 0x5f86830
        public bool CheckPointOfInterest(string pointId)
        {
            return _pointsOfInterest.ContainsKey(pointId);
        }

        // PORTED_RVA: 0x5f80008
        public bool CheckTrigger(string trigger)
        {
            if (!_tempTriggers.TryGetValue(trigger, out bool value))
            {
                if (!_triggers.TryGetValue(trigger, out value))
                {
                    return false;
                }
            }
            return value;
        }

        // PORTED_RVA: 0x5f86888
        public Vector3[] FindPath(Vector3 ownerPosition, Vector3 targetPosition, float indent = 0.5f, int areaMask = 21)
        {
            if (NavMesh.CalculatePath(ownerPosition, targetPosition, areaMask, NavMeshPath))
            {
                Vector3[] corners = NavMeshPath.corners;
                Vector3 last = corners[corners.Length - 1];
                float dx = last.x - targetPosition.x;
                float dz = last.z - targetPosition.z;
                if (dx * dx + dz * dz <= indent * indent)
                {
                    return corners;
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5f869bc
        public Vector3[] FindPathToNearestObstacle(Vector3 ownerPosition, Vector3 targetPosition, float indent = 0.5f, int areaMask = 21)
        {
            if (NavMesh.Raycast(ownerPosition, targetPosition, out NavMeshHit hit, areaMask))
            {
                if (NavMesh.CalculatePath(ownerPosition, hit.position, areaMask, NavMeshPath))
                {
                    Vector3[] corners = NavMeshPath.corners;
                    Vector3 last = corners[corners.Length - 1];
                    float dx = last.x - hit.position.x;
                    float dz = last.z - hit.position.z;
                    if (dx * dx + dz * dz <= indent * indent)
                    {
                        return corners;
                    }
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5f86b44
        public IEither<Unit, Vector3> FindNearestPointOnNavMesh(Vector3 startPoint, float maxDistance = 0.5f, int areaMask = -1)
        {
            if (NavMesh.SamplePosition(startPoint, out NavMeshHit hit, maxDistance, areaMask))
            {
                return new Right<Unit, Vector3>(hit.position);
            }
            return new Left<Unit, Vector3>(Unit.unit);
        }

        // PORTED_RVA: 0x5f86c70
        public void SetDefaultMaxOffsetFromNavmesh(float maxOffsetFromNavmesh)
        {
            _defaultMaxOffsetFromNavmesh = maxOffsetFromNavmesh;
        }

        // PORTED_RVA: 0x5f86c78
        public bool CheckPointOnNavMesh(Vector3 point, int areaMask = -1, float? maxOffsetFromNavmesh = null, bool ignoreYPosition = false)
        {
            float maxDistance = maxOffsetFromNavmesh ?? _defaultMaxOffsetFromNavmesh;
            Vector3 sourcePosition = ignoreYPosition ? new Vector3(point.x, 0f, point.z) : point;
            return NavMesh.SamplePosition(sourcePosition, out _, maxDistance, areaMask);
        }

        // PORTED_RVA: 0x5f86d40
        public bool CheckPointCloseToBridge(Vector3 point, float maxOffsetFromBridge = 0.1f)
        {
            return NavMeshBridgeStorage.IsPointCloseToBridge(point, maxOffsetFromBridge);
        }

        // PORTED_RVA: 0x5f86dc0
        public void SetRaidTargets(List<IRaidTarget> siege, List<IRaidTarget> siegeLootTable, List<IRaidTarget> loot)
        {
            RaidObjects[TargetType.Siege] = siege;
            RaidObjects[TargetType.SiegeLootTarget] = siegeLootTable;
            RaidObjects[TargetType.Loot] = loot;
        }

        // PORTED_RVA: 0x5f86e5c
        public IRaidTarget GetRaidTarget(TargetType actionType)
        {
            List<IRaidTarget> list = RaidObjects[actionType];
            IRaidTarget target = list.FirstOrDefault();
            list.RemoveAt(0);
            return target;
        }

        // PORTED_RVA: 0x5f86f0c
        public void ReturnRaidTarget(TargetType actionType, IRaidTarget raidTarget)
        {
            RaidObjects[actionType].Insert(0, raidTarget);
        }

        // PORTED_RVA: 0x5f86f98
        public void SetTrigger(string trigger, bool value, bool temporary = false)
        {
            DebugDictionary<string, bool> target = temporary ? _tempTriggers : _triggers;
            bool existed = target.TryGetValue(trigger, out bool prev);
            bool changed = prev != value;
            target[trigger] = value;
            Context.AnalyticsManager.LocationTrigger(Id, trigger);
            TriggerChanged?.Invoke(trigger, value);
            if ((!existed || changed) && !temporary)
            {
                CryptoManager.LastChangeTs++;
                CryptoManager.SetDirty();
            }
        }

        // PORTED_RVA: 0x5f8717c
        public void RemoveTrigger(string trigger)
        {
            if (!_tempTriggers.Remove(trigger) && _triggers.Remove(trigger))
            {
                CryptoManager.LastChangeTs++;
                CryptoManager.SetDirty();
            }
        }

        // PORTED_RVA: 0x5f8715c
        private void CallTriggerChange(string triggerId, bool value)
        {
            TriggerChanged?.Invoke(triggerId, value);
        }

        // PORTED_RVA: 0x5f872a0
        public IEnumerable<CharacterModel> GetParty(string partyId)
        {
            if (_parties.TryGetValue(partyId, out List<CharacterModel> party))
            {
                foreach (CharacterModel character in party)
                {
                    yield return character;
                }
            }
        }

        // PORTED_RVA: 0x5f87330
        public void AddToParty(string partyId, CharacterModel character)
        {
            if (!_parties.ContainsKey(partyId))
            {
                _parties.Add(partyId, new List<CharacterModel>());
            }
            _parties[partyId].Add(character);
            character.SetParties(partyId);
            PartyChanged?.Invoke(partyId, character);
        }

        // PORTED_RVA: 0x5f874e4
        public void RemoveFromParty(string partyId, CharacterModel character)
        {
            if (_parties.TryGetValue(partyId, out List<CharacterModel> party))
            {
                party.Remove(character);
                PartyChanged?.Invoke(partyId, character);
            }
        }

        // PORTED_RVA: 0x5f8665c
        private void CallPartyChanged(string partyId, CharacterModel character)
        {
            PartyChanged?.Invoke(partyId, character);
        }

        // PORTED_RVA: 0x5f8305c
        private Vector3 LoadVector3(List<float> initNode, Vector3 defaultValue)
        {
            if (initNode != null && initNode.Count >= 3)
            {
                return new Vector3(initNode[0], initNode[1], initNode[2]);
            }
            return defaultValue;
        }

        // PORTED_RVA: 0x5f875a0
        public byte FindNearResource(out IGatheredObject findResult, ICollection<string> items, Vector3 position, CharacterModel character, ICollection<IGatheredObject> ignoreResource)
        {
            findResult = null;
            int findResource = 0;
            int findTool = 0;
            int findInvenory = 0;
            int resourceReady = 0;
            float minSqrDist = float.MaxValue;

            foreach (IGatheredObject obj in GetGatheredObjectsList(items))
            {
                if (obj.CanUse(BattleContext, character) && !ignoreResource.Contains(obj))
                {
                    findResource++;
                    if (obj.ToolFinder.CheckTool(character))
                    {
                        findTool++;
                        if (obj.InventoryRequirement.Check(character, null))
                        {
                            findInvenory++;
                            if (obj.CheckSelfRequirement(character, null))
                            {
                                resourceReady++;
                                float sqrDist = (obj.Position - position).sqrMagnitude;
                                if (sqrDist < minSqrDist)
                                {
                                    findResult = obj;
                                    minSqrDist = sqrDist;
                                }
                            }
                        }
                    }
                }
            }

            return CalcFindNearResourceStatus(findResource, findTool, findInvenory, resourceReady);
        }

        // PORTED_RVA: 0x5f87f1c
        public void DragBoxDrop(IInventoryStack stack, Vector3 position, Vector3 rotation)
        {
            DragBoxObjectModel dragBox = SpawnHelper.CreateDragBox(stack, position, rotation);
            DragBoxObjects.AddItem(dragBox, string.Empty);
            NewDragBox?.Invoke(dragBox, false);
        }

        // PORTED_RVA: 0x5f8802c
        public void CreateDragBox(string key, Vector3 position, Vector3 rotation)
        {
            DragBoxObjectModel dragBox = SpawnHelper.CreateDragBox(key, position, rotation);
            DragBoxObjects.AddItem(dragBox, string.Empty);
            NewDragBox?.Invoke(dragBox, true);
        }

        // PORTED_RVA: 0x5f87e58
        private IEnumerable<IGatheredObject> GetGatheredObjectsList(ICollection<string> items)
        {
            foreach (ResourceObjectModel resourceObject in ResourceObjects)
            {
                if (items.Contains(resourceObject.Id))
                {
                    yield return resourceObject;
                }
            }

            foreach (IFurnitureBuilding building in BuilderModel.Furnitures)
            {
                if (items.Contains(building.Id) && building is IGatheredObject gatheredObject)
                {
                    yield return gatheredObject;
                }
            }
        }

        // PORTED_RVA: 0x5f87ee8
        private byte CalcFindNearResourceStatus(int findResource, int findTool, int findInvenory, int resourceReady)
        {
            if (findResource == 0)
            {
                return 1;
            }
            if (findTool == 0)
            {
                return 2;
            }
            if (findInvenory == 0)
            {
                return 3;
            }
            return resourceReady == 0 ? (byte)4 : (byte)0;
        }

        // PORTED_RVA: 0x5f83184
        public void ClearDeadCharacters()
        {
            foreach (CharacterModel corpse in CullDeadCorpses(Characters))
            {
                Characters.RemoveItem(Characters.GetIndex(corpse));
            }
        }

        // PORTED_RVA: 0x5f8330c
        public void ClearStashedDeadCharacters()
        {
            StashModel stash = Context.Player.Stash;
            foreach (CharacterModel corpse in CullDeadCorpses(stash.GetCorpses(Id)))
            {
                stash.Remove(Id, corpse);
                corpse.Dispose();
            }
        }

        // PORTED_RVA: 0x5f8813c
        private List<CharacterModel> CullDeadCorpses(IEnumerable<CharacterModel> source)
        {
            var sorted = new List<CharacterModel>(source);
            sorted.Sort(DeathTsComparison);
            IDictionary<string, int> alwaysShowCorpse = Description.AlwaysShowCorpse;
            var counters = new Dictionary<string, int>();
            var toRemove = new List<CharacterModel>();

            foreach (CharacterModel character in sorted)
            {
                string avatarId = character.AvatarDescription.Id;
                if (character.Stats["health"].GetAmount() > 0.0)
                {
                    if (Description.ResetAvatarPositions.TryGetValue(avatarId, out Vector3 resetPos))
                    {
                        character.SetPosition(resetPos, true, false, true);
                    }
                    continue;
                }

                if (!counters.TryGetValue(avatarId, out int count))
                {
                    alwaysShowCorpse.TryGetValue(avatarId, out count);
                    counters[avatarId] = count;
                }

                if (count > 0)
                {
                    counters[avatarId] = count - 1;
                    if (Description.ResetAvatarPositions.TryGetValue(avatarId, out Vector3 resetPos))
                    {
                        character.SetPosition(resetPos, true, false, true);
                    }
                }
                else if (count == 0)
                {
                    if (Description.RemoveDeadCharacters && !character.Inventories.IsEmpty())
                    {
                        if (Description.ResetAvatarPositions.TryGetValue(avatarId, out Vector3 resetPos))
                        {
                            character.SetPosition(resetPos, true, false, true);
                        }
                    }
                    else
                    {
                        toRemove.Add(character);
                    }
                }
                else
                {
                    if (Description.ResetAvatarPositions.TryGetValue(avatarId, out Vector3 resetPos))
                    {
                        character.SetPosition(resetPos, true, false, true);
                    }
                }
            }

            return toRemove;
        }

        // PORTED_RVA: 0x5f88814
        public void ClearAllLiveSupportNPCs()
        {
            var toRemove = new List<CharacterModel>();
            foreach (CharacterModel character in Characters)
            {
                if (character.AvatarDescription.IsSupportNPC && !character.IsDead)
                {
                    if (character.States["knock_out"].Activated)
                    {
                        character.States.Deactivate("knock_out");
                        character.Stats["health"].SetAmount(0.0);
                    }
                    else
                    {
                        toRemove.Add(character);
                    }
                }
            }

            foreach (CharacterModel character in toRemove)
            {
                Characters.TryRemoveAvatar(character);
            }
        }

        // PORTED_RVA: 0x5f88f38
        private static int DeathTsComparison(CharacterModel model1, CharacterModel model2)
        {
            if (model2.DeathTs > model1.DeathTs)
            {
                return 1;
            }
            if (model1.DeathTs > model2.DeathTs)
            {
                return -1;
            }
            return 0;
        }

        // PORTED_RVA: 0x5f88f78
        public void ReloadBuilder()
        {
            LastUpdate = _tsNow.Now;
            BuilderModel.ClearAll();
            BuilderModel.InitBuilderFromDescription(this);
            RoomBreachTracker.Invalidate();
        }

        // PORTED_RVA: 0x5f8910c
        public void UpdateResources()
        {
            foreach (ResourceObjectModel resourceObject in ResourceObjects)
            {
                if (Description.RenewableResourceObjects.Contains(resourceObject.Id))
                {
                    resourceObject.Amount = resourceObject.Description.Health;
                }
            }
        }

        // PORTED_RVA: 0x5f893cc
        public void SetVersion(int version)
        {
            Version.SetValue(version);
        }

        // PORTED_RVA: 0x5f893e4
        public bool IsEntranceSlotForLastCheckpoint(string entranceSlotId)
        {
            return _lastCheckpointPointOfInterest == null || _lastCheckpointPointOfInterest.EntranceSlots.ContainsKey(entranceSlotId);
        }

        // PORTED_RVA: 0x5f83de0
        private void PopulateEntranceSlotsToPointsOfInterests()
        {
            foreach ((string slotId, Vector3 position, string pointOfInterestId) in ActiveScenarios.Values.GetEntranceSlots(ViewDescription))
            {
                if (!string.IsNullOrEmpty(pointOfInterestId) && ActiveMajorMinorPointsOfInterests.TryGetValue(pointOfInterestId, out MajorMinorPointOfInterestModel pointOfInterest))
                {
                    pointOfInterest.AddEntranceSlot(slotId, position);
                }
            }
        }

        // PORTED_RVA: 0x5f84754
        private Dictionary<string, IAmount> CreateEntranceHeights()
        {
            return ActiveScenarios.Values.GetEntranceHeights(ViewDescription).ToDictionary(x => x.Key, x => x.Value);
        }

        // PORTED_RVA: 0x5f83d2c
        private Dictionary<string, ValueTuple<LocationTransportDescription, string>> CreateTransportsToSpawn()
        {
            return ActiveScenarios.Values.GetTransports(Description.Transports).ToDictionary(x => x.Key, x => x.Value);
        }

        // PORTED_RVA: 0x5f894a4
        public Vector3 GetWorldPosition(IBuilding building)
        {
            if (BuilderModel.Walls.ContainsBuilding(building))
            {
                return GetWallWorldPosition(building.X, building.Y);
            }
            return Description.GridPointToReal(building.X, building.Y);
        }

        // PORTED_RVA: 0x5f89798
        public Vector3 GetWallWorldPosition(int x, int y)
        {
            Vector3 sum = Vector3.zero;
            for (int i = 0; i < 2; i++)
            {
                (int fx, int fz) = BuilderModel.WallToFoundationCoords(x, y, i);
                sum += Description.GridPointToReal(fx, fz);
            }
            return sum * 0.5f;
        }

        // PORTED_RVA: 0x5f898f4
        public void UpdateActiveGroundSettings()
        {
            string groundSettingsId = ViewDescription.GroundSettings.CalcGroundSettingsId(Context.Player, _arguments);
            if (groundSettingsId != _activeGroundSettingsId)
            {
                _activeGroundSettingsId = groundSettingsId;
                GroundSettingsDescription groundSettings = GetActiveGroundSettings();
                NoiseShiftA = groundSettings.GenerateNoiseShiftA(this);
                NoiseScaleA = groundSettings.GenerateNoiseScaleA(this);
                NoiseShiftB = groundSettings.GenerateNoiseShiftB(this);
                NoiseScaleB = groundSettings.GenerateNoiseScaleB(this);
                NoiseShiftC = groundSettings.GenerateNoiseShiftC(this);
                NoiseScaleC = groundSettings.GenerateNoiseScaleC(this);
            }
        }

        // PORTED_RVA: 0x5f83120
        public GroundSettingsDescription GetActiveGroundSettings()
        {
            return Context.References.GroundSettings[_activeGroundSettingsId];
        }

        // PORTED_RVA: 0x5f89a04
        public Vector3 GridPointToReal(int x, int z)
        {
            return Description.GridPointToReal(x, z);
        }

        // PORTED_RVA: 0x5f89a1c
        public void EnqueueRaidResult(SelfRaidRewardResult result)
        {
            _raidResults.Enqueue(result);
        }

        // PORTED_RVA: 0x5f89a74
        public SelfRaidRewardResult PopRaidResult()
        {
            return _raidResults.Count > 0 ? _raidResults.Dequeue() : null;
        }

        // PORTED_RVA: 0x5f89aec
        public void StopOnLeave()
        {
            Actions.Stop();
            ControlActions.Stop();
            HysteresisZoneLocationObject.Clear();
            _tempTriggers.Clear();
            SpawnerService.OnLeave();
            RemoveObjectsOnLeaveLocation();
        }

        // PORTED_RVA: 0x5f89d64
        public void Attach()
        {
            foreach (CharacterModel character in Characters)
            {
                character.Attach();
            }
            BuilderModel.Attach();
            RoomsModel.Attach();
            RoomBreachTracker.Attach();
            WallDecorBreakTracker.Attach();
            AttachSiegeModeObservers();
        }

        // PORTED_RVA: 0x5f8a718
        public void Detach()
        {
            foreach (CharacterModel character in Characters)
            {
                character.Detach();
            }
            BuilderModel.Detach();
            RoomsModel.Detach();
            RoomBreachTracker.Detach();
            WallDecorBreakTracker.Detach();
            DetachSiegeModeObservers();
        }

        // PORTED_RVA: 0x5f8a0d8
        private void AttachSiegeModeObservers()
        {
            foreach (SiegeModeDescription siegeMode in Description.SiegeModes)
            {
                IRequirementObserver observer = FactoryManager.Factory.Build<IRequirementObserver>(siegeMode.Requirement.Type, this, siegeMode.Requirement);
                observer.Changed += OnSiegeModeRequirementChanged;
                observer.Attach();
                _siegeModeObservers.Add(observer);
            }
            _observedSiegeMode = SiegeMode;
        }

        // PORTED_RVA: 0x5f8aa8c
        private void DetachSiegeModeObservers()
        {
            foreach (IRequirementObserver observer in _siegeModeObservers)
            {
                observer.Changed -= OnSiegeModeRequirementChanged;
                observer.Detach();
            }
            _siegeModeObservers.Clear();
        }

        // PORTED_RVA: 0x5f8ad28
        private void OnSiegeModeRequirementChanged(IRequirementObserver observer)
        {
            string mode = SiegeMode;
            if (mode == _observedSiegeMode)
            {
                return;
            }
            _observedSiegeMode = mode;
            ClearBuildingsDamage();

            // PORTED_RVA: 0x5f8ad78
            void ClearBuildingsDamage()
            {
                foreach (IBuilding building in BuilderModel.IterateBuildings())
                {
                    if (!building.IsBroken)
                    {
                        building.ClearDamage();
                    }
                }
            }
        }

        // PORTED_RVA: 0x5f8b16c
        public bool TryGetComponentParam(ComponentParamId componentParamId, out string property)
        {
            return _componentParamCache.TryGetValue(componentParamId, out property);
        }

        // PORTED_RVA: 0x5f8b1f4
        public void SetComponentParam(ComponentParamId componentParamId, string property)
        {
            _componentParamCache[componentParamId] = property;
        }

        // PORTED_RVA: 0x5f8b278
        public void RemoveComponentParam(ComponentParamId componentParamId)
        {
            _componentParamCache.Remove(componentParamId);
        }

        // PORTED_RVA: 0x5f8b2ec
        public void SetCheckpointPointOfInterest(MajorMinorPointOfInterestModel pointOfInterestModel)
        {
            _lastCheckpointPointOfInterest = pointOfInterestModel;
            RebuildEntranceSlots();
        }

        // PORTED_RVA: 0x5f8b30c
        public void ResetCheckpointPointOfInterest()
        {
            if (_lastCheckpointPointOfInterest == null)
            {
                return;
            }
            _lastCheckpointPointOfInterest = null;
            RebuildEntranceSlots();
        }

        // PORTED_RVA: 0x5f84140
        private void RebuildEntranceSlots()
        {
            EntranceSlots.Clear();
            foreach ((string slotId, Vector3 position, string pointOfInterestId) in ActiveScenarios.Values.GetEntranceSlots(ViewDescription))
            {
                if (string.IsNullOrEmpty(pointOfInterestId))
                {
                    EntranceSlots[slotId] = position;
                }
            }

            if (_lastCheckpointPointOfInterest != null)
            {
                foreach (KeyValuePair<string, Vector3> kvp in _lastCheckpointPointOfInterest.EntranceSlots)
                {
                    EntranceSlots[kvp.Key] = kvp.Value;
                }
            }
        }

        // PORTED_RVA: 0x5f8b33c
        public Vector3 AdjustPositionRelativeToPointOfInterest(Vector3 position, string pointOfInterestId, bool constraintY = true)
        {
            // PORTED_RVA: 0x5f8b4bc
            Vector3 GetConstraintPosition() => constraintY ? new Vector3(position.x, 0f, position.z) : position;

            if (string.IsNullOrEmpty(pointOfInterestId))
            {
                return position;
            }

            if (ActiveMajorMinorPointsOfInterests.TryGetValue(pointOfInterestId, out MajorMinorPointOfInterestModel majorMinor))
            {
                return majorMinor.AdjustPosition(GetConstraintPosition());
            }

            if (ActiveUltraMinorPointsOfInterests.TryGetValue(pointOfInterestId, out UltraMinorPointOfInterestModel ultraMinor))
            {
                return ultraMinor.AdjustPosition(GetConstraintPosition());
            }

            return position;
        }

        // PORTED_RVA: 0x5f8b4d8
        public Vector3 RevertPositionRelativeToPointOfInterest(Vector3 position, string pointOfInterestId)
        {
            if (string.IsNullOrEmpty(pointOfInterestId))
            {
                return position;
            }

            if (ActiveMajorMinorPointsOfInterests.TryGetValue(pointOfInterestId, out MajorMinorPointOfInterestModel majorMinor))
            {
                return majorMinor.RevertPosition(new Vector3(position.x, 0f, position.z));
            }

            if (ActiveUltraMinorPointsOfInterests.TryGetValue(pointOfInterestId, out UltraMinorPointOfInterestModel ultraMinor))
            {
                return ultraMinor.RevertPosition(new Vector3(position.x, 0f, position.z));
            }

            return position;
        }

        // PORTED_RVA: 0x5f8b5fc
        public float AdjustRotationRelativeToPointOfInterest(float rotation, string pointOfInterestId)
        {
            if (string.IsNullOrEmpty(pointOfInterestId))
            {
                return rotation;
            }

            if (ActiveMajorMinorPointsOfInterests.TryGetValue(pointOfInterestId, out MajorMinorPointOfInterestModel majorMinor))
            {
                return majorMinor.AdjustRotation(rotation);
            }

            if (ActiveUltraMinorPointsOfInterests.TryGetValue(pointOfInterestId, out UltraMinorPointOfInterestModel ultraMinor))
            {
                return ultraMinor.AdjustRotation(rotation);
            }

            return rotation;
        }

        // PORTED_RVA: 0x5f8b6f0
        public Vector3 GetPointOfInterestEntranceSlot(string pointOfInterestId, string entranceSlotId)
        {
            return ActiveMajorMinorPointsOfInterests[pointOfInterestId].EntranceSlots[entranceSlotId];
        }

        // PORTED_RVA: 0x5f8b7d4
        public void AddLocationObjectToRemoveOnLeaveLocationList(LocationObjectModel locationObjectModel)
        {
            _objectsForRemoveOnLeaveLocation.Add(locationObjectModel);
        }

        // PORTED_RVA: 0x5f8b880
        private static ValueTuple<string, string> ParseActiveScenarioId(string activeScenarioId)
        {
            string[] parts = activeScenarioId.Split('.');
            return (parts[0], parts.Length == 2 ? parts[1] : string.Empty);
        }

        // PORTED_RVA: 0x5f8b93c
        private static string CreateActiveScenarioId(string scenarioId, string pointOfInterestId)
        {
            if (string.IsNullOrEmpty(pointOfInterestId))
            {
                return scenarioId;
            }
            return scenarioId + "." + pointOfInterestId;
        }

        // PORTED_RVA: 0x5f89b84
        private void RemoveObjectsOnLeaveLocation()
        {
            foreach (LocationObjectModel obj in _objectsForRemoveOnLeaveLocation)
            {
                string index = LocationObjects.GetIndex(obj);
                if (!string.IsNullOrEmpty(index))
                {
                    LocationObjects.RemoveItem(index);
                }
            }
            _objectsForRemoveOnLeaveLocation.Clear();
        }

        // PORTED_RVA: 0x5f8b9b0
        public int CalcBasePower()
        {
            if (BuilderModel == null)
            {
                return 0;
            }

            double totalPower = 0.0;
            foreach (IBuilding building in BuilderModel.IterateBuildings())
            {
                totalPower += building.Description.Power;
            }
            return (int)Math.Round(totalPower);
        }

        // PORTED_RVA: 0x5f8bea0
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("seed", Seed);
            writer.NextValue();
            writer.WriteKeyValue("lifecycle_id", LifecycleId);
            writer.NextValue();
            writer.WriteKeyValue("generation_state", (int)GenerationState);
            writer.NextValue();
            writer.WriteKeyValue("active_ground_settings_id", _activeGroundSettingsId);
            writer.NextValue();
            writer.WriteKeyValue("noise_shift_a", NoiseShiftA);
            writer.NextValue();
            writer.WriteKeyValue("noise_scale_a", NoiseScaleA);
            writer.NextValue();
            writer.WriteKeyValue("noise_shift_b", NoiseShiftB);
            writer.NextValue();
            writer.WriteKeyValue("noise_scale_b", NoiseScaleB);
            writer.NextValue();
            writer.WriteKeyValue("noise_shift_c", NoiseShiftC);
            writer.NextValue();
            writer.WriteKeyValue("noise_scale_c", NoiseScaleC);
            writer.NextValue();
            writer.WriteKeyValue("location_objects", (ISerializableObject)LocationObjects);
            writer.NextValue();
            writer.WriteKeyValue("loot_objects", (ISerializableObject)LootObjects);
            writer.NextValue();
            writer.WriteKeyValue("triggers", (IDictionary<string, bool>)_triggers);
            writer.NextValue();
            writer.WriteKeyValue("resource_objects", (ISerializableObject)ResourceObjects);
            writer.NextValue();
            writer.WriteKeyValue("drag_box_objects", (ISerializableObject)DragBoxObjects);
            writer.NextValue();
            writer.WriteKeyValue("transports", (ISerializableObject)LocationTransports);
            writer.NextValue();
            writer.WriteKeyValue("campfires", (ISerializableObject)LocationCampfires);
            writer.NextValue();
            writer.WriteKeyValue("characters", (ISerializableObject)Characters);
            writer.NextValue();
            writer.WriteKeyValue("builder", (ISerializableObject)BuilderModel);
            writer.NextValue();
            writer.WriteKeyValue("last_update", LastUpdate);
            writer.NextValue();
            writer.WriteKeyValue("version", Version);
            writer.NextValue();
            writer.WriteKeyValue("points_of_interest", (IDictionary<string, Vector3>)_pointsOfInterest);
            writer.NextValue();
            writer.WriteKeyValue("resources", (ISerializableObject)Resources);
            writer.NextValue();
            writer.WriteKeyValue("sbyte_data", (ISerializableObject)SbyteDataItems);
            writer.NextValue();
            writer.WriteKeyValue("int_data", (ISerializableObject)IntDataItems);
            writer.NextValue();
            writer.WriteKeyValue("float_data", (ISerializableObject)FloatDataItems);
            writer.NextValue();
            writer.WriteKeyValue("vector_data", (ISerializableObject)VectorDataItems);
            if (LocationComponents.Count > 0)
            {
                writer.NextValue();
                writer.WriteKeyValue("components", (ISerializableObject)LocationComponents);
            }
            if (ActiveScenarios.Count > 0)
            {
                writer.NextValue();
                writer.WriteKeyValue("active_scenarios", ActiveScenarios.Select(scenario => CreateActiveScenarioId(scenario.Key, scenario.Value.Item2)).ToArray());
            }
            if (ActiveMajorMinorPointsOfInterests.Count > 0)
            {
                writer.NextValue();
                SerializationUtils.WriteCustomKeyValue(writer, "active_major_minor_points_of_interests", ActiveMajorMinorPointsOfInterests);
            }
            if (_lastCheckpointPointOfInterest != null)
            {
                writer.NextValue();
                writer.WriteKeyValue("last_checkpoint_point_of_interest", _lastCheckpointPointOfInterest.Description.Id);
            }
            if (ActiveUltraMinorPointsOfInterests.Count > 0)
            {
                writer.NextValue();
                SerializationUtils.WriteCustomKeyValue(writer, "active_ultra_minor_points_of_interests", ActiveUltraMinorPointsOfInterests);
            }
            if (_isAvatarsInZonesSpawned)
            {
                writer.NextValue();
                writer.WriteKeyValue("is_avatars_in_zones_spawned", _isAvatarsInZonesSpawned);
            }
            if (SpawnerModel.IsSerializable)
            {
                writer.NextValue();
                writer.WriteKeyValue("spawners", (ISerializableObject)SpawnerModel);
            }
            writer.WriteDictionaryEnd();
        }
    }
}
