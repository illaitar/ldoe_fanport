// PORTED_CLASS: LdoeClient.Models.Battle.SyncLocationModel.ProceduralSyncLocationModel
using System;
using System.Collections.Generic;
using Models.ListDescription;
using Models.LocationGeneratorSeed;
using Models.LocationGeneratorSpacePartition;
using Models.LocationGeneratorSpacePartitionRules;
using Models.LocationGeneratorSpacePartitionSettings;
using Models.LocationGeneratorSpacePartitionZones;
using Models.Maths;
using Models.Model.BuilderSettings;
using Models.Model.CharacterDescription;
using Models.Model.ClientLocationDecorationPresetGroup;
using Models.Model.ClientLocationDecorationPresetGroupItem;
using Models.Model.DescriptionCounter;
using Models.Model.HidingZoneDescription;
using Models.Model.InfectedChest;
using Models.Model.NavigationDescription;
using Models.Model.Position;
using Models.Model.ProceduralLocation;
using Models.Model.ProceduralLocationCharacterDescription;
using Models.Model.ProceduralLocationStaticObstacle;
using Models.Model.RadiationBackground;
using Models.Model.SpawnerDescription;
using Models.Model.SpawnPositionWithBikeDescription;
using Models.NavigationGrid.NavGrid;
using Models.NavigationGrid.NavGridColorsData;
using Models.NavigationGridObstacleRules;
using Models.ProceduralLocationGeneratorUtils;

namespace LdoeClient.Models.Battle.SyncLocationModel
{
    public class ProceduralSyncLocationModel : BaseSyncLocationModel
    {
        private readonly IProceduralLocationDescription _proceduralLocationDescription;
        private readonly uint _proceduralSeed;
        private readonly long _entitiesIndex;
        private readonly bool _isBikeSpawnPoints;
        private ILocationGeneratorSpacePartitionSettings _settings;
        private IList<IList<IList<int>>> _zonesList;
        private ILocationGeneratorSpacePartitionZones _zones;
        private ILocationGeneratorSpacePartition _spacePartition;
        private ILocationGeneratorSeed _seed;
        private long _index;
        private readonly IProceduralLocationGeneratorUtils _generatorUtils = new ProceduralLocationGeneratorUtils();
        private readonly INavigationGridObstacleRules _navGridRules = new NavigationGridObstacleRules();
        private readonly IList<AARect2D> _playersSpawnPositions = new List<AARect2D>();
        private readonly IList<ISpawnPositionWithBikeDescription> _playersSpawnPositionsWithBike = new List<ISpawnPositionWithBikeDescription>();
        private readonly IList<IClientLocationDecorationPresetGroupItemDescription> _decorations = new List<IClientLocationDecorationPresetGroupItemDescription>();
        private readonly IList<Tuple<IProceduralLocationStaticObstacleDescription, Vector2D>> _largeStaticObstacles = new List<Tuple<IProceduralLocationStaticObstacleDescription, Vector2D>>();
        private readonly IList<Tuple<IProceduralLocationStaticObstacleDescription, Vector2D>> _mediumStaticObstacles = new List<Tuple<IProceduralLocationStaticObstacleDescription, Vector2D>>();
        private readonly IList<Tuple<IProceduralLocationStaticObstacleDescription, Vector2D>> _smallStaticObstacles = new List<Tuple<IProceduralLocationStaticObstacleDescription, Vector2D>>();
        private readonly IList<Tuple<IInfectedChestDescription, Vector2D>> _infectedChests = new List<Tuple<IInfectedChestDescription, Vector2D>>();
        private readonly IList<Tuple<ICharacterDescription, IPositionDescription>> _zoneACharacters = new List<Tuple<ICharacterDescription, IPositionDescription>>();
        private readonly IList<Tuple<ICharacterDescription, IPositionDescription>> _zoneBCharacters = new List<Tuple<ICharacterDescription, IPositionDescription>>();
        private readonly IList<Tuple<ICharacterDescription, IPositionDescription>> _characters = new List<Tuple<ICharacterDescription, IPositionDescription>>();
        private readonly IList<Tuple<ISpawnerDescription, IList<IPositionDescription>>> _spawners = new List<Tuple<ISpawnerDescription, IList<IPositionDescription>>>();
        private readonly IList<Tuple<IRadiationBackgroundDescription, Vector2D>> _radiationBackgroundPoints = new List<Tuple<IRadiationBackgroundDescription, Vector2D>>();
        private readonly IList<long> _zoneACharactersIndexes = new List<long>();
        private readonly IList<long> _zoneBCharactersIndexes = new List<long>();
        private readonly IList<long> _charactersIndexes = new List<long>();
        private readonly IList<Tuple<string, Vector2D>> _clientDecorations = new List<Tuple<string, Vector2D>>();

        // PORTED_RVA: 0x8a1bea8
        public override Int2 GridSize => _proceduralLocationDescription.GridSize;

        // PORTED_RVA: 0x8a1bf48
        public override float CellSize => _proceduralLocationDescription.CellSize;

        // PORTED_RVA: 0x8a1bfec
        public override INavigationDescription Navigation => _proceduralLocationDescription.Navigation;

        // PORTED_RVA: 0x8a1c090
        public override float LeaveBorderSize => _proceduralLocationDescription.LeaveBorderSize;

        // PORTED_RVA: 0x8a1c134
        public override Vector2D Size => _proceduralLocationDescription.Size;

        // PORTED_RVA: 0x8a1c1d8
        public override bool IsBuilderAvailable => false;

        // PORTED_RVA: 0x8a1c1e0
        public override IBuilderSettingsDescription BuilderSettings => null;

        // PORTED_RVA: 0x8a1c1e8
        public override IHidingZoneDescription HidingZone => null;

        // PORTED_RVA: 0x8a1f8d0
        public Vector2D GeneratorGridStart => _settings.Start;

        // PORTED_RVA: 0x8a1f974
        public Vector2D GeneratorGridSize => _settings.Size;

        // PORTED_RVA: 0x8a1fa18
        public int ScalesCount => _proceduralLocationDescription.GridScalesCount;

        // PORTED_RVA: 0x8a1fabc
        public IList<AARect2D> PlayersSpawnPositions => _playersSpawnPositions;

        // PORTED_RVA: 0x8a1fac4
        public IList<IClientLocationDecorationPresetGroupItemDescription> Decorations => _decorations;

        // PORTED_RVA: 0x8a1facc
        public IList<Tuple<IProceduralLocationStaticObstacleDescription, Vector2D>> LargeStaticObstacles => _largeStaticObstacles;

        // PORTED_RVA: 0x8a1fad4
        public IList<Tuple<IProceduralLocationStaticObstacleDescription, Vector2D>> MediumStaticObstacles => _mediumStaticObstacles;

        // PORTED_RVA: 0x8a1fadc
        public IList<Tuple<IProceduralLocationStaticObstacleDescription, Vector2D>> SmallStaticObstacles => _smallStaticObstacles;

        // PORTED_RVA: 0x8a1fae4
        public IList<Tuple<IInfectedChestDescription, Vector2D>> InfectedChests => _infectedChests;

        // PORTED_RVA: 0x8a1faec
        public IList<Tuple<ICharacterDescription, IPositionDescription>> ZoneACharacters => _zoneACharacters;

        // PORTED_RVA: 0x8a1faf4
        public IList<Tuple<ICharacterDescription, IPositionDescription>> ZoneBCharacters => _zoneBCharacters;

        // PORTED_RVA: 0x8a1fafc
        public IList<Tuple<ICharacterDescription, IPositionDescription>> Characters => _characters;

        // PORTED_RVA: 0x8a1fb04
        public IList<Tuple<ISpawnerDescription, IList<IPositionDescription>>> Spawners => _spawners;

        // PORTED_RVA: 0x8a1fb0c
        public IList<long> ZoneACharactersIndexes => _zoneACharactersIndexes;

        // PORTED_RVA: 0x8a1fb14
        public IList<long> ZoneBCharactersIndexes => _zoneBCharactersIndexes;

        // PORTED_RVA: 0x8a1fb1c
        public IList<Tuple<string, Vector2D>> ClientDecorations => _clientDecorations;

        // PORTED_RVA: 0x8a1ff14
        public override string Id => _proceduralLocationDescription.Id;

        // PORTED_RVA: 0x8a02f70
        public ProceduralSyncLocationModel(IProceduralLocationDescription proceduralLocationDescription, uint proceduralSeed, long entitiesIndex)
        {
            _proceduralLocationDescription = proceduralLocationDescription;
            _proceduralSeed = proceduralSeed;
            _entitiesIndex = entitiesIndex;
            _isBikeSpawnPoints = proceduralLocationDescription.UseBikesSpawnPositions;
        }

        // PORTED_RVA: 0x8a1c1f0
        public override void Initialize(INavGrid navGrid)
        {
            InitializeSeed();
            InitializeSpacePartition();
            InitializeSpawnPoints();
            InitializeDecorations();
            InitializeLargeStaticObstacles(navGrid);
            GenerateInfectedChestsPositions(navGrid);
            GenerateZoneCharactersPositions(navGrid);
            GenerateCharactersPositions(navGrid);
            GenerateSpawnersPositions(navGrid);
            InitializeMediumSmallStaticObstacles(navGrid);
            InitializeEntitiesIndex();
            GenerateZoneCharactersIndexes();
            GenerateCharactersIndexes();
        }

        // PORTED_RVA: 0x8a1c284
        private void InitializeSeed()
        {
            _seed = new LocationGeneratorSeed();
            _seed.SetProceduralSeed(_proceduralSeed);
        }

        // PORTED_RVA: 0x8a1c368
        private void InitializeSpacePartition()
        {
            _settings = _generatorUtils.BuildLocationGeneratorSpacePartitionSettings(_proceduralLocationDescription);
            ILocationGeneratorSpacePartitionRules rules = _generatorUtils.BuildLocationGeneratorSpacePartitionRules(_settings);
            _zonesList = _generatorUtils.GenerateZoneCells(_proceduralLocationDescription, _settings, rules);
            _zones = _generatorUtils.BuildLocationGeneratorSpaceParititionZones(_zonesList);
            _spacePartition = new LocationGeneratorSpacePartition(_zones, rules);
        }

        // PORTED_RVA: 0x8a1c5f4
        private void InitializeSpawnPoints()
        {
            if (_isBikeSpawnPoints)
            {
                InitializeBikeSpawnPoints();
            }
            else
            {
                InitializeDefaultSpawnPoints();
            }
        }

        // PORTED_RVA: 0x8a1e284
        private void InitializeDefaultSpawnPoints()
        {
            InitializeDefaultSpawnPoint(_proceduralLocationDescription.PlayerSpawnPointLeft, _generatorUtils.GeneratePlayersLeftSpawnArea);
            InitializeDefaultSpawnPoint(_proceduralLocationDescription.PlayerSpawnPointRight, _generatorUtils.GeneratePlayersRightSpawnArea);
            InitializeDefaultSpawnPoint(_proceduralLocationDescription.PlayerSpawnPointBottom, _generatorUtils.GeneratePlayersBottomSpawnArea);
            InitializeDefaultSpawnPoint(_proceduralLocationDescription.PlayerSpawnPointTop, _generatorUtils.GeneratePlayersTopSpawnArea);
        }

        // PORTED_RVA: 0x8a1e6cc
        private void InitializeDefaultSpawnPoint(bool isActive, Func<IProceduralLocationDescription, ILocationGeneratorSeed, ILocationGeneratorSpacePartition, AARect2D> generateFunc)
        {
            if (isActive)
            {
                _playersSpawnPositions.Add(generateFunc(_proceduralLocationDescription, _seed, _spacePartition));
            }
        }

        // PORTED_RVA: 0x8a1de3c
        private void InitializeBikeSpawnPoints()
        {
            InitializeBikeSpawnPoint(_proceduralLocationDescription.PlayerSpawnPointLeft, _generatorUtils.GeneratePlayersLeftSpawnPositionsWithBike);
            InitializeBikeSpawnPoint(_proceduralLocationDescription.PlayerSpawnPointRight, _generatorUtils.GeneratePlayersRightSpawnPositionsWithBike);
            InitializeBikeSpawnPoint(_proceduralLocationDescription.PlayerSpawnPointBottom, _generatorUtils.GeneratePlayersBottomSpawnPositionsWithBike);
            InitializeBikeSpawnPoint(_proceduralLocationDescription.PlayerSpawnPointTop, _generatorUtils.GeneratePlayersTopSpawnPositionsWithBike);
        }

        // PORTED_RVA: 0x8a1e7c8
        private void InitializeBikeSpawnPoint(bool isActive, Action<IProceduralLocationDescription, ILocationGeneratorSeed, ILocationGeneratorSpacePartition, SpawnPositionWithBikeGeneratedHandler> generateFunc)
        {
            if (isActive)
            {
                generateFunc(_proceduralLocationDescription, _seed, _spacePartition, spawnPositionWithBike => _playersSpawnPositionsWithBike.Add(spawnPositionWithBike));
            }
        }

        // PORTED_RVA: 0x8a1c604
        private void InitializeDecorations()
        {
            foreach (IClientLocationDecorationPresetGroupDescription group in _proceduralLocationDescription.ClientDecorationPresetGroups)
            {
                _generatorUtils.GenerateDecoration(_proceduralLocationDescription, _seed, _spacePartition, group, decoration => _decorations.Add(decoration));
            }
        }

        // PORTED_RVA: 0x8a1ca0c
        private void InitializeLargeStaticObstacles(INavGrid navGrid)
        {
            InitializeStaticObstaclesGroup(navGrid, _proceduralLocationDescription.LargeStaticObstaclesCount, _proceduralLocationDescription.Theme.LargeStaticObstacles, _largeStaticObstacles);
        }

        // PORTED_RVA: 0x8a1cbb4
        private void GenerateInfectedChestsPositions(INavGrid navGrid)
        {
            foreach (IDescriptionCounter<IInfectedChestDescription> chest in _proceduralLocationDescription.InfectedChests)
            {
                GenerateInfectedChestPosition(navGrid, chest.Description, chest.Count);
            }
        }

        // PORTED_RVA: 0x8a1ea84
        private void GenerateInfectedChestPosition(INavGrid navGrid, IInfectedChestDescription description, int count)
        {
            for (int i = 0; i < count; i++)
            {
                _generatorUtils.GenerateInfectedChestPosition(
                    _proceduralLocationDescription,
                    _seed,
                    _spacePartition,
                    navGrid,
                    description,
                    (chest, position) => _infectedChests.Add(new Tuple<IInfectedChestDescription, Vector2D>(chest, position)));
            }
        }

        // PORTED_RVA: 0x8a1cfcc
        private void GenerateZoneCharactersPositions(INavGrid navGrid)
        {
            GenerateCharactersGroupPositions(navGrid, _proceduralLocationDescription.ZoneACharacters, _zoneACharacters);
            GenerateCharactersGroupPositions(navGrid, _proceduralLocationDescription.ZoneBCharacters, _zoneBCharacters);
        }

        // PORTED_RVA: 0x8a1d108
        private void GenerateCharactersPositions(INavGrid navGrid)
        {
            GenerateCharactersGroupPositions(navGrid, _proceduralLocationDescription.Characters, _characters);
        }

        // PORTED_RVA: 0x8a1ebd4
        private void GenerateCharactersGroupPositions(INavGrid navGrid, Framework.Legacy.Core.Collection.IReadOnlyCollection<IProceduralLocationCharacterDescription> characters, IList<Tuple<ICharacterDescription, IPositionDescription>> charactersPoints)
        {
            foreach (IProceduralLocationCharacterDescription character in characters)
            {
                ICharacterDescription description = character.Description;
                int count = character.Count;
                for (int i = 0; i < count; i++)
                {
                    _generatorUtils.GenerateCharacterPosition(
                        _proceduralLocationDescription,
                        _seed,
                        _spacePartition,
                        navGrid,
                        description,
                        character.Rotations,
                        (generatedCharacter, positionDescription) => charactersPoints.Add(new Tuple<ICharacterDescription, IPositionDescription>(generatedCharacter, positionDescription)));
                }
            }
        }

        // PORTED_RVA: 0x8a1d1c4
        private void GenerateSpawnersPositions(INavGrid navGrid)
        {
            foreach (IDescriptionCounter<ISpawnerDescription> spawnerCounter in _proceduralLocationDescription.Spawners)
            {
                ISpawnerDescription spawner = spawnerCounter.Description;
                int count = spawnerCounter.Count;
                IList<IPositionDescription> positions = new List<IPositionDescription>();
                _spawners.Add(new Tuple<ISpawnerDescription, IList<IPositionDescription>>(spawner, positions));
                for (int i = 0; i < count; i++)
                {
                    _generatorUtils.GenerateCharacterPosition(
                        _proceduralLocationDescription,
                        _seed,
                        _spacePartition,
                        navGrid,
                        spawner.Character,
                        new ListDescription<float>(new List<float>()),
                        (character, positionDescription) => positions.Add(positionDescription));
                }
            }
        }

        // PORTED_RVA: 0x8a1d96c
        private void InitializeMediumSmallStaticObstacles(INavGrid navGrid)
        {
            InitializeStaticObstaclesGroup(navGrid, _proceduralLocationDescription.MediumStaticObstaclesCount, _proceduralLocationDescription.Theme.MediumStaticObstacles, _mediumStaticObstacles);
            InitializeStaticObstaclesGroup(navGrid, _proceduralLocationDescription.SmallStaticObstaclesCount, _proceduralLocationDescription.Theme.SmallStaticObstacles, _smallStaticObstacles);
        }

        // PORTED_RVA: 0x8a1e894
        private void InitializeStaticObstaclesGroup(INavGrid navGrid, int count, Framework.Legacy.Core.Collection.IReadOnlyCollection<IProceduralLocationStaticObstacleDescription> staticObstacles, IList<Tuple<IProceduralLocationStaticObstacleDescription, Vector2D>> generatedStaticObstacles)
        {
            for (int i = 0; i < count; i++)
            {
                _generatorUtils.GenerateStaticObstacle(
                    _proceduralLocationDescription,
                    _seed,
                    _spacePartition,
                    navGrid,
                    _navGridRules,
                    staticObstacles,
                    _radiationBackgroundPoints,
                    (obstacle, position) =>
                    {
                        navGrid.GetCellIndexesByPosition(position.x, position.y, out int xIndex, out int yIndex);
                        _navGridRules.AddObstacleByCellPosition(navGrid, obstacle.GridObstacle, xIndex, yIndex, ObstacleLayer.Static);
                        generatedStaticObstacles.Add(new Tuple<IProceduralLocationStaticObstacleDescription, Vector2D>(obstacle, position));
                    });
            }
        }

        // PORTED_RVA: 0x8a1dc60
        private void InitializeEntitiesIndex()
        {
            _index = _entitiesIndex;
        }

        // PORTED_RVA: 0x8a1dc6c
        private void GenerateZoneCharactersIndexes()
        {
            GenerateCharacterGroupIndexes(_zoneACharacters.Count, _zoneACharactersIndexes);
            GenerateCharacterGroupIndexes(_zoneBCharacters.Count, _zoneBCharactersIndexes);
        }

        // PORTED_RVA: 0x8a1dd8c
        private void GenerateCharactersIndexes()
        {
            GenerateCharacterGroupIndexes(_characters.Count, _charactersIndexes);
        }

        // PORTED_RVA: 0x8a1f1a0
        private void GenerateCharacterGroupIndexes(int count, IList<long> indexes)
        {
            for (int i = 0; i < count; i++)
            {
                indexes.Add(_index++);
            }
        }

        // PORTED_RVA: 0x8a1f284
        public void GenerateClientDecorations(int count, IList<Tuple<string, Vector2D>> decorations)
        {
            for (int i = 0; i < count; i++)
            {
                GenerateClientDecoration(decorations);
            }
        }

        // PORTED_RVA: 0x8a1f2c0
        private void GenerateClientDecoration(IList<Tuple<string, Vector2D>> decorations)
        {
            Tuple<string, Vector2D> clientDecoration = GetClientDecoration(decorations);
            if (clientDecoration == null)
            {
                return;
            }
            Vector2D size = clientDecoration.Item2;
            if (!_spacePartition.FindArea(0, size, RandomGetNext(), out AARect2D area))
            {
                return;
            }
            Vector2D position = _generatorUtils.GetRandomPositionInsideArea(_proceduralLocationDescription, _seed, area, size);
            _spacePartition.OccupyArea(position, size);
            _clientDecorations.Add(new Tuple<string, Vector2D>(clientDecoration.Item1, position));
        }

        // PORTED_RVA: 0x8a1f5d8
        private Tuple<string, Vector2D> GetClientDecoration(IList<Tuple<string, Vector2D>> decorations)
        {
            if (decorations.Count <= 0)
            {
                return null;
            }
            int index = (int)(RandomGetNext() * decorations.Count);
            return decorations[index];
        }

        // PORTED_RVA: 0x8a1f738
        private double RandomGetNext()
        {
            return _proceduralLocationDescription.Random.GetNext(_seed.Generate());
        }

        // PORTED_RVA: 0x8a1fb24
        public Vector2D GetGridCellSize(int layerIndex)
        {
            return _settings.Size / (float)(1 << layerIndex);
        }

        // PORTED_RVA: 0x8a1fc1c
        public int GetCellsCountInLayer(int layerIndex)
        {
            return 1 << (layerIndex * 2);
        }

        // PORTED_RVA: 0x8a1fc2c
        public int GetCellsCount(int scaleIndex)
        {
            return _zones.GetFreeCellsCount(0, scaleIndex);
        }

        // PORTED_RVA: 0x8a1fcdc
        public int GetCellIndex(int scaleIndex, int id)
        {
            IList<int> cells = _zonesList[0][scaleIndex];
            for (int i = 0; i < cells.Count; i++)
            {
                if (cells[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }
    }
}
