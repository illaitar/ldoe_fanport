// PORTED_CLASS: Assets.Core.Models.Users.LocationGeneratorMediator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any.Addressable;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle.Location.Generation.LocationTerrain;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Assets.Core.Models.Location;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.ResourceObjects.Views;
using Assets.LocationGenerator;
using Client.Game.Battle.Location.Roads;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using LdoeClient.Location;
using Location.GeneratorController;
using Location.GeneratorController.ExplorationGeneratorController;
using Location.GeneratorController.NavMeshBaking;
using Location.GeneratorController.SwampGeneratorController;
using Models.Unit;
using RoadGenerator;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Pool;
using Object = UnityEngine.Object;

namespace Assets.Core.Models.Users
{
    public sealed class LocationGeneratorMediator : IDisposable
    {
        private readonly BundleLoader _bundleLoader;
        private readonly IDebugLogger _logger;
        private Mesh _combinedTerrainMesh;
        private LocationNavMeshStampRebuilder _navMeshStampRebuilder;

        // PORTED_RVA: 0x5f788d0
        public LocationGeneratorMediator(LoadManager loadManager)
        {
            _bundleLoader = loadManager.GetLoader(LoaderType.Generators);
        }

        // PORTED_RVA: 0x5f78918
        public IAwaiter<Unit> Init(LocationController locationController)
        {
            LocationModel location = locationController.LocationModel;
            LocationStructureDescription structureDescription = location.Context.References.LocationStructureDescriptions[location.Id];
            UnityEngine.Random.InitState(location.Seed);
            LocationStructureSettingsDescription settingsDescription = location.Context.References.LocationStructureSettingsDescription;
            string seasonId = locationController.ViewDescription.GroundSettings.CalcGroundSettingsId(location.Context.Player, location.Context.Arguments);
            PointOfInterestProvider.Config poiConfig = location.Context.Player.PointOfInterestProvider.GetActualConfig(location);
            GeneratorParameters parameters = new GeneratorParameters(
                location.Context,
                structureDescription,
                settingsDescription,
                location.Context.References.PointOfInterestSpawnScenarios.MajorMinorPointsOfInterests,
                location.Context.References.PointOfInterestSpawnScenarios.UltraMinorPointsOfInterests,
                seasonId,
                poiConfig.SandboxTerrainPreviewMode,
                _bundleLoader);
            return StartGeneration(locationController, parameters);
        }

        // PORTED_RVA: 0x5f78c34
        public void Dispose()
        {
            if (_combinedTerrainMesh != null)
            {
                Object.Destroy(_combinedTerrainMesh);
                _combinedTerrainMesh = null;
            }
            if (_navMeshStampRebuilder != null)
            {
                _navMeshStampRebuilder.Deactivate();
                _navMeshStampRebuilder = null;
            }
        }

        // PORTED_RVA: 0x5f78b24
        private async IAwaiter<Unit> StartGeneration(LocationController locationController, GeneratorParameters parameters)
        {
            LocationModel location = locationController.LocationModel;
            LocationContainer container = locationController.LocationContainer;
            GameObject locationCollider = container.LocationCollider;
            NavMeshSurface navMeshSurface = container.NavMeshSurface;

            NavMeshBuildSettings buildSettings = NavMeshBakeAlgorithm.ResolveAgentBuildSettings(navMeshSurface);
            location.SetDefaultMaxOffsetFromNavmesh(NavMeshBakeAlgorithm.ResolveHeightQuantizationStep(buildSettings) + LocationModel.NavMeshOffsetSafetyMargin);

            float size = Mathf.Max(locationController.Description.GetLocationSizeWithBorders().x, 0.001f);
            locationCollider.transform.localScale = Vector3.one * size;
            navMeshSurface.BuildNavMesh();

            GeneratorController generatorController = SpawnGenerator();
            IReadOnlyList<PointOfInterestPlacement> dynamicPoiPlacements = null;
            if (generatorController is ExplorationGeneratorController)
            {
                await GenerateLocation(() => MarkSurface(locationController, generatorController), null);
            }
            else if (generatorController is SwampGeneratorController swampGenerator)
            {
                dynamicPoiPlacements = CollectPointOfInterestPlacements();
                swampGenerator.SetPoiPlacements(dynamicPoiPlacements);
                await GenerateLocation(() => MarkHeightLevels(locationController, generatorController, parameters), UpdateSwampCollider);
            }

            return Unit.unit;

            async IAwaiter<Unit> GenerateLocation(Action beforeFinalize, Action afterFinalize)
            {
                await generatorController.WaitCreation();
                await generatorController.InitGenerator(parameters);
                beforeFinalize?.Invoke();
                RegisterLocationNavMeshStamps();
                await generatorController.FinalizeGenerator(navMeshSurface);
                AttachNavMeshRebuilder();
                afterFinalize?.Invoke();
                SpawnGeneratorDecors();
                SpawnResourceObjectsAtPointsOfInterests();
                SpawnObjectsAtPlacementZones();
                SetSeasonMaterialToRoads(locationController, generatorController);
                generatorController.TryToApplyFullScenePreview();
                return Unit.unit;
            }

            void UpdateSwampCollider()
            {
                TerrainGenerator terrainGenerator = generatorController.TerrainGenerator;
                Matrix4x4 worldToLocal = locationCollider.transform.worldToLocalMatrix;
                Matrix4x4 offsetMatrix = Matrix4x4.Translate(terrainGenerator.TerrainCenteringOffset);
                Matrix4x4 matrix = worldToLocal * offsetMatrix;
                _combinedTerrainMesh = terrainGenerator.ExportCombinedTerrain(5, matrix);
                locationCollider.GetComponent<MeshCollider>().sharedMesh = _combinedTerrainMesh;
            }

            IReadOnlyList<PointOfInterestPlacement> CollectPointOfInterestPlacements()
            {
                Dictionary<string, MajorMinorPointOfInterestModel> pois = location.ActiveMajorMinorPointsOfInterests;
                List<PointOfInterestPlacement> placements = new List<PointOfInterestPlacement>(pois.Count);
                foreach (MajorMinorPointOfInterestModel poi in pois.Values)
                {
                    placements.Add(new PointOfInterestPlacement(poi.Description.Id, new Vector2(poi.Position.x, poi.Position.z), poi.RotationQuaternion.eulerAngles.y));
                }
                return placements;
            }

            GeneratorController SpawnGenerator()
            {
                GameObject prefab = _bundleLoader.Get<GameObject>(location.Description.PointsOfInterests.GeneratorPrefab);
                return Object.Instantiate(prefab, locationController.LocationContainer.LocationTransform).GetComponentInChildren<GeneratorController>();
            }

            void SpawnGeneratorDecors()
            {
                foreach (string decorAddressable in locationController.Description.PointsOfInterests.GeneratorDecorPrefabs)
                {
                    GameObject prefab = _bundleLoader.Get<GameObject>(decorAddressable);
                    Object.Instantiate(prefab, locationController.LocationContainer.LocationTransform);
                }
            }

            void SpawnResourceObjectsAtPointsOfInterests()
            {
                if (location.GenerationState != LocationGenerationState.GenerationCompleted)
                {
                    locationController.Generator.Resources.GenerateResources(locationController);
                }
            }

            int RegisterLocationNavMeshStamps()
            {
                return generatorController.NavMeshStampRegistry.RegisterSupportedObjects(locationController);
            }

            void AttachNavMeshRebuilder()
            {
                _navMeshStampRebuilder = new LocationNavMeshStampRebuilder(locationController, generatorController, navMeshSurface);
                _navMeshStampRebuilder.Activate();
            }

            void SpawnObjectsAtPlacementZones()
            {
                LsdPlacementZone filterMask = location.GenerationState == LocationGenerationState.GenerationCompleted
                    ? LsdPlacementZone.ArtDecors
                    : LsdPlacementZone.All;

                using (generatorController.GetZonePoints(out IReadOnlyList<SpawnDataPoint> zonePoints, filterMask, dynamicPoiPlacements))
                {
                    Dictionary<string, List<(Vector3, string)>> avatars = DictionaryPool<string, List<(Vector3, string)>>.Get();
                    Dictionary<string, List<(Vector3, string)>> resources = DictionaryPool<string, List<(Vector3, string)>>.Get();
                    Dictionary<string, List<(Vector3, string)>> artDecors = DictionaryPool<string, List<(Vector3, string)>>.Get();

                    foreach (SpawnDataPoint point in zonePoints)
                    {
                        Dictionary<string, List<(Vector3, string)>> targetDict;
                        if (point.ZoneType == LsdZoneType.Avatars)
                        {
                            targetDict = avatars;
                        }
                        else if (point.ZoneType == LsdZoneType.Resources)
                        {
                            targetDict = resources;
                        }
                        else if (point.ZoneType == LsdZoneType.ArtDecors)
                        {
                            targetDict = artDecors;
                        }
                        else
                        {
                            continue;
                        }

                        if (!targetDict.TryGetValue(point.Id, out List<(Vector3, string)> list))
                        {
                            list = ListPool<(Vector3, string)>.Get();
                            targetDict.Add(point.Id, list);
                        }
                        list.Add((point.Position, point.BehaviourId));
                    }

                    if (location.GenerationState == LocationGenerationState.GenerationCompleted)
                    {
                        locationController.Generator.Resources.RestoreResources();
                    }
                    else
                    {
                        SpawnAvatars(avatars);
                        SpawnResourceObjects(resources);
                    }
                    SpawnArtDecors(artDecors);

                    ReleaseSpawnObjects(avatars);
                    ReleaseSpawnObjects(resources);
                    ReleaseSpawnObjects(artDecors);
                }
            }

            void SpawnAvatars(Dictionary<string, List<(Vector3, string)>> avatars)
            {
                System.Random random = new System.Random(navMeshSurface.agentTypeID);
                foreach (KeyValuePair<string, List<(Vector3, string)>> pair in avatars)
                {
                    string avatarId = pair.Key;
                    foreach ((Vector3 pos, string behaviourId) in pair.Value)
                    {
                        float rotation = random.Next(0, 360);
                        global::Assets.Core.Models.Characters.CharacterModel character = location.Characters.AddAvatar(avatarId, pos, location, location.Context.Player, rotation);
                        if (!string.IsNullOrEmpty(behaviourId))
                        {
                            character.SetBehaviour(behaviourId);
                        }
                        character.InitPosition();
                    }
                }
            }

            void SpawnResourceObjects(Dictionary<string, List<(Vector3, string)>> resources)
            {
                System.Random random = new System.Random(navMeshSurface.agentTypeID);
                foreach (KeyValuePair<string, List<(Vector3, string)>> pair in resources)
                {
                    Spawn(pair.Key, pair.Value, ref random);
                }
            }

            void SpawnArtDecors(Dictionary<string, List<(Vector3, string)>> artDecors)
            {
                string assetPackAddress = navMeshSurface.name;
                if (string.IsNullOrEmpty(assetPackAddress))
                {
                    return;
                }
                LocationAssetPack assetPack = _bundleLoader.GetLoadedOrGet<LocationAssetPack>(assetPackAddress);
                System.Random random = new System.Random(navMeshSurface.agentTypeID);
                foreach (KeyValuePair<string, List<(Vector3, string)>> pair in artDecors)
                {
                    ArtDecorEntry entry = assetPack.GetArtDecorEntry(pair.Key);
                    foreach ((Vector3 pos, string _) in pair.Value)
                    {
                        Vector3 spawnPos = entry.UseZeroYPosition ? new Vector3(pos.x, 0f, pos.z) : pos;
                        int rx = random.Next(entry.XRotationRange.x, entry.XRotationRange.y);
                        int ry = random.Next(entry.YRotationRange.x, entry.YRotationRange.y);
                        int rz = random.Next(entry.ZRotationRange.x, entry.ZRotationRange.y);
                        Quaternion rot = Quaternion.Euler(rx, ry, rz);
                        locationController.Streaming.AddArtDecor(entry.Prefab, spawnPos, rot);
                    }
                }
            }

            void Spawn(string resourceObjectId, IReadOnlyList<(Vector3, string)> positions, ref System.Random random)
            {
                ResourceObjectDescription descr = location.Context.References.ResourceObjects[resourceObjectId];
                ResourceObjectView view = location.Context.References.ResourceObjectViews[resourceObjectId];
                using (ListPool<(ResourceObjectModel, Vector4, float)>.Get(out List<(ResourceObjectModel, Vector4, float)> spawnedList))
                {
                    foreach ((Vector3 pos, string _) in positions)
                    {
                        ResourceObjectModel model = new ResourceObjectModel(resourceObjectId, descr, EmptyRaw.Default);
                        location.ResourceObjects.AddItem(model, string.Empty);
                        int rot = random.Next((int)view.Rotation.x, (int)view.Rotation.y);
                        spawnedList.Add((model, new Vector4(pos.x, rot, pos.z, 0f), pos.y));
                    }
                    locationController.Generator.Resources.GenerateResources(spawnedList);
                }
            }
        }

        // PORTED_RVA: 0x5f7ad7c
        private static void ReleaseSpawnObjects(Dictionary<string, List<(Vector3, string)>> objects)
        {
            foreach (List<(Vector3, string)> list in objects.Values)
            {
                ListPool<(Vector3, string)>.Release(list);
            }
            DictionaryPool<string, List<(Vector3, string)>>.Release(objects);
        }

        // PORTED_RVA: 0x5f78d04
        public bool TryGetGeneratedPointsOfInterests(LocationModel location, out IReadOnlyList<MajorMinorPointOfInterestModel.Data> majorMinorPointsOfInterests, out IReadOnlyList<UltraMinorPointOfInterestModel.Data> ultraMinorPointsOfInterests)
        {
            if (location.Context.References.LocationStructureDescriptions.TryGetValue(location.Id, out LocationStructureDescription structureDescription))
            {
                majorMinorPointsOfInterests = GenerateMajorMinorPointsOfInterests();
                ultraMinorPointsOfInterests = GenerateUltraMinorPointsOfInterests();
            }
            else
            {
                majorMinorPointsOfInterests = null;
                ultraMinorPointsOfInterests = null;
            }
            return majorMinorPointsOfInterests != null;

            bool IsRequirementMet(string requirementId)
            {
                return location.Context.References.Requirements[requirementId].Requirement.Check(location.Context.Player, location.Context.Arguments);
            }

            IReadOnlyList<MajorMinorPointOfInterestModel.Data> GenerateMajorMinorPointsOfInterests()
            {
                LocationStructureSettingsDescription settings = location.Context.References.LocationStructureSettingsDescription;
                List<MajorMinorPointOfInterestModel.Data> result = new List<MajorMinorPointOfInterestModel.Data>(structureDescription.EntitySlots.Count);
                System.Random random = new System.Random();
                foreach (EntitySlotDescription entitySlot in structureDescription.EntitySlots)
                {
                    if (entitySlot.Type == EntitySlotDescription.SlotType.Poi)
                    {
                        GenerateStaticPointsOfInterests(entitySlot, location.Context.References.PointOfInterestSpawnScenarios.MajorMinorPointsOfInterests, result);
                    }
                    else if (entitySlot.Type == EntitySlotDescription.SlotType.PoiSlot)
                    {
                        GenerateDynamicPointsOfInterestsForEntitySlot(entitySlot, settings, location.Context.References.PointOfInterestSpawnScenarios.MajorMinorPointsOfInterests, result, ref random);
                    }
                }
                return result;
            }

            IReadOnlyList<UltraMinorPointOfInterestModel.Data> GenerateUltraMinorPointsOfInterests()
            {
                IReadOnlyDictionary<string, UltraMinorPointOfInterestDescription> microPoiDescriptions = GameManager.Instance.References.LocationStructureSettingsDescription != null
                    ? GameManager.Instance.References.PointOfInterestSpawnScenarios.UltraMinorPointsOfInterests
                    : null;
                List<UltraMinorPointOfInterestModel.Data> result = new List<UltraMinorPointOfInterestModel.Data>(structureDescription.EntitySlots.Count);
                foreach (EntitySlotDescription entitySlot in structureDescription.EntitySlots)
                {
                    if (entitySlot.Type == EntitySlotDescription.SlotType.MicroPoi)
                    {
                        UltraMinorPointOfInterestDescription descr = microPoiDescriptions[entitySlot.Id];
                        foreach (Vector3 pos in entitySlot.Positions)
                        {
                            result.Add(new UltraMinorPointOfInterestModel.Data(Guid.NewGuid().ToString(), descr, new Vector3(pos.x, 0f, pos.z), pos.y));
                        }
                    }
                }
                return result;
            }

            void GenerateDynamicPointsOfInterestsForEntitySlot(EntitySlotDescription entitySlot, LocationStructureSettingsDescription settings, IReadOnlyDictionary<string, MajorMinorPointOfInterestDescription> poiDescriptions, List<MajorMinorPointOfInterestModel.Data> result, ref System.Random random)
            {
                PoiGroupDescription group = GetPointOfInterestGroup(entitySlot.Id, settings);
                using (SlotAssignmentResolver.Resolve(IsRequirementMet, group.Entries, entitySlot.Positions.Count, random, out List<SlotAssignment> assignments))
                {
                    foreach (SlotAssignment assignment in assignments)
                    {
                        Vector3 slotPos = entitySlot.Positions[assignment.SlotIndex];
                        SpawnPointOfInterestAtSlot((slotPos, assignment.SlotIndex), assignment.EntryId, assignment.Required, group, poiDescriptions, result);
                    }
                }
            }

            PoiGroupDescription GetPointOfInterestGroup(string groupId, LocationStructureSettingsDescription settings)
            {
                foreach (PoiGroupDescription group in structureDescription.PoiGroups)
                {
                    if (group.Id == groupId)
                    {
                        return group;
                    }
                }
                throw new InvalidOperationException($"POI group '{groupId}' was not found");
            }
        }

        // PORTED_RVA: 0x5f7af48
        private static void GenerateStaticPointsOfInterests(EntitySlotDescription entitySlot, IReadOnlyDictionary<string, MajorMinorPointOfInterestDescription> poiDescriptions, List<MajorMinorPointOfInterestModel.Data> result)
        {
            Vector3 firstPos = entitySlot.Positions.First();
            MajorMinorPointOfInterestDescription description = poiDescriptions[entitySlot.Id];
            result.Add(new MajorMinorPointOfInterestModel.Data(description, new Vector3(firstPos.x, 0f, firstPos.z), firstPos.y));
        }

        // PORTED_RVA: 0x5f7b130
        private static void SpawnPointOfInterestAtSlot((Vector3, int) slotInfo, string pointOfInterestId, bool required, PoiGroupDescription group, IReadOnlyDictionary<string, MajorMinorPointOfInterestDescription> poiDescriptions, List<MajorMinorPointOfInterestModel.Data> result)
        {
            (Vector2 offset, float rotOffset) = GetResolvedPointOfInterestOffset(slotInfo.Item2, pointOfInterestId, group);
            Vector3 worldOffset = Quaternion.AngleAxis(slotInfo.Item1.y, Vector3.up) * new Vector3(offset.x, 0f, offset.y);
            Vector3 position = new Vector3(slotInfo.Item1.x + worldOffset.x, 0f, slotInfo.Item1.z + worldOffset.z);
            result.Add(new MajorMinorPointOfInterestModel.Data(poiDescriptions[pointOfInterestId], position, slotInfo.Item1.y + rotOffset));
        }

        // PORTED_RVA: 0x5f7b328
        private static (Vector2, float) GetResolvedPointOfInterestOffset(int slotIndex, string pointOfInterestId, PoiGroupDescription group)
        {
            for (int i = 0; i < group.Entries.Count; i++)
            {
                PoiGroupEntryDescription entry = group.Entries[i];
                if (entry.Id != pointOfInterestId)
                {
                    continue;
                }
                if (entry.OverridenOffsets != null)
                {
                    for (int j = 0; j < entry.OverridenOffsets.Count; j++)
                    {
                        PoiEntryOverridenSlotOffset overrideOffset = entry.OverridenOffsets[j];
                        if (overrideOffset.SlotIndex == slotIndex)
                        {
                            return (overrideOffset.Position, overrideOffset.Rotation);
                        }
                    }
                }
                return (entry.Position, entry.Rotation);
            }
            return (Vector2.zero, 0f);
        }

        // PORTED_RVA: 0x5f79a10
        private void MarkSurface(LocationController locationController, GeneratorController generatorController)
        {
            MarkPointsOfInterest(locationController);
            MarkRoads(locationController, generatorController);
            MarkCrossRoads(locationController, generatorController);
        }

        // PORTED_RVA: 0x5f7a75c
        private static void MarkHeightLevels(LocationController locationController, GeneratorController generatorController, GeneratorParameters parameters)
        {
            if (!(locationController.RoadsController is SurfaceRoadsController surfaceRoads) || !(surfaceRoads.Description is SurfaceRoadsDescription description))
            {
                throw new InvalidCastException();
            }

            IList<HeightLevelDescription> heightLevels = parameters.SettingsDescription.HeightLevels.Values.ToList();
            sbyte[] heightMap = generatorController.HeightMap;
            int defaultSurfaceCode = description.DefaultSurfaceCode;
            int offset = description.SurfaceHeightLevelOffset;
            Vector2Int gridSize = generatorController.HeightMapSize;
            Vector2Int worldSize = Vector2Int.CeilToInt(parameters.Description.LocationSize) * parameters.Description.ChunkSize;

            for (int i = 0; i < heightMap.Length; i++)
            {
                sbyte height = heightMap[i];
                byte bestCode = 0;
                byte currentCode = 0;
                foreach (HeightLevelDescription heightLevel in parameters.SettingsDescription.HeightLevels.Values)
                {
                    if (currentCode > defaultSurfaceCode && offset + heightLevel.Height <= height)
                    {
                        bestCode = currentCode;
                    }
                    currentCode++;
                }

                if (bestCode != 0)
                {
                    surfaceRoads.DrawIndex(GeneratorController.GetPositionFromIndex(i, worldSize, gridSize), bestCode);
                }
            }
        }

        // PORTED_RVA: 0x5f79a4c
        private void MarkPointsOfInterest(LocationController locationController)
        {
            IRoadsController roadsController = locationController.RoadsController;
            foreach (MajorMinorPointOfInterestModel poi in locationController.LocationModel.ActiveMajorMinorPointsOfInterests.Values.Where(p => !string.IsNullOrEmpty(p.Description.SurfaceMaskAddressable)))
            {
                Texture2D texture = _bundleLoader.Get<Texture2D>(poi.Description.SurfaceMaskAddressable);
                if (texture.format == TextureFormat.Alpha8)
                {
                    Vector3 pos = poi.GetPositionForMarkSurface();
                    roadsController.DrawTexture(texture, new Vector2(pos.x, pos.z), poi.RotationQuaternion, poi.Description.SurfaceMaskSize);
                }
            }
        }

        // PORTED_RVA: 0x5f79f70
        private static void MarkRoads(LocationController locationController, GeneratorController generatorController)
        {
            IRoadsController roadsController = locationController.RoadsController;
            foreach (Ribbon ribbon in generatorController.Ribbons)
            {
                if (ribbon == null || ribbon.Length < 2f)
                {
                    continue;
                }
                if ((byte)((int)ribbon.Parameters.RoadType - 1) > 1)
                {
                    continue;
                }

                List<Vector3> points = ribbon.Curve.Points;
                for (int i = 0; i < points.Count - 1; i++)
                {
                    Vector3 p0 = points[i];
                    Vector3 p1 = points[i + 1];
                    Vector3 dir = (p1 - p0).normalized;
                    float dist = Vector3.Distance(p0, p1);
                    for (float d = 0f; d < dist; d += generatorController.RibbonMarkStep)
                    {
                        roadsController.DrawBrush(p0 + dir * d, ribbon.Parameters.Width, 0f, 0, (int)ribbon.Parameters.RoadType, false);
                    }
                }

                roadsController.DrawBrush(points[points.Count - 1], ribbon.Parameters.Width, 0f, 0, (int)ribbon.Parameters.RoadType, false);
            }
        }

        // PORTED_RVA: 0x5f7a4bc
        private void MarkCrossRoads(LocationController locationController, GeneratorController generatorController)
        {
            IRoadsController roadsController = locationController.RoadsController;
            foreach (PlacedCrossroad crossroad in generatorController.PlacedCrossroads)
            {
                if (string.IsNullOrEmpty(crossroad.SurfaceMaskAddresable))
                {
                    continue;
                }
                Texture2D texture = _bundleLoader.Get<Texture2D>(crossroad.SurfaceMaskAddresable);
                if (texture.format == TextureFormat.Alpha8)
                {
                    roadsController.DrawTexture(texture, new Vector2(crossroad.Position.x, crossroad.Position.z), crossroad.Rotation, crossroad.Size);
                }
            }
        }

        // PORTED_RVA: 0x5f7aad4
        private static void SetSeasonMaterialToRoads(LocationController locationController, GeneratorController generatorController)
        {
            string seasonId = locationController.ViewDescription.GroundSettings.CalcGroundSettingsId(locationController.LocationModel.Context.Player, locationController.LocationModel.Context.Arguments);
            foreach (StateMeshMaterialList stateList in generatorController.RoadsMaterialStates)
            {
                MeshRenderer[] renderers = stateList.GetComponentsInChildren<MeshRenderer>();
                for (int i = 0; i < renderers.Length; i++)
                {
                    stateList.AddRenderer(renderers[i]);
                }
                stateList.SetState(seasonId);
            }
        }
    }
}
