// PORTED_CLASS: Assets.Core.Models.Location.LocationDescription
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Ecs.System;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Builder;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.CharacterImpacts;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Location.Spawners;
using Assets.Core.Models.LocationEvent;
using Assets.Core.Models.Placement;
using Assets.Core.Models.Pools;
using Assets.Core.Models.Resources.Description;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Tuple;
using Assets.Core.Models.Users;
using Client.Models.Location;
using Client.Models.References;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public class LocationDescription : global::Assets.Core.Models.Description.Description, ILocationSizeData, ILocationBorders
    {
        private readonly Dictionary<string, ILocationEventDescription> _events;
        private readonly Dictionary<string, IAmount> _resourceObjects;
        private readonly Dictionary<string, IAmount> _lootObjects;
        private readonly Dictionary<string, LocationObjectGenerateDescription> _locationObjects;
        private readonly Dictionary<string, IAmount> _dragBoxObjects;
        private readonly List<LocationCharacterDescription> _avatars;
        private readonly Dictionary<string, IList<CustomTuple<Vector3, Vector3>>> _uniqueAvatars;
        private readonly DoublePrivate _builderUpdatePeriod;

        // PORTED_RVA: 0x5cf4f2c
        public bool Serializable { get; }
        // PORTED_RVA: 0x5cf4f34
        public bool KeepStash { get; }
        // PORTED_RVA: 0x5cf4f3c
        public IReadOnlyList<DamageLocationRule> DamageLocation { get; }
        // PORTED_RVA: 0x5cf4f44
        public Dictionary<string, LocationTransportDescription> Transports { get; }
        // PORTED_RVA: 0x5cf4f4c
        public Dictionary<string, List<int>> Campfires { get; }
        // PORTED_RVA: 0x5cf4f54
        public IReward CreationReward { get; }
        // PORTED_RVA: 0x5cf4f5c
        public Descriptions<IResourceDescription> Resources { get; }
        // PORTED_RVA: 0x5cf4f64
        public bool ShowRoofMinimap { get; }
        // PORTED_RVA: 0x5cf4f6c
        public bool RoofRequiresFoundation { get; }
        // PORTED_RVA: 0x5cf4f74
        public int SiegeTime { get; }
        // PORTED_RVA: 0x5cf4f7c
        public List<string> Components { get; }
        // PORTED_RVA: 0x5cf4f84
        public List<string> Behaviours { get; }
        // PORTED_RVA: 0x5cf4f8c
        public int ChunkGridSize { get; }
        // PORTED_RVA: 0x5cf4f94
        public List<int> GridBorder { get; }
        // PORTED_RVA: 0x5cf4f9c
        public IAmount Seed { get; }
        // PORTED_RVA: 0x5cf4fa4
        public int ChunkRes { get; }
        // PORTED_RVA: 0x5cf4fac
        public float ChunkScale { get; }
        // PORTED_RVA: 0x5cf4fb4
        public int ChunksCountX { get; }
        // PORTED_RVA: 0x5cf4fbc
        public int ChunksCountZ { get; }
        // PORTED_RVA: 0x5cf4fc4
        public int ChunkBorder { get; }
        // PORTED_RVA: 0x5cf4fcc
        public float GridOffsetX { get; }
        // PORTED_RVA: 0x5cf4fd4
        public float GridOffsetZ { get; }
        // PORTED_RVA: 0x5cf4fdc
        public float LeaveBorder { get; }
        // PORTED_RVA: 0x5cf4fe4
        public float ExitColliderOffset { get; }

        // PORTED_RVA: 0x5cf4fec
        public IEnumerable<KeyValuePair<string, ILocationEventDescription>> Events => _events;

        // PORTED_RVA: 0x5cf4ff4
        public IEnumerable<KeyValuePair<string, IAmount>> ResourceObjects => _resourceObjects;

        // PORTED_RVA: 0x5cf4ffc
        public IEnumerable<KeyValuePair<string, IAmount>> LootObjects => _lootObjects;

        // PORTED_RVA: 0x5cf5004
        public IReadOnlyDictionary<string, LocationObjectGenerateDescription> LocationObjects => _locationObjects;

        // PORTED_RVA: 0x5cf500c
        public IEnumerable<KeyValuePair<string, IAmount>> DragBoxObjects => _dragBoxObjects;

        // PORTED_RVA: 0x5cf5014
        public IEnumerable<LocationCharacterDescription> Avatars => _avatars;

        // PORTED_RVA: 0x5cf501c
        public IEnumerable<KeyValuePair<string, IList<CustomTuple<Vector3, Vector3>>>> UniqueAvatars => _uniqueAvatars;

        // PORTED_RVA: 0x5cf5024
        public IDictionary<string, int> AlwaysShowCorpse { get; }
        // PORTED_RVA: 0x5cf502c
        public HashSet<string> RenewableResourceObjects { get; }
        // PORTED_RVA: 0x5cf5034
        public IRequirement RenewResourcesRequirement { get; }

        // PORTED_RVA: 0x5cf503c
        public double BuilderUpdatePeriod => _builderUpdatePeriod.GetValue();

        // PORTED_RVA: 0x5cf5054
        public float XRange { get; }
        // PORTED_RVA: 0x5cf505c
        public float ZRange { get; }
        // PORTED_RVA: 0x5cf5064
        public float MinBorderX { get; }
        // PORTED_RVA: 0x5cf506c
        public float MaxBorderX { get; }
        // PORTED_RVA: 0x5cf5074
        public float MinBorderZ { get; }
        // PORTED_RVA: 0x5cf507c
        public float MaxBorderZ { get; }
        // PORTED_RVA: 0x5cf5084
        public Vector3 NoiseRgbIntensity { get; }
        // PORTED_RVA: 0x5cf5094
        public int GridSizeX { get; }
        // PORTED_RVA: 0x5cf509c
        public int GridSizeZ { get; }
        // PORTED_RVA: 0x5cf50a4
        public int Version { get; }
        // PORTED_RVA: 0x5cf50ac
        public bool RemoveDeadCharacters { get; }
        // PORTED_RVA: 0x5cf50b4
        public IReward LoadLocationReward { get; }
        // PORTED_RVA: 0x5cf50bc
        public IReward UnloadLocationReward { get; }
        // PORTED_RVA: 0x5cf50c4
        public IDictionary<string, Vector3> ResetAvatarPositions { get; }
        // PORTED_RVA: 0x5cf50cc
        public string LoadLocationResolver { get; }
        // PORTED_RVA: 0x5cf50d4
        public bool SaveWithLoot { get; }
        // PORTED_RVA: 0x5cf50dc
        public IReadOnlyDictionary<string, DisplaceObjectConfig> DisplaceObjects { get; }
        // PORTED_RVA: 0x5cf50e4
        public bool IsHomeBuilder { get; }
        // PORTED_RVA: 0x5cf50ec
        public HidingObjectsSettings HidingObjectsSettings { get; }
        // PORTED_RVA: 0x5cf50f4
        public IDictionary<string, Vector2> BuilderInitialPositions { get; } = new Dictionary<string, Vector2>();
        // PORTED_RVA: 0x5cf50fc
        public BuilderDescription Builder { get; }
        // PORTED_RVA: 0x5cf5104
        public bool ShowMiniChat { get; }
        // PORTED_RVA: 0x5cf510c
        public bool DisableManualTargeting { get; }
        // PORTED_RVA: 0x5cf5114
        public List<string> ImpactSystems { get; }
        // PORTED_RVA: 0x5cf511c
        public List<string> RoadsImpactSystems { get; }
        // PORTED_RVA: 0x5cf5124
        public BuildingsDescription Buildings { get; }
        // PORTED_RVA: 0x5cf512c
        public List<LocationSpawnScenarioRule> LocationScenarioSpawnRules { get; }
        // PORTED_RVA: 0x5cf5134
        public bool CanSpawnDogOutdoor { get; }
        // PORTED_RVA: 0x5cf513c
        public bool CanSpawnRobodog { get; }
        // PORTED_RVA: 0x5cf5144
        public bool CanSpawnCompanions { get; }
        // PORTED_RVA: 0x5cf514c
        public Dictionary<string, SpawnZoneDescription> SpawnZones { get; }
        // PORTED_RVA: 0x5cf5154
        public Dictionary<string, ISpawnerDescription> Spawners { get; }
        // PORTED_RVA: 0x5cf515c
        public IReadOnlyList<string> SpawnerIds { get; }
        // PORTED_RVA: 0x5cf5164
        public IReadOnlyList<PlacementGroupDescription> PlacementGroups { get; }
        // PORTED_RVA: 0x5cf516c
        public IReadOnlyList<PoolLimitDescription> PlacementLimits { get; }
        // PORTED_RVA: 0x5cf5174
        public IReadOnlyList<PoolLimitDescription> SpawnerLimits { get; }
        // PORTED_RVA: 0x5cf517c
        public IReadOnlyList<string> PlacementLimitIssues { get; }
        // PORTED_RVA: 0x5cf5184
        public IReadOnlyList<string> SpawnerLimitIssues { get; }
        // PORTED_RVA: 0x5cf518c
        // PORTED_RVA: 0x5cf5194
        public CharactersCullingDescription CharactersCulling { get; private set; }
        // PORTED_RVA: 0x5cf51a4
        // PORTED_RVA: 0x5cf51ac
        public CharactersAnimatorCullingDescription CharactersAnimatorCulling { get; private set; }
        // PORTED_RVA: 0x5cf51bc
        public LocationPointsOfInterestsDescription PointsOfInterests { get; }
        // PORTED_RVA: 0x5cf51c4
        public bool NeedDrawTransportPointer { get; }
        // PORTED_RVA: 0x5cf51cc
        public string MinimapNavigatorFlag { get; }
        // PORTED_RVA: 0x5cf51d4
        public string MinimapPointerStrategy { get; }
        // PORTED_RVA: 0x5cf51dc
        public string DefaultSiegeMode { get; }
        // PORTED_RVA: 0x5cf51e4
        public IReadOnlyList<SiegeModeDescription> SiegeModes { get; }

        // PORTED_RVA: 0x5cf51ec
        // PORTED_RVA: 0x5cfba24
        // PORTED_RVA: 0x5cfba80
        public LocationDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            LoadLocationReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("load_location_reward"));
            UnloadLocationReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("unload_location_reward"));
            LoadLocationResolver = descrNode.GetString("load_location_resolver", string.Empty);
            NeedDrawTransportPointer = descrNode.GetBool("need_draw_transport_pointer", false);
            MinimapNavigatorFlag = descrNode.GetString("minimap_navigator_flag", "navigator_bike_active");
            MinimapPointerStrategy = descrNode.GetString("minimap_pointer_strategy", string.Empty);
            DefaultSiegeMode = descrNode.GetString("default_siege_mode", "builder");
            SiegeModes = descrNode.BuildList("siege_modes", node => new SiegeModeDescription(node));
            Seed = BuildTypedDescription<IAmount>(descrNode.GetValue<object>("seed", -1));
            Serializable = descrNode.GetBool("serializable", false);
            KeepStash = descrNode.GetBool("keep_stash", false);
            Version = descrNode.GetInt("version", 0);
            Resources = CreateTypedDescriptions<IResourceDescription>(descrNode.TryGetNode("resources"));
            NoiseRgbIntensity = descrNode.GetVector3("noise_rgb_intensity", Vector3.zero);
            ChunkRes = descrNode.GetInt("chunk_res", 0);
            ChunkScale = descrNode.GetFloat("chunk_scale", 0f);
            ChunksCountX = descrNode.GetInt("chunks_count_x", 0);
            ChunksCountZ = descrNode.GetInt("chunks_count_z", 0);
            ChunkGridSize = descrNode.GetInt("chunk_grid_size", 0);
            ChunkBorder = descrNode.GetInt("chunk_border", 0);
            ShowRoofMinimap = descrNode.GetBool("show_roof_minimap", true);
            RoofRequiresFoundation = descrNode.GetBool("roof_requires_foundation", false);
            GridBorder = BuildGridBorders(descrNode);
            GridOffsetX = descrNode.GetFloat("grid_offset_x", 0f);
            GridOffsetZ = descrNode.GetFloat("grid_offset_z", 0f);
            LeaveBorder = descrNode.GetFloat("leave_border", 0f);
            ExitColliderOffset = descrNode.GetFloat("exit_collider_offset", 0f);
            _events = BuildTypedDictionaryDescription<ILocationEventDescription>(descrNode.TryGetNode("events"));
            RenewableResourceObjects = descrNode.GetHashSetString("renewable_resource_objects");
            RenewResourcesRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("renew_resources_requirement"));
            _resourceObjects = BuildAmounts(descrNode.TryGetNode("resource_objects"));
            _lootObjects = BuildAmounts(descrNode.TryGetNode("loot_objects"));
            _dragBoxObjects = BuildAmounts(descrNode.TryGetNode("drag_box_objects"));
            _avatars = LocationCharacterDescriptions.BuildAll(descrNode.TryGetNode("avatars"));
            _uniqueAvatars = BuildUniqueAvatars(descrNode.TryGetNode("unique_avatars"));
            AlwaysShowCorpse = descrNode.TryGetNode("always_show_corpse").ToIntDictionary();
            Buildings = new BuildingsDescription(descrNode.TryGetNode("buildings"));
            _builderUpdatePeriod = new DoublePrivate(descrNode.GetDouble("builder_update_period", 0d));
            DamageLocation = BuildDamageLocationRules(descrNode.GetNodeList("damage_location"));
            int chunksX = ChunksCountX - ChunkBorder * 2;
            int chunksZ = ChunksCountZ - ChunkBorder * 2;
            XRange = chunksX * ChunkScale;
            ZRange = chunksZ * ChunkScale;
            MinBorderX = -(XRange * 0.5f);
            MaxBorderX = XRange * 0.5f;
            MinBorderZ = -(ZRange * 0.5f);
            MaxBorderZ = ZRange * 0.5f;
            GridSizeX = ChunkGridSize * chunksX - (GridBorder[0] + GridBorder[2]);
            GridSizeZ = ChunkGridSize * chunksZ - (GridBorder[1] + GridBorder[3]);
            Transports = BuildDictionaryDescription<LocationTransportDescription>(descrNode.TryGetNode("transports"));
            IDictionary<string, object> campfiresNode = descrNode.TryGetNode("campfires");
            Campfires = new Dictionary<string, List<int>>();
            foreach (string key in campfiresNode.Keys)
            {
                Campfires.Add(key, campfiresNode.GetIntList(key));
            }
            RemoveDeadCharacters = descrNode.GetBool("remove_dead_characters", false);
            ResetAvatarPositions = descrNode.TryGetNode("reset_avatar_positions").ToVector3Dictionary();
            IDictionary<string, object> creationRewardNode = descrNode.TryGetNode("creation_reward");
            CreationReward = FactoryManager.Factory.Build<IReward>(creationRewardNode.GetString("type", "empty"), creationRewardNode);
            SiegeTime = descrNode.GetInt("siege_time", 0);
            _locationObjects = new Dictionary<string, LocationObjectGenerateDescription>();
            IDictionary<string, object> locationObjectsNode = descrNode.TryGetNode("location_objects");
            foreach (string key in locationObjectsNode.Keys)
            {
                _locationObjects.Add(key, new LocationObjectGenerateDescription(key, locationObjectsNode.GetNode(key)));
            }
            SaveWithLoot = descrNode.GetBool("save_with_loot", false);
            IDictionary<string, object> displaceNode = descrNode.TryGetNode("displace_objects");
            Dictionary<string, DisplaceObjectConfig> displaceObjects = new Dictionary<string, DisplaceObjectConfig>(StringComparer.OrdinalIgnoreCase);
            foreach (KeyValuePair<string, object> kvp in displaceNode)
            {
                if (kvp.Value is IDictionary<string, object> cfgNode)
                {
                    displaceObjects[kvp.Key] = new DisplaceObjectConfig(cfgNode.GetFloat("radius", 0f), cfgNode.GetFloat("strength", 0f));
                }
            }
            DisplaceObjects = displaceObjects;
            Components = descrNode.GetStringList("components");
            Behaviours = descrNode.GetStringList("behaviours");
            IsHomeBuilder = descrNode.GetBool("is_home_builder", false);
            HidingObjectsSettings = new HidingObjectsSettings(descrNode.TryGetNode("hiding_objects_settings"));
            foreach (IDictionary<string, object> initialPosNode in descrNode.GetNodeList("builder_initial_positions"))
            {
                BuilderInitialPositions[initialPosNode.GetString("requirement_id", "false_requirement")] = initialPosNode.GetVector2("position");
            }
            Builder = CreateDescription<BuilderDescription>(Id, descrNode.TryGetNode("builder"));
            ShowMiniChat = descrNode.GetBool("show_mini_chat", true);
            DisableManualTargeting = descrNode.GetBool("disable_manual_targeting", false);
            ImpactSystems = descrNode.GetStringList("impact_systems");
            RoadsImpactSystems = descrNode.GetStringList("roads_impact_systems");
            LocationScenarioSpawnRules = descrNode.GetNodeList("location_spawn_scenarios").Select(rawItem => new LocationSpawnScenarioRule(rawItem)).ToList();
            CanSpawnDogOutdoor = descrNode.GetBool("can_spawn_dog_outdoor", true);
            CanSpawnRobodog = descrNode.GetBool("can_spawn_robodog", true);
            CanSpawnCompanions = descrNode.GetBool("can_spawn_companions", true);
            IDictionary<string, object> spawnZonesNode = descrNode.TryGetNode("spawn_zones");
            SpawnZones = new Dictionary<string, SpawnZoneDescription>(spawnZonesNode.Count);
            foreach (string key in spawnZonesNode.Keys)
            {
                SpawnZones.Add(key, new SpawnZoneDescription(spawnZonesNode.GetNode(key)));
            }
            Spawners = BuildTypedDictionaryDescription<ISpawnerDescription>(descrNode.TryGetNode("spawners"));
            SpawnerIds = BuildSpawnerIds(Spawners);
            object rawSpawnerLimits = descrNode.TryGetValue("spawner_limits", out object rawSp) ? rawSp : null;
            SpawnerLimits = PoolLimitDescription.CreateLimits(rawSpawnerLimits, Id, out List<string> spawnerLimitIssues);
            SpawnerLimitIssues = spawnerLimitIssues ?? (IReadOnlyList<string>)Array.Empty<string>();
            PlacementGroups = BuildPlacementGroups(descrNode.GetNodeList("placement_groups"));
            object rawPlacementLimits = descrNode.TryGetValue("placement_limits", out object rawPl) ? rawPl : null;
            PlacementLimits = PoolLimitDescription.CreateLimits(rawPlacementLimits, Id, out List<string> placementLimitIssues);
            PlacementLimitIssues = placementLimitIssues ?? (IReadOnlyList<string>)Array.Empty<string>();
            BuilderRoomSpawnerGuard.EnsureUsable(Id, Spawners, Builder != null && Builder.DisableBuilder, GridSizeX, GridSizeZ);
            CharactersCulling = descrNode.ContainsKey("characters_culling")
                ? new CharactersCullingDescription(descrNode.GetNode("characters_culling"))
                : null;
            CharactersAnimatorCulling = new CharactersAnimatorCullingDescription(descrNode.TryGetNode("characters_animator_culling"));
            PointsOfInterests = descrNode.ContainsKey("points_of_interests")
                ? new LocationPointsOfInterestsDescription(descrNode.TryGetNode("points_of_interests"))
                : null;
        }

        // PORTED_RVA: 0x5cf9f20
        private static IReadOnlyList<string> BuildSpawnerIds(Dictionary<string, ISpawnerDescription> spawners)
        {
            if (spawners.Count == 0)
            {
                return Array.Empty<string>();
            }
            string[] ids = new string[spawners.Count];
            int i = 0;
            foreach (KeyValuePair<string, ISpawnerDescription> kvp in spawners)
            {
                ids[i++] = kvp.Key;
            }
            return ids;
        }

        // PORTED_RVA: 0x5cfa160
        private static List<PlacementGroupDescription> BuildPlacementGroups(IList<IDictionary<string, object>> rawData)
        {
            List<PlacementGroupDescription> result = new List<PlacementGroupDescription>(rawData.Count);
            foreach (IDictionary<string, object> node in rawData)
            {
                string id = node.GetString("id", string.Empty);
                result.Add(new PlacementGroupDescription(id, node));
            }
            return result;
        }

        // PORTED_RVA: 0x5cfa67c
        // PORTED_RVA: 0x5cfbadc
        public SystemContainer<CharacterModel> BuildImpactSystems(References references)
        {
            return new SystemContainer<CharacterModel>("impact_systems", ImpactSystems.Select(systemId => references.CharacterImpacts.ImpactSystems[systemId].CreateSystem(references)));
        }

        // PORTED_RVA: 0x5cfa800
        // PORTED_RVA: 0x5cfbb44
        public SystemContainer<CharacterModel> BuildRoadsImpactSystems(LocationController locationController, References references)
        {
            return new SystemContainer<CharacterModel>("roads_impact_systems", RoadsImpactSystems.Select(systemId => references.CharacterImpacts.RoadsImpactSystems[systemId].CreateSystem(locationController, references)));
        }

        // PORTED_RVA: 0x5cf8430
        private Dictionary<string, IList<CustomTuple<Vector3, Vector3>>> BuildUniqueAvatars(IDictionary<string, object> rawData)
        {
            Dictionary<string, IList<CustomTuple<Vector3, Vector3>>> result = new Dictionary<string, IList<CustomTuple<Vector3, Vector3>>>();
            foreach (string key in rawData.Keys)
            {
                IList<IDictionary<string, object>> nodes = rawData.GetNodeList(key);
                List<CustomTuple<Vector3, Vector3>> items = new List<CustomTuple<Vector3, Vector3>>();
                foreach (IDictionary<string, object> itemNode in nodes)
                {
                    List<float> pos = itemNode.GetFloatList("position");
                    List<float> rot = itemNode.GetFloatList("rotation");
                    items.Add(new CustomTuple<Vector3, Vector3>(new Vector3(pos[0], pos[1], pos[2]), new Vector3(rot[0], rot[1], rot[2])));
                }
                result.Add(key, items);
            }
            return result;
        }

        // PORTED_RVA: 0x5cf7fc4
        private Dictionary<string, IAmount> BuildAmounts(IDictionary<string, object> rawData)
        {
            Dictionary<string, IAmount> result = new Dictionary<string, IAmount>();
            foreach (string key in rawData.Keys)
            {
                result.Add(key, BuildTypedDescription<IAmount>(rawData.GetValue<object>(key, 0)));
            }
            return result;
        }

        // PORTED_RVA: 0x5cfa998
        public Vector3 GetGridCenterPosition()
        {
            if (ChunkGridSize == 0 || ChunkRes == 0)
            {
                return Vector3.zero;
            }
            float cellGridSize = (int)Math.Round(ChunkScale / ChunkGridSize);
            (float startX, float startZ) = GetGridStart(ChunkScale / ChunkRes);
            return new Vector3(startX + cellGridSize * GridSizeX * 0.5f, 0f, startZ + cellGridSize * GridSizeZ * 0.5f);
        }

        // PORTED_RVA: 0x5cfad20
        public float GetGridHeightByTab(string tabId, string sectionId)
        {
            return Builder.BuilderTabAndSectionToGridHeight.GetGridHeight(tabId, sectionId);
        }

        // PORTED_RVA: 0x5cfad44
        public Vector3 GridPointToReal(int x, int z)
        {
            float cellGridSize = (int)Math.Round(ChunkScale / ChunkGridSize);
            return GridPointToReal(x, z, cellGridSize);
        }

        // PORTED_RVA: 0x5cfae80
        public Vector3 GridPointToReal(int x, int z, float cellGridSize)
        {
            (float startX, float startZ) = GetGridStart(ChunkScale / ChunkRes);
            return new Vector3((x + 0.5f) * cellGridSize + startX, 0f, (z + 0.5f) * cellGridSize + startZ);
        }

        // PORTED_RVA: 0x5cfaee0
        public Vector3 WallGridPointToReal(int x, int z, float cellGridSize)
        {
            (float startX, float startZ) = GetGridStart(ChunkScale / ChunkRes);
            return new Vector3(x * cellGridSize + startX, 0f, z * cellGridSize + startZ);
        }

        // PORTED_RVA: 0x5cfaf34
        public BuilderCellCoords RealPointToGrid(Vector3 point)
        {
            float cellGridSize = (int)Math.Round(ChunkScale / ChunkGridSize);
            (float startX, float startZ) = GetGridStart(ChunkScale / ChunkRes);
            int x = (int)Math.Round((point.x - startX) / cellGridSize - 0.5f);
            int z = (int)Math.Round((point.z - startZ) / cellGridSize - 0.5f);
            return new BuilderCellCoords(x, z);
        }

        // PORTED_RVA: 0x5cfab14
        private (float, float) GetGridStart(float cellSize)
        {
            int gridCellSize = (int)Math.Round(ChunkScale / ChunkGridSize);
            float startX = GridOffsetX + ((ChunkScale * ChunkBorder + GridBorder[0] * gridCellSize) - ChunkScale * ChunksCountX * 0.5f) * cellSize;
            float startZ = GridOffsetZ + ((ChunkScale * ChunkBorder + GridBorder[3] * gridCellSize) - ChunkScale * ChunksCountZ * 0.5f) * cellSize;
            return (startX, startZ);
        }

        // PORTED_RVA: 0x5cf7b34
        private List<int> BuildGridBorders(IDictionary<string, object> descrNode)
        {
            if (descrNode.TryGetValue("grid_border", out object value))
            {
                if (value is IEnumerable<object>)
                {
                    return descrNode.GetIntList("grid_border");
                }
                int border = descrNode.GetInt("grid_border", 0);
                return new List<int> { border, border, border, border };
            }
            return new List<int> { 0, 0, 0, 0 };
        }

        // PORTED_RVA: 0x5cfb1e4
        public Vector3 GetInitialBuilderPosition(LocationModel location, IArguments args)
        {
            try
            {
                foreach (string requirementId in BuilderInitialPositions.Keys)
                {
                    if (location.Context.References.Requirements[requirementId].Requirement.Check(location, args))
                    {
                        Vector2 pos = BuilderInitialPositions[requirementId];
                        return new Vector3(pos.x, 0f, pos.y);
                    }
                }
            }
            catch (NullReferenceException)
            {
            }
            return Vector3.zero;
        }

        // PORTED_RVA: 0x5cfb764
        public bool IsUnique(string avatarId)
        {
            return _uniqueAvatars.ContainsKey(avatarId);
        }

        // PORTED_RVA: 0x5cfb7bc
        public Vector2 GetLocationSize()
        {
            return new Vector2((ChunksCountX - ChunkBorder * 2) * ChunkScale, (ChunksCountZ - ChunkBorder * 2) * ChunkScale);
        }

        // PORTED_RVA: 0x5cfb7e4
        public Vector2 GetLocationSizeWithBorders()
        {
            return new Vector2(ChunksCountX * ChunkScale, ChunksCountZ * ChunkScale);
        }

        // PORTED_RVA: 0x5cf8c90
        private static List<DamageLocationRule> BuildDamageLocationRules(IList<IDictionary<string, object>> rawRules)
        {
            if (rawRules == null || rawRules.Count == 0)
            {
                return new List<DamageLocationRule>(0);
            }
            List<DamageLocationRule> rules = new List<DamageLocationRule>(rawRules.Count);
            foreach (IDictionary<string, object> ruleNode in rawRules)
            {
                int weight = ruleNode.GetInt("weigth", 0);
                IDictionary<string, object> charactersNode = ruleNode.TryGetNode("characters");
                DamageLocationCharacterRule[] characters;
                if (charactersNode.Count == 0)
                {
                    characters = Array.Empty<DamageLocationCharacterRule>();
                }
                else
                {
                    characters = new DamageLocationCharacterRule[charactersNode.Count];
                    int i = 0;
                    foreach (KeyValuePair<string, object> kvp in charactersNode)
                    {
                        IDictionary<string, object> charNode = (IDictionary<string, object>)kvp.Value;
                        List<int> countList = charNode.GetIntList("count");
                        List<int> damageList = charNode.GetIntList("damage");
                        int minCount = countList.Count > 0 ? countList[0] : 0;
                        int maxCount = countList.Count > 1 ? countList[1] : 0;
                        int minDamage = damageList.Count > 0 ? damageList[0] : 0;
                        int maxDamage = damageList.Count > 1 ? damageList[1] : 0;
                        characters[i++] = new DamageLocationCharacterRule(kvp.Key, minCount, maxCount, minDamage, maxDamage);
                    }
                }
                IDictionary<string, object> resourcesNode = ruleNode.TryGetNode("resources");
                DamageLocationResourceRule[] resources;
                if (resourcesNode.Count == 0)
                {
                    resources = Array.Empty<DamageLocationResourceRule>();
                }
                else
                {
                    resources = new DamageLocationResourceRule[resourcesNode.Count];
                    int i = 0;
                    foreach (KeyValuePair<string, object> kvp in resourcesNode)
                    {
                        IList<object> resList = (IList<object>)kvp.Value;
                        int minCount = resList.Count > 0 ? Convert.ToInt32(resList[0]) : 0;
                        int maxCount = resList.Count > 1 ? Convert.ToInt32(resList[1]) : 0;
                        resources[i++] = new DamageLocationResourceRule(kvp.Key, minCount, maxCount);
                    }
                }
                rules.Add(new DamageLocationRule(weight, characters, resources));
            }
            return rules;
        }
    }
}
