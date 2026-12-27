// PORTED_CLASS: Assets.Core.Models.Location.LocationViewDescription
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Cats;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Labels;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Client.Game.Battle.Location.Roads;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location
{
    public sealed class LocationViewDescription : global::Assets.Core.Models.Description.Description, ILocationGroundData
    {
        public enum VerticalityType
        {
            Flat = 0,
            SingleFloor = 1,
            MultiFloor = 2,
        }

        private readonly List<LocationSunLightViewDescription> _fixedSunLightAddressables;
        private readonly List<LocationSunLightViewDescription> _customSunLightAddressables;

        // PORTED_RVA: 0x5d0cea0
        public bool NeedAO { get; }
        // PORTED_RVA: 0x5d0cea8
        public bool GenerateTerrain { get; }
        // PORTED_RVA: 0x5d0ceb0
        public int ObjectsGridResolution { get; }
        // PORTED_RVA: 0x5d0ceb8
        public List<Vector4> EmptyZones { get; }
        // PORTED_RVA: 0x5d0cec0
        public List<Vector4> LootZones { get; }
        // PORTED_RVA: 0x5d0cec8
        public Dictionary<string, List<Vector4>> LootObjectsPlaces { get; }
        // PORTED_RVA: 0x5d0ced0
        public Dictionary<string, List<Vector4>> ResourceObjectsPlaces { get; }
        // PORTED_RVA: 0x5d0ced8
        public List<Vector4> AvatarsZones { get; }
        // PORTED_RVA: 0x5d0cee0
        public Dictionary<string, Vector2> AvatarsSpawn { get; }
        // PORTED_RVA: 0x5d0cee8
        public Dictionary<string, Vector3> EntranceSlots { get; }
        // PORTED_RVA: 0x5d0cef0
        public Dictionary<string, IAmount> EntranceHeights { get; }
        // PORTED_RVA: 0x5d0cef8
        public List<Vector4> DecorZones { get; }
        // PORTED_RVA: 0x5d0cf00
        public Dictionary<string, IAmount> DecorObjects { get; }
        // PORTED_RVA: 0x5d0cf08
        public Dictionary<string, List<Vector4>> DecorPlaces { get; }
        // PORTED_RVA: 0x5d0cf10
        public Dictionary<string, List<Vector4>> RandomDecorPlaces { get; }
        // PORTED_RVA: 0x5d0cf18
        public Dictionary<string, IAmount> RandomDecorObjects { get; }
        // PORTED_RVA: 0x5d0cf20
        public GroundSettingsSelector GroundSettings { get; }
        // PORTED_RVA: 0x5d0cf28
        public List<string> AmbientSounds { get; }
        // PORTED_RVA: 0x5d0cf30
        public List<LocationTriggerViewDescription> LocationTriggers { get; }
        // PORTED_RVA: 0x5d0cf38
        public Vector3 FoundamentTutorialStartPosition { get; }
        // PORTED_RVA: 0x5d0cf44
        public Vector3 FoundamentTutorialStartRotation { get; }
        // PORTED_RVA: 0x5d0cf50
        public ILabel MusicTheme { get; }
        // PORTED_RVA: 0x5d0cf58
        public int Difficulty { get; }
        // PORTED_RVA: 0x5d0cf60
        public string Scene { get; }
        // PORTED_RVA: 0x5d0cf68
        public bool CanArrive { get; }
        // PORTED_RVA: 0x5d0cf70
        public LocationGroundType GroundType { get; }
        // PORTED_RVA: 0x5d0cf78
        public VerticalityType Verticality { get; }
        // PORTED_RVA: 0x5d0cf80
        public float FloorGap { get; }
        // PORTED_RVA: 0x5d0cf88
        public bool DeleteStackLock { get; }
        // PORTED_RVA: 0x5d0cf90
        public bool UseDangerLevelBar { get; }
        // PORTED_RVA: 0x5d0cf98
        public ViewHidingObjectsSettings HidingObjectsSettings { get; }
        // PORTED_RVA: 0x5d0cfa0
        public Dictionary<string, List<Vector3>> SyncAnomaliesPlaces { get; }
        // PORTED_RVA: 0x5d0cfa8
        public bool IsUserConsumer { get; }
        // PORTED_RVA: 0x5d0cfb0
        public GenderPrefabs CustomPlayerPrefabBundle { get; }
        // PORTED_RVA: 0x5d0cfb8
        public List<LocationWeatherSfxViewDescription> WeatherSfx { get; }
        // PORTED_RVA: 0x5d0cfc0
        public bool Snowfall { get; }
        // PORTED_RVA: 0x5d0cfc8
        public string SnowConfigAddressable { get; }
        // PORTED_RVA: 0x5d0cfd0
        public bool Breath { get; }
        // PORTED_RVA: 0x5d0cfd8
        public bool DraggingAvailable { get; }
        // PORTED_RVA: 0x5d0cfe0
        public string TypeLocation { get; }
        // PORTED_RVA: 0x5d0cfe8
        public List<string> Spawners { get; }
        // PORTED_RVA: 0x5d0cff0
        public IAmount CustomTime { get; }
        // PORTED_RVA: 0x5d0cff8
        public bool ShowBubble { get; }
        // PORTED_RVA: 0x5d0d000
        public bool DisableXrayCamera { get; }
        // PORTED_RVA: 0x5d0d008
        public bool HeightFogReflection { get; }
        // PORTED_RVA: 0x5d0d010
        public bool HasCustomTime { get; }
        // PORTED_RVA: 0x5d0d018
        public List<string> Components { get; }
        // PORTED_RVA: 0x5d0d020
        public List<string> Behaviours { get; }
        // PORTED_RVA: 0x5d0d028
        public bool UpdateBuilderRoof { get; }
        // PORTED_RVA: 0x5d0d030
        public bool CanBuildOnLocation { get; }
        // PORTED_RVA: 0x5d0d038
        public IRequirement BuildRequirement { get; }
        // PORTED_RVA: 0x5d0d040
        public string BuilderFoundationDefaultMaterialId { get; }
        // PORTED_RVA: 0x5d0d048
        public string BuilderFoundationDisabledMaterialId { get; }
        // PORTED_RVA: 0x5d0d050
        public string BuilderWallDefaultMaterialId { get; }
        // PORTED_RVA: 0x5d0d058
        public string BuilderWallDisabledMaterialId { get; }
        // PORTED_RVA: 0x5d0d060
        public string ShaderVariantsCollection { get; }
        // PORTED_RVA: 0x5d0d068
        public List<LocationShaderVariantOverrideDescription> OverrideShaderVariants { get; }
        // PORTED_RVA: 0x5d0d070
        public ILabel CameraModeId { get; }
        // PORTED_RVA: 0x5d0d078
        public bool AllowCatsDecor { get; }
        // PORTED_RVA: 0x5d0d080
        private Dictionary<string, Vector3> ClearSlots { get; }
        // PORTED_RVA: 0x5d0d088
        public IRoadsDescription RoadsDescription { get; }
        // PORTED_RVA: 0x5d0d090
        public bool ExtraLargeLocation { get; }
        // PORTED_RVA: 0x5d0d098
        public bool AvoidToDeleteCauseGeneration { get; }
        // PORTED_RVA: 0x5d0d0a0
        public float OverrideSunPower { get; }
        // PORTED_RVA: 0x5d0d0a8
        public float GroundMarkersMinHeight { get; }
        // PORTED_RVA: 0x5d0d0b0
        public LocationStreamingDescription Streaming { get; }
        // PORTED_RVA: 0x5d0d0b8
        public ILabel SeasonId { get; }

        // PORTED_RVA: 0x5d0d0c0
        public LocationViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            GenerateTerrain = descrNode.GetBool("generate_terrain", true);
            ObjectsGridResolution = descrNode.GetInt("objects_grid_resolution", 0);
            EmptyZones = GetVector4List(descrNode.GetObjectList("empty_zones"));
            LootZones = GetVector4List(descrNode.GetObjectList("loot_zones"));
            LootObjectsPlaces = GetPlaces4(descrNode.TryGetNode("loot_objects_places"));
            ResourceObjectsPlaces = GetPlaces4(descrNode.TryGetNode("resource_objects_places"));
            AvatarsZones = GetVector4List(descrNode.GetObjectList("avatars_zones"));
            AvatarsSpawn = GetSpawns(descrNode.TryGetNode("avatars_spawn"));
            EntranceSlots = descrNode.GetDictionaryStringVector3("entrance_slots");
            EntranceHeights = new Dictionary<string, IAmount>();
            IDictionary<string, object> entranceHeightsNode = descrNode.TryGetNode("entrance_heights");
            foreach (string key in entranceHeightsNode.Keys)
            {
                EntranceHeights[key] = FactoryManager.Factory.Build<IAmount>(entranceHeightsNode.GetValue<object>(key, 0));
            }
            ClearSlots = descrNode.GetDictionaryStringVector3("clear_slots");
            DecorZones = GetVector4List(descrNode.GetObjectList("decor_zones"));
            DecorObjects = BuildAmounts(descrNode.TryGetNode("decor_objects"));
            DecorPlaces = GetPlaces4(descrNode.TryGetNode("decor_places"));
            RandomDecorObjects = BuildAmounts(descrNode.TryGetNode("random_decor_objects"));
            RandomDecorPlaces = GetPlaces4(descrNode.TryGetNode("random_decor_places"));
            AmbientSounds = descrNode.GetStringList("ambient_sounds");
            LocationTriggers = BuildLocationTriggers(descrNode.GetObjectList("location_triggers"));
            FoundamentTutorialStartPosition = GetVector3(descrNode.GetFloatList("foundament_tutorial_start_position"), Vector3.zero);
            FoundamentTutorialStartRotation = GetVector3(descrNode.GetFloatList("foundament_tutorial_start_rotation"), Vector3.zero);
            MusicTheme = BuildTypedDescription<ILabel>(descrNode.GetValue<object>("music_theme"));
            Difficulty = descrNode.GetInt("difficulty", 0);
            Scene = descrNode.GetString("scene", string.Empty);
            CanArrive = descrNode.GetBool("can_arrive", true);
            GroundSettings = new GroundSettingsSelector(descrNode.TryGetNode("ground_settings"));
            _customSunLightAddressables = BuildLocationSunLightViewList(descrNode.GetObjectList("custom_sun_light_addressables"));
            Snowfall = descrNode.GetBool("snowfall", false);
            SnowConfigAddressable = descrNode.GetString("snow_config_addressable", string.Empty);
            WeatherSfx = BuildWeatherSfxList(descrNode.GetObjectList("weather_sfx"));
            Breath = descrNode.GetBool("breath", false);
            DraggingAvailable = descrNode.GetBool("dragging_available", true);
            TypeLocation = descrNode.GetString("type_location", "default");
            DeleteStackLock = descrNode.GetBool("delete_stack_lock", false);
            UseDangerLevelBar = descrNode.GetBool("use_danger_level_bar", false);
            IsUserConsumer = descrNode.GetBool("is_user_consumer", true);
            NeedAO = descrNode.GetBool("need_ao", false);
            SyncAnomaliesPlaces = BuildSyncAnomaliesPlaces(descrNode.TryGetNode("sync_anomalies_places"));
            CustomPlayerPrefabBundle = new GenderPrefabs(descrNode.TryGetNode("custom_player_prefab_bundle"));
            Spawners = descrNode.GetStringList("spawners");
            if (descrNode.ContainsKey("custom_time"))
            {
                HasCustomTime = true;
                CustomTime = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue<object>("custom_time", -1));
            }
            ShowBubble = descrNode.GetBool("show_bubble", false);
            GroundType = descrNode.GetEnum<LocationGroundType>("ground_type", LocationGroundType.Plane).AssertIsTrue("Unknown ground_type in location view '{0}'", id);
            Verticality = descrNode.GetEnum<VerticalityType>("verticality", VerticalityType.Flat).AssertIsTrue("Unknown verticality in location view '{0}'", id);
            FloorGap = descrNode.GetFloat("floor_gap", 1f);
            DisableXrayCamera = descrNode.GetBool("disable_xray_camera", false);
            HeightFogReflection = descrNode.GetBool("height_fog_reflection", false);
            Components = descrNode.GetStringList("components");
            Behaviours = descrNode.GetStringList("behaviours");
            UpdateBuilderRoof = descrNode.GetBool("update_builder_roof", true);
            CanBuildOnLocation = descrNode.GetBool("can_build_on_location", false);
            BuildRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("build_requirement"));
            _fixedSunLightAddressables = BuildLocationSunLightViewList(descrNode.GetObjectList("fixed_sun_light_addressables"));
            HidingObjectsSettings = new ViewHidingObjectsSettings(descrNode.TryGetNode("hiding_objects_settings"));
            BuilderFoundationDefaultMaterialId = descrNode.GetString("builder_foundation_default_material_id", string.Empty);
            BuilderFoundationDisabledMaterialId = descrNode.GetString("builder_foundation_disabled_material_id", string.Empty);
            BuilderWallDefaultMaterialId = descrNode.GetString("builder_wall_default_material_id", string.Empty);
            BuilderWallDisabledMaterialId = descrNode.GetString("builder_wall_disabled_material_id", string.Empty);
            ShaderVariantsCollection = descrNode.GetString("shader_variants_collection", "shaders/BuilderEvent");
            OverrideShaderVariants = BuildShaderVariantOverrides(descrNode.GetNodeList("override_shader_variants"));
            AllowCatsDecor = descrNode.GetBool("allow_cats_decor", false);
            CameraModeId = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue("camera_mode_id", "default_mode"));
            SeasonId = FactoryManager.Factory.Build<ILabel>(descrNode.GetValue<object>("season_id"));
            IDictionary<string, object> roadsNode = descrNode.TryGetNode("roads_description");
            RoadsDescription = FactoryManager.Factory.Build<IRoadsDescription>(roadsNode.GetString("type", string.Empty), roadsNode);
            ExtraLargeLocation = descrNode.GetBool("extra_large_location", false);
            AvoidToDeleteCauseGeneration = descrNode.GetBool("avoid_to_delete_cause_generation", true);
            OverrideSunPower = descrNode.GetFloat("override_sun_power", -1f);
            GroundMarkersMinHeight = descrNode.GetFloat("ground_markers_min_height", float.MinValue);
            Streaming = new LocationStreamingDescription(descrNode.TryGetNode("streaming"));
        }

        // PORTED_RVA: 0x5d106d4
        private void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x5d106d8
        public string GetFixedSunLightSystemDataAddressables(IEntity entity, IArguments args = null)
        {
            foreach (LocationSunLightViewDescription item in _fixedSunLightAddressables)
            {
                if (item.Requirement.Check(entity, args))
                {
                    return item.Addressables;
                }
            }
            return string.Empty;
        }

        // PORTED_RVA: 0x5d108d8
        public string GetCustomSunLightSystemDataAddressables(IEntity entity, IArguments args = null)
        {
            foreach (LocationSunLightViewDescription item in _customSunLightAddressables)
            {
                if (item.Requirement.Check(entity, args))
                {
                    return item.Addressables;
                }
            }
            return "asset_Common";
        }

        // PORTED_RVA: 0x5d0f7b4
        private List<LocationTriggerViewDescription> BuildLocationTriggers(IList<object> rawData)
        {
            List<LocationTriggerViewDescription> list = new List<LocationTriggerViewDescription>();
            for (int i = 0; i < rawData.Count; i++)
            {
                list.Add(new LocationTriggerViewDescription((IDictionary<string, object>)rawData[i]));
            }
            return list;
        }

        // PORTED_RVA: 0x5d0fd50
        private List<LocationWeatherSfxViewDescription> BuildWeatherSfxList(IList<object> rawData)
        {
            List<LocationWeatherSfxViewDescription> list = new List<LocationWeatherSfxViewDescription>();
            for (int i = 0; i < rawData.Count; i++)
            {
                list.Add(new LocationWeatherSfxViewDescription((IDictionary<string, object>)rawData[i]));
            }
            return list;
        }

        // PORTED_RVA: 0x5d0fae4
        private List<LocationSunLightViewDescription> BuildLocationSunLightViewList(IList<object> rawData)
        {
            List<LocationSunLightViewDescription> list = new List<LocationSunLightViewDescription>();
            for (int i = 0; i < rawData.Count; i++)
            {
                list.Add(new LocationSunLightViewDescription((IDictionary<string, object>)rawData[i]));
            }
            return list;
        }

        // PORTED_RVA: 0x5d0ffbc
        private Dictionary<string, List<Vector3>> BuildSyncAnomaliesPlaces(IDictionary<string, object> rawData)
        {
            Dictionary<string, List<Vector3>> result = new Dictionary<string, List<Vector3>>();
            foreach (string key in rawData.Keys)
            {
                result.Add(key, GetVector3List(rawData.GetObjectList(key)));
            }
            return result;
        }

        // PORTED_RVA: 0x5d10d30
        private List<Vector3> GetVector3List(IList<object> rawData)
        {
            List<Vector3> list = new List<Vector3>();
            for (int i = 0; i < rawData.Count; i++)
            {
                List<float> coords = rawData.GetFloatList(i);
                list.Add(new Vector3(coords[0], coords[1], coords[2]));
            }
            return list;
        }

        // PORTED_RVA: 0x5d0ea5c
        private List<Vector4> GetVector4List(IList<object> rawData)
        {
            List<Vector4> list = new List<Vector4>();
            for (int i = 0; i < rawData.Count; i++)
            {
                List<float> coords = rawData.GetFloatList(i);
                list.Add(new Vector4(coords[0], coords[1], coords[2], coords[3]));
            }
            return list;
        }

        // PORTED_RVA: 0x5d10f20
        private List<Vector4> GetVector4List(IList<object> rawData, float defaultValue)
        {
            List<Vector4> list = new List<Vector4>();
            for (int i = 0; i < rawData.Count; i++)
            {
                List<float> coords = rawData.GetFloatList(i);
                while (coords.Count < 4)
                {
                    coords.Add(defaultValue);
                }
                list.Add(new Vector4(coords[0], coords[1], coords[2], coords[3]));
            }
            return list;
        }

        // PORTED_RVA: 0x5d111c4
        private Dictionary<string, List<Vector3>> GetPlaces(IDictionary<string, object> rawData)
        {
            Dictionary<string, List<Vector3>> result = new Dictionary<string, List<Vector3>>();
            foreach (string key in rawData.Keys)
            {
                result.Add(key, GetVector3List(rawData.GetObjectList(key)));
            }
            return result;
        }

        // PORTED_RVA: 0x5d0ec60
        private Dictionary<string, List<Vector4>> GetPlaces4(IDictionary<string, object> rawData)
        {
            Dictionary<string, List<Vector4>> result = new Dictionary<string, List<Vector4>>();
            foreach (string key in rawData.Keys)
            {
                result.Add(key, GetVector4List(rawData.GetObjectList(key), 0f));
            }
            return result;
        }

        // PORTED_RVA: 0x5d0f00c
        private Dictionary<string, Vector2> GetSpawns(IDictionary<string, object> rawData)
        {
            Dictionary<string, Vector2> result = new Dictionary<string, Vector2>();
            foreach (KeyValuePair<string, object> kvp in rawData)
            {
                result.Add(kvp.Key, GetVector2From3(rawData.GetFloatList(kvp.Key)));
            }
            return result;
        }

        // PORTED_RVA: 0x5d0f344
        private Dictionary<string, IAmount> BuildAmounts(IDictionary<string, object> rawData)
        {
            Dictionary<string, IAmount> result = new Dictionary<string, IAmount>();
            foreach (string key in rawData.Keys)
            {
                result.Add(key, BuildTypedDescription<IAmount>(rawData.GetValue<object>(key, 0)));
            }
            return result;
        }

        // PORTED_RVA: 0x5d115e8
        private Vector2 GetVector2(List<float> rawData)
        {
            return new Vector2(rawData[0], rawData[1]);
        }

        // PORTED_RVA: 0x5d11664
        private Vector3 GetVector3(List<float> rawData)
        {
            return new Vector3(rawData[0], rawData[1], rawData[2]);
        }

        // PORTED_RVA: 0x5d0fa20
        private Vector3 GetVector3(List<float> rawData, Vector3 defaultValue)
        {
            return rawData.Count > 2 ? new Vector3(rawData[0], rawData[1], rawData[2]) : defaultValue;
        }

        // PORTED_RVA: 0x5d1156c
        private Vector2 GetVector2From3(List<float> rawData)
        {
            return new Vector2(rawData[0], rawData[2]);
        }

        // PORTED_RVA: 0x5d103fc
        private static List<LocationShaderVariantOverrideDescription> BuildShaderVariantOverrides(IList<IDictionary<string, object>> rawOverrides)
        {
            List<LocationShaderVariantOverrideDescription> list = new List<LocationShaderVariantOverrideDescription>(rawOverrides.Count);
            for (int i = 0; i < rawOverrides.Count; i++)
            {
                IDictionary<string, object> node = rawOverrides[i];
                list.Add(new LocationShaderVariantOverrideDescription(node.GetString("shader", string.Empty), node));
            }
            return list;
        }

        // PORTED_RVA: 0x5d116f8
        public ICatsBattleDecor BuildCatsBattleDecorController(GameManager manager, BattleController battleController)
        {
            if (AllowCatsDecor)
            {
                return new CatsBattleDecorController(manager, battleController);
            }
            return new EmptyCatsBattleDecorController();
        }

        // PORTED_RVA: 0x5d1179c
        // PORTED_RVA: 0x5d11934
        public IEnumerable<(string, Vector3)> GetClearSlots(LocationModel locationModel)
        {
            foreach (KeyValuePair<string, Vector3> kvp in ClearSlots)
            {
                yield return (kvp.Key, kvp.Value);
            }
            IReadOnlyDictionary<string, LocationObjectGenerateDescription> locationObjects = locationModel.Description.LocationObjects;
            foreach (LocationObjectModel obj in locationModel.LocationObjects.Values)
            {
                if (locationObjects.TryGetValue(obj.Id, out LocationObjectGenerateDescription generateDescription) && generateDescription.ClearSlots.Count > 0)
                {
                    foreach (KeyValuePair<string, Vector3> kvp in generateDescription.ClearSlots)
                    {
                        yield return (kvp.Key, kvp.Value);
                    }
                }
            }
        }
    }
}
