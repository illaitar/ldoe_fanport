// PORTED_CLASS: Models.ProceduralLocationGeneratorUtils.ProceduralLocationGeneratorUtils
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using Models.ListDescription;
using Models.LocationGeneratorSeed;
using Models.LocationGeneratorSpacePartition;
using Models.LocationGeneratorSpacePartitionRules;
using Models.LocationGeneratorSpacePartitionSettings;
using Models.LocationGeneratorSpacePartitionZone;
using Models.LocationGeneratorSpacePartitionZones;
using Models.Maths;
using Models.Model.BikesSettingsDescription;
using Models.Model.CharacterDescription;
using Models.Model.ClientLocationDecorationPresetGroup;
using Models.Model.ClientLocationDecorationPresetGroupItem;
using Models.Model.ClientLocationDecorationPresetItem;
using Models.Model.InfectedChest;
using Models.Model.Position;
using Models.Model.ProceduralLocation;
using Models.Model.ProceduralLocationStaticObstacle;
using Models.Model.RadiationBackground;
using Models.Model.SpawnPositionWithBikeDescription;
using Models.NavigationGrid.NavGrid;
using Models.NavigationGridObstacleRules;

namespace Models.ProceduralLocationGeneratorUtils
{
    public class ProceduralLocationGeneratorUtils : IProceduralLocationGeneratorUtils
    {
        // PORTED_RVA: 0x8b037bc
        public ProceduralLocationGeneratorUtils()
        {
        }

        // PORTED_RVA: 0x8afd674
        public ILocationGeneratorSpacePartitionSettings BuildLocationGeneratorSpacePartitionSettings(IProceduralLocationDescription proceduralLocationDescription)
        {
            int layersCount = proceduralLocationDescription.GridScalesCount;
            Vector2D start = new Vector2D(proceduralLocationDescription.StartX, proceduralLocationDescription.StartY);
            Vector2D size = proceduralLocationDescription.Size;
            Vector2D border = new Vector2D(proceduralLocationDescription.LeaveBorderSize, proceduralLocationDescription.LeaveBorderSize);
            return new LocationGeneratorSpacePartitionSettings.LocationGeneratorSpacePartitionSettings(layersCount, start + border, size - border * 2f);
        }

        // PORTED_RVA: 0x8afd9fc
        public ILocationGeneratorSpacePartitionRules BuildLocationGeneratorSpacePartitionRules(ILocationGeneratorSpacePartitionSettings settings)
        {
            return new LocationGeneratorSpacePartitionRules.LocationGeneratorSpacePartitionRules(settings.LayersCount, settings.Start, settings.Size);
        }

        // PORTED_RVA: 0x8afdbc0
        public IList<IList<IList<int>>> GenerateZoneCells(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSpacePartitionSettings settings, ILocationGeneratorSpacePartitionRules rules)
        {
            List<AARect2D> zoneAreas = new List<AARect2D>
            {
                new AARect2D(settings.Start, settings.Start + settings.Size)
            };

            IList<IList<IList<int>>> result = new List<IList<IList<int>>>
            {
                new List<IList<int>>()
            };

            int layersCount = settings.LayersCount;
            foreach (IList<IList<int>> zone in result)
            {
                for (int i = 0; i < layersCount; i++)
                {
                    zone.Add(new List<int>());
                }
            }

            rules.SpacePartitionTreeIterating(
                (cellId, layerIndex, start, size) => true,
                (cellId, layerIndex, start, size) =>
                {
                    for (int i = 0; i < zoneAreas.Count; i++)
                    {
                        if (IsCellInsideArea(start, size, zoneAreas[i]))
                        {
                            result[i][layerIndex].Add(cellId);
                        }
                    }
                });

            return result;
        }

        // PORTED_RVA: 0x8afe4fc
        public ILocationGeneratorSpacePartitionZones BuildLocationGeneratorSpaceParititionZones(IList<IList<IList<int>>> zonesCells)
        {
            List<ILocationGeneratorSpacePartitionZone> zones = new List<ILocationGeneratorSpacePartitionZone>();
            foreach (IList<IList<int>> zoneCells in zonesCells)
            {
                zones.Add(new LocationGeneratorSpacePartitionZone.LocationGeneratorSpacePartitionZone(zoneCells));
            }
            return new LocationGeneratorSpacePartitionZones.LocationGeneratorSpacePartitionZones(zones);
        }

        // PORTED_RVA: 0x8afe8b8
        public ILocationGeneratorSpacePartition BuildLocationGeneratorSpacePartition(ILocationGeneratorSpacePartitionZones zones, ILocationGeneratorSpacePartitionRules rules)
        {
            return new LocationGeneratorSpacePartition.LocationGeneratorSpacePartition(zones, rules);
        }

        // PORTED_RVA: 0x8afe924
        public AARect2D GeneratePlayersBottomSpawnArea(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, ILocationGeneratorSpacePartition spacePartition)
        {
            AARect2D freeArea = GeneratePlayersBottomSpawnFreeArea(proceduralLocationDescription, seed, spacePartition, 0f);
            Vector2D offset = new Vector2D(proceduralLocationDescription.PlayerSpawnPointSizeOffset, proceduralLocationDescription.PlayerSpawnPointFrontierOffset);
            Vector2D dispersion = new Vector2D(proceduralLocationDescription.PlayerSpawnPointSizeDispersion, proceduralLocationDescription.PlayerSpawnPointFrontierDispersion);
            return GeneratePlayersSideSpawnArea(freeArea, offset, dispersion);
        }

        // PORTED_RVA: 0x8afeea0
        public AARect2D GeneratePlayersTopSpawnArea(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, ILocationGeneratorSpacePartition spacePartition)
        {
            AARect2D freeArea = GeneratePlayersTopSpawnFreeArea(proceduralLocationDescription, seed, spacePartition, 0f);
            Vector2D offset = new Vector2D(-proceduralLocationDescription.PlayerSpawnPointSizeOffset, -proceduralLocationDescription.PlayerSpawnPointFrontierOffset);
            Vector2D dispersion = new Vector2D(proceduralLocationDescription.PlayerSpawnPointSizeDispersion, proceduralLocationDescription.PlayerSpawnPointFrontierDispersion);
            return GeneratePlayersSideSpawnArea(freeArea, offset, dispersion);
        }

        // PORTED_RVA: 0x8aff304
        public AARect2D GeneratePlayersLeftSpawnArea(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, ILocationGeneratorSpacePartition spacePartition)
        {
            AARect2D freeArea = GeneratePlayersLeftSpawnFreeArea(proceduralLocationDescription, seed, spacePartition, 0f);
            Vector2D offset = new Vector2D(proceduralLocationDescription.PlayerSpawnPointFrontierOffset, -proceduralLocationDescription.PlayerSpawnPointSizeOffset);
            Vector2D dispersion = new Vector2D(proceduralLocationDescription.PlayerSpawnPointFrontierDispersion, proceduralLocationDescription.PlayerSpawnPointSizeDispersion);
            return GeneratePlayersSideSpawnArea(freeArea, offset, dispersion);
        }

        // PORTED_RVA: 0x8aff748
        public AARect2D GeneratePlayersRightSpawnArea(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, ILocationGeneratorSpacePartition spacePartition)
        {
            AARect2D freeArea = GeneratePlayersRightSpawnFreeArea(proceduralLocationDescription, seed, spacePartition, 0f);
            Vector2D offset = new Vector2D(-proceduralLocationDescription.PlayerSpawnPointFrontierOffset, proceduralLocationDescription.PlayerSpawnPointSizeOffset);
            Vector2D dispersion = new Vector2D(proceduralLocationDescription.PlayerSpawnPointFrontierDispersion, proceduralLocationDescription.PlayerSpawnPointSizeDispersion);
            return GeneratePlayersSideSpawnArea(freeArea, offset, dispersion);
        }

        // PORTED_RVA: 0x8affbb4
        public void GeneratePlayersBottomSpawnPositionsWithBike(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, ILocationGeneratorSpacePartition spacePartition, SpawnPositionWithBikeGeneratedHandler callback)
        {
            IBikesSettingsDescription bikesSettings = proceduralLocationDescription.BikesSettings;
            Vector2D requiredFreeSpaceSize = bikesSettings.ProceduralLocationBikeRequiredFreeSpaceSize;
            Vector2D playerOffset = bikesSettings.ProceduralLocationPlayerOffsetInFreeSpace;
            int requiredPointsPerSide = bikesSettings.ProceduralLocationBikeSpawnPointsPerSide;
            IPositionDescription bikePosFromPlayer = bikesSettings.ProceduralLocationBikePositionFromPlayer;
            Vector2D bikeOffset = bikePosFromPlayer.Position;
            float bikeRotation = bikePosFromPlayer.Rotation;

            AARect2D freeArea = GeneratePlayersBottomSpawnFreeArea(proceduralLocationDescription, seed, spacePartition, requiredFreeSpaceSize.y);
            GeneratePlayersSpawnPositionsWithBike(
                requiredFreeSpaceSize.x,
                requiredPointsPerSide,
                freeArea.Width,
                bikeRotation + 0f,
                pointsSize => new Vector2D(freeArea.Center.x - pointsSize * 0.5f + playerOffset.x, freeArea.LeftBottom.y + playerOffset.y),
                playerPosition => new Vector2D(playerPosition.x + bikeOffset.x, playerPosition.y + bikeOffset.y),
                shift => new Vector2D(shift, 0f),
                callback);
        }

        // PORTED_RVA: 0x8b00348
        public void GeneratePlayersTopSpawnPositionsWithBike(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, ILocationGeneratorSpacePartition spacePartition, SpawnPositionWithBikeGeneratedHandler callback)
        {
            IBikesSettingsDescription bikesSettings = proceduralLocationDescription.BikesSettings;
            Vector2D requiredFreeSpaceSize = bikesSettings.ProceduralLocationBikeRequiredFreeSpaceSize;
            Vector2D playerOffset = bikesSettings.ProceduralLocationPlayerOffsetInFreeSpace;
            int requiredPointsPerSide = bikesSettings.ProceduralLocationBikeSpawnPointsPerSide;
            IPositionDescription bikePosFromPlayer = bikesSettings.ProceduralLocationBikePositionFromPlayer;
            Vector2D bikeOffset = bikePosFromPlayer.Position;
            float bikeRotation = bikePosFromPlayer.Rotation;

            AARect2D freeArea = GeneratePlayersTopSpawnFreeArea(proceduralLocationDescription, seed, spacePartition, requiredFreeSpaceSize.y);
            GeneratePlayersSpawnPositionsWithBike(
                requiredFreeSpaceSize.x,
                requiredPointsPerSide,
                freeArea.Width,
                bikeRotation + 180f,
                pointsSize => new Vector2D(freeArea.Center.x + pointsSize * 0.5f - playerOffset.x, freeArea.RightTop.y - playerOffset.y),
                playerPosition => new Vector2D(playerPosition.x - bikeOffset.x, playerPosition.y - bikeOffset.y),
                shift => new Vector2D(-shift, 0f),
                callback);
        }

        // PORTED_RVA: 0x8b00854
        public void GeneratePlayersLeftSpawnPositionsWithBike(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, ILocationGeneratorSpacePartition spacePartition, SpawnPositionWithBikeGeneratedHandler callback)
        {
            IBikesSettingsDescription bikesSettings = proceduralLocationDescription.BikesSettings;
            Vector2D requiredFreeSpaceSize = bikesSettings.ProceduralLocationBikeRequiredFreeSpaceSize;
            Vector2D playerOffset = bikesSettings.ProceduralLocationPlayerOffsetInFreeSpace;
            int requiredPointsPerSide = bikesSettings.ProceduralLocationBikeSpawnPointsPerSide;
            IPositionDescription bikePosFromPlayer = bikesSettings.ProceduralLocationBikePositionFromPlayer;
            Vector2D bikeOffset = bikePosFromPlayer.Position;
            float bikeRotation = bikePosFromPlayer.Rotation;

            AARect2D freeArea = GeneratePlayersLeftSpawnFreeArea(proceduralLocationDescription, seed, spacePartition, requiredFreeSpaceSize.y);
            GeneratePlayersSpawnPositionsWithBike(
                requiredFreeSpaceSize.x,
                requiredPointsPerSide,
                freeArea.Height,
                bikeRotation + 90f,
                pointsSize => new Vector2D(freeArea.LeftBottom.x + playerOffset.y, freeArea.Center.y + pointsSize * 0.5f - playerOffset.x),
                playerPosition => new Vector2D(playerPosition.x + bikeOffset.y, playerPosition.y - bikeOffset.x),
                shift => new Vector2D(0f, -shift),
                callback);
        }

        // PORTED_RVA: 0x8b00d60
        public void GeneratePlayersRightSpawnPositionsWithBike(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, ILocationGeneratorSpacePartition spacePartition, SpawnPositionWithBikeGeneratedHandler callback)
        {
            IBikesSettingsDescription bikesSettings = proceduralLocationDescription.BikesSettings;
            Vector2D requiredFreeSpaceSize = bikesSettings.ProceduralLocationBikeRequiredFreeSpaceSize;
            Vector2D playerOffset = bikesSettings.ProceduralLocationPlayerOffsetInFreeSpace;
            int requiredPointsPerSide = bikesSettings.ProceduralLocationBikeSpawnPointsPerSide;
            IPositionDescription bikePosFromPlayer = bikesSettings.ProceduralLocationBikePositionFromPlayer;
            Vector2D bikeOffset = bikePosFromPlayer.Position;
            float bikeRotation = bikePosFromPlayer.Rotation;

            AARect2D freeArea = GeneratePlayersRightSpawnFreeArea(proceduralLocationDescription, seed, spacePartition, requiredFreeSpaceSize.y);
            GeneratePlayersSpawnPositionsWithBike(
                requiredFreeSpaceSize.x,
                requiredPointsPerSide,
                freeArea.Height,
                bikeRotation + 270f,
                pointsSize => new Vector2D(freeArea.RightTop.x - playerOffset.y, freeArea.Center.y - pointsSize * 0.5f + playerOffset.x),
                playerPosition => new Vector2D(playerPosition.x - bikeOffset.y, playerPosition.y + bikeOffset.x),
                shift => new Vector2D(0f, shift),
                callback);
        }

        // PORTED_RVA: 0x8b000bc
        private void GeneratePlayersSpawnPositionsWithBike(float pointRequiredSize, int requiredPointsPerSide, float availableSize, float bikeRotation, Func<float, Vector2D> calculateStartPlayerPosition, Func<Vector2D, Vector2D> calculateStartBikePosition, Func<float, Vector2D> calculateShift, SpawnPositionWithBikeGeneratedHandler callback)
        {
            float pointsSize = requiredPointsPerSide * pointRequiredSize;
            if (pointsSize > availableSize)
            {
                requiredPointsPerSide = Math.Max(0, requiredPointsPerSide - (int)(Math.Ceiling(pointsSize - availableSize) / pointRequiredSize));
                pointsSize = requiredPointsPerSide * pointRequiredSize;
            }

            Vector2D playerPosition = calculateStartPlayerPosition(pointsSize);
            Vector2D bikePosition = calculateStartBikePosition(playerPosition);
            Vector2D shift = calculateShift(pointRequiredSize);

            for (int i = 0; i < requiredPointsPerSide; i++)
            {
                PositionDescription playerPosDesc = new PositionDescription(playerPosition, 0f);
                PositionDescription bikePosDesc = new PositionDescription(bikePosition, bikeRotation);
                SpawnPositionWithBikeDescription desc = new SpawnPositionWithBikeDescription(string.Empty, playerPosDesc, bikePosDesc);
                callback(desc);
                playerPosition += shift;
                bikePosition += shift;
            }
        }

        // PORTED_RVA: 0x8afebb0
        private AARect2D GeneratePlayersBottomSpawnFreeArea(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, ILocationGeneratorSpacePartition spacePartition, float requiredFrontierSize)
        {
            return GeneratePlayersSideSpawnFreeArea(
                proceduralLocationDescription,
                seed,
                spacePartition,
                proceduralLocationDescription.Size.x,
                requiredFrontierSize,
                (leaveBorderSize, frontierSize, spawnAreaPosition, startX, startY, playerSpawnSize) =>
                {
                    Vector2D min = new Vector2D(leaveBorderSize + startX + frontierSize + spawnAreaPosition, leaveBorderSize + startY);
                    Vector2D max = new Vector2D(min.x + playerSpawnSize, min.y + frontierSize);
                    return new AARect2D(min, max);
                });
        }

        // PORTED_RVA: 0x8aff12c
        private AARect2D GeneratePlayersTopSpawnFreeArea(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, ILocationGeneratorSpacePartition spacePartition, float requiredFrontierSize)
        {
            float sizeX = proceduralLocationDescription.Size.x;
            float sizeY = proceduralLocationDescription.Size.y;
            return GeneratePlayersSideSpawnFreeArea(
                proceduralLocationDescription,
                seed,
                spacePartition,
                sizeX,
                requiredFrontierSize,
                (leaveBorderSize, frontierSize, spawnAreaPosition, startX, startY, playerSpawnSize) =>
                {
                    Vector2D min = new Vector2D(leaveBorderSize + startX + frontierSize + spawnAreaPosition, sizeY + startY - leaveBorderSize - frontierSize);
                    Vector2D max = new Vector2D(min.x + playerSpawnSize, min.y + frontierSize);
                    return new AARect2D(min, max);
                });
        }

        // PORTED_RVA: 0x8aff590
        private AARect2D GeneratePlayersLeftSpawnFreeArea(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, ILocationGeneratorSpacePartition spacePartition, float requiredFrontierSize)
        {
            return GeneratePlayersSideSpawnFreeArea(
                proceduralLocationDescription,
                seed,
                spacePartition,
                proceduralLocationDescription.Size.y,
                requiredFrontierSize,
                (leaveBorderSize, frontierSize, spawnAreaPosition, startX, startY, playerSpawnSize) =>
                {
                    Vector2D min = new Vector2D(leaveBorderSize + startX, leaveBorderSize + startY + frontierSize + spawnAreaPosition);
                    Vector2D max = new Vector2D(min.x + frontierSize, min.y + playerSpawnSize);
                    return new AARect2D(min, max);
                });
        }

        // PORTED_RVA: 0x8aff9d4
        private AARect2D GeneratePlayersRightSpawnFreeArea(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, ILocationGeneratorSpacePartition spacePartition, float requiredFrontierSize)
        {
            float sizeX = proceduralLocationDescription.Size.x;
            float sizeY = proceduralLocationDescription.Size.y;
            return GeneratePlayersSideSpawnFreeArea(
                proceduralLocationDescription,
                seed,
                spacePartition,
                sizeY,
                requiredFrontierSize,
                (leaveBorderSize, frontierSize, spawnAreaPosition, startX, startY, playerSpawnSize) =>
                {
                    Vector2D min = new Vector2D(sizeX + startX - leaveBorderSize - frontierSize, leaveBorderSize + startY + frontierSize + spawnAreaPosition);
                    Vector2D max = new Vector2D(min.x + frontierSize, min.y + playerSpawnSize);
                    return new AARect2D(min, max);
                });
        }

        // PORTED_RVA: 0x8b0126c
        private AARect2D GeneratePlayersSideSpawnFreeArea(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, ILocationGeneratorSpacePartition spacePartition, float sideLength, float requiredFrontierSize, Func<float, float, float, float, float, float, AARect2D> spawnFreeAreaBuilder)
        {
            float leaveBorderSize = proceduralLocationDescription.LeaveBorderSize;
            float frontierSize = Math.Max(proceduralLocationDescription.FrontierSize, requiredFrontierSize);
            float playerSpawnSize = proceduralLocationDescription.PlayerSpawnSize;
            float startX = proceduralLocationDescription.StartX;
            float startY = proceduralLocationDescription.StartY;
            float spawnAreaPosition = (sideLength - (leaveBorderSize + frontierSize + leaveBorderSize + frontierSize) - playerSpawnSize) * RandomGetNextFloat(proceduralLocationDescription, seed);
            AARect2D area = spawnFreeAreaBuilder(leaveBorderSize, frontierSize, spawnAreaPosition, startX, startY, playerSpawnSize);
            spacePartition.OccupyArea(area.Center, area.Size);
            return area;
        }

        // PORTED_RVA: 0x8afed68
        private AARect2D GeneratePlayersSideSpawnArea(AARect2D spawnFreeArea, Vector2D offset, Vector2D dispersion)
        {
            Vector2D center = spawnFreeArea.Center + offset;
            Vector2D min = MathsUtils.ClampPoint(center - dispersion, spawnFreeArea.LeftBottom.x, spawnFreeArea.RightTop.x, spawnFreeArea.LeftBottom.y, spawnFreeArea.RightTop.y);
            Vector2D max = MathsUtils.ClampPoint(center + dispersion, spawnFreeArea.LeftBottom.x, spawnFreeArea.RightTop.x, spawnFreeArea.LeftBottom.y, spawnFreeArea.RightTop.y);
            return new AARect2D(min, max);
        }

        // PORTED_RVA: 0x8b01628
        public void GenerateDecoration(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, ILocationGeneratorSpacePartition spacePartition, IClientLocationDecorationPresetGroupDescription presetGroup, DecorationPresetGeneratedHandler callback = null)
        {
            IClientLocationDecorationPresetGroupItemDescription item = GenerateDecorationPreset(presetGroup, proceduralLocationDescription, seed);
            if (item == null)
            {
                return;
            }
            Vector2D position = item.Position;
            foreach (IClientLocationDecorationPresetItemDescription presetItem in item.DecorationPreset.Items)
            {
                spacePartition.OccupyArea(position + presetItem.Offset, presetItem.Decoration.Size);
            }
            callback?.Invoke(item);
        }

        // PORTED_RVA: 0x8b01cd4
        private IClientLocationDecorationPresetGroupItemDescription GenerateDecorationPreset(IClientLocationDecorationPresetGroupDescription presetGroup, IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed)
        {
            float totalWeight = GetDecorationPresetTotalWeight(presetGroup);
            float randomWeight = totalWeight * RandomGetNextFloat(proceduralLocationDescription, seed);
            return GetRandomWeightDecorationPreset(presetGroup.Items, randomWeight);
        }

        // PORTED_RVA: 0x8b01db8
        private float GetDecorationPresetTotalWeight(IClientLocationDecorationPresetGroupDescription presetGroup)
        {
            float totalWeight = 0f;
            foreach (IClientLocationDecorationPresetGroupItemDescription item in presetGroup.Items)
            {
                totalWeight += item.Weight;
            }
            return totalWeight;
        }

        // PORTED_RVA: 0x8b0215c
        private IClientLocationDecorationPresetGroupItemDescription GetRandomWeightDecorationPreset(IEnumerable<IClientLocationDecorationPresetGroupItemDescription> presetGroupItems, float randomWeight)
        {
            float sum = 0f;
            IClientLocationDecorationPresetGroupItemDescription result = null;
            foreach (IClientLocationDecorationPresetGroupItemDescription item in presetGroupItems)
            {
                result = item;
                sum += item.Weight;
                if (sum >= randomWeight)
                {
                    break;
                }
            }
            return result;
        }

        // PORTED_RVA: 0x8b024a8
        public void GenerateStaticObstacle(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, ILocationGeneratorSpacePartition spacePartition, INavGrid navGrid, INavigationGridObstacleRules navGridRules, Framework.Legacy.Core.Collection.IReadOnlyCollection<IProceduralLocationStaticObstacleDescription> staticObstacles, IList<Tuple<IRadiationBackgroundDescription, Vector2D>> radiationBackgroundPoints, StaticObstacleGeneratedHandler callback = null)
        {
            IProceduralLocationStaticObstacleDescription obstacle = GetStaticObstacle(proceduralLocationDescription, seed, staticObstacles);
            if (obstacle == null)
            {
                return;
            }
            Vector2D boundingBoxSize = obstacle.BoundingBoxSize;
            double randomNext = RandomGetNext(proceduralLocationDescription, seed);
            if (!spacePartition.FindArea(0, boundingBoxSize, randomNext, out AARect2D area))
            {
                return;
            }
            Vector2D position = GetRandomPositionInsideArea(proceduralLocationDescription, seed, area, boundingBoxSize);
            position = GetAlignedToNavGridPosition(position, navGrid);
            spacePartition.OccupyArea(position, boundingBoxSize);
            if (obstacle.RadiationBackground != null)
            {
                radiationBackgroundPoints.Add(new Tuple<IRadiationBackgroundDescription, Vector2D>(obstacle.RadiationBackground, position));
            }
            callback?.Invoke(obstacle, position);
        }

        // PORTED_RVA: 0x8b02898
        private IProceduralLocationStaticObstacleDescription GetStaticObstacle(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, Framework.Legacy.Core.Collection.IReadOnlyCollection<IProceduralLocationStaticObstacleDescription> staticObstacles)
        {
            int count = staticObstacles.Count;
            if (count <= 0)
            {
                return null;
            }
            int index = (int)(RandomGetNext(proceduralLocationDescription, seed) * count);
            return staticObstacles[index];
        }

        // PORTED_RVA: 0x8b02efc
        public void GenerateInfectedChestPosition(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, ILocationGeneratorSpacePartition spacePartition, INavGrid navGrid, IInfectedChestDescription infectedChest, InfectedChestGeneratedHandler callback = null)
        {
            Vector2D size = new Vector2D(infectedChest.MaxRadius, infectedChest.MaxRadius) * 2f;
            double randomNext = RandomGetNext(proceduralLocationDescription, seed);
            if (!spacePartition.FindArea(0, size, randomNext, out AARect2D area))
            {
                return;
            }
            Vector2D position = GetRandomPositionInsideArea(proceduralLocationDescription, seed, area, size);
            position = GetAlignedToNavGridPosition(position, navGrid);
            spacePartition.OccupyArea(position, size);
            callback?.Invoke(infectedChest, position);
        }

        // PORTED_RVA: 0x8b031f4
        public void GenerateCharacterPosition(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, ILocationGeneratorSpacePartition spacePartition, INavGrid navGrid, ICharacterDescription character, IListDescription<float> rotations, CharacterGeneratedHandler callback = null)
        {
            Vector2D boundingBoxSize = character.BoundingBoxSize;
            double randomNext = RandomGetNext(proceduralLocationDescription, seed);
            if (!spacePartition.FindArea(0, boundingBoxSize, randomNext, out AARect2D area))
            {
                return;
            }
            Vector2D position = GetRandomPositionInsideArea(proceduralLocationDescription, seed, area, boundingBoxSize);
            position = GetAlignedToNavGridPosition(position, navGrid);
            float rotation = GenerateRotation(proceduralLocationDescription, seed, rotations);
            spacePartition.OccupyArea(position, boundingBoxSize);
            PositionDescription posDesc = new PositionDescription(position, rotation);
            callback?.Invoke(character, posDesc);
        }

        // PORTED_RVA: 0x8b03498
        private float GenerateRotation(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, IListDescription<float> rotations)
        {
            if (rotations.Count == 0)
            {
                return GetRandomRotation(proceduralLocationDescription, seed);
            }
            return GetRandomRotationFromList(proceduralLocationDescription, seed, rotations);
        }

        // PORTED_RVA: 0x8b02b84
        public Vector2D GetRandomPositionInsideArea(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, AARect2D area, Vector2D size)
        {
            float rx = RandomGetNextFloat(proceduralLocationDescription, seed);
            float ry = RandomGetNextFloat(proceduralLocationDescription, seed);
            return area.LeftBottom + (area.Size - size) * new Vector2D(rx, ry) + size / 2f;
        }

        // PORTED_RVA: 0x8b02cd4
        private Vector2D GetAlignedToNavGridPosition(Vector2D position, INavGrid navGrid)
        {
            navGrid.GetCellIndexesByPosition(position.x, position.y, out int x, out int y);
            float cellSize = navGrid.CellSize;
            float startX = navGrid.StartX;
            float startY = navGrid.StartY;
            return new Vector2D(startX + cellSize * (x + 0.5f), startY + cellSize * (y + 0.5f));
        }

        // PORTED_RVA: 0x8b036d0
        private float GetRandomRotation(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed)
        {
            return RandomGetNextFloat(proceduralLocationDescription, seed) * 360f - 180f;
        }

        // PORTED_RVA: 0x8b03588
        private float GetRandomRotationFromList(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed, IListDescription<float> rotations)
        {
            float random = RandomGetNextFloat(proceduralLocationDescription, seed);
            return rotations[(int)(random * rotations.Count)];
        }

        // PORTED_RVA: 0x8b029f0
        private double RandomGetNext(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed)
        {
            return proceduralLocationDescription.Random.GetNext(seed.Generate());
        }

        // PORTED_RVA: 0x8b01614
        private float RandomGetNextFloat(IProceduralLocationDescription proceduralLocationDescription, ILocationGeneratorSeed seed)
        {
            return (float)RandomGetNext(proceduralLocationDescription, seed);
        }

        // PORTED_RVA: 0x8b036fc
        private bool IsCellInsideArea(Vector2D cellStart, Vector2D cellSize, AARect2D area)
        {
            Vector2D cellEnd = cellStart + cellSize;
            return cellStart.x >= area.LeftBottom.x && cellEnd.x <= area.RightTop.x && cellStart.y >= area.LeftBottom.y && cellEnd.y <= area.RightTop.y;
        }
    }
}
