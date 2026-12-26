// PORTED_CLASS: Models.Model.ProceduralLocation.ProceduralLocationDescription
using System.Collections.Generic;
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Random;
using Models.Maths;
using Models.Model.BikesSettingsDescription;
using Models.Model.CharacterDescription;
using Models.Model.ClientLocationDecorationPresetGroup;
using Models.Model.DescriptionCounter;
using Models.Model.InfectedChest;
using Models.Model.NavigationDescription;
using Models.Model.ProceduralLocationCharacterDescription;
using Models.Model.ProceduralLocationsTheme;
using Models.Model.RadiationBackground;
using Models.Model.SpawnerDescription;

namespace Models.Model.ProceduralLocation
{
    public class ProceduralLocationDescription : Identified, IProceduralLocationDescription, IIdentified
    {
        private readonly Int2 _gridSize;
        private readonly float _cellSize;
        private readonly INavigationDescription _navigation;
        private readonly float _leaveBorderSize;
        private readonly float _frontierSize;
        private readonly float _playerSpawnSize;
        private readonly ICharacterDescription _playerCharacter;
        private readonly int _gridScalesCount;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IClientLocationDecorationPresetGroupDescription> _clientDecorationPresetGroups;
        private readonly int _smallStaticObstaclesCount;
        private readonly int _mediumStaticObstaclesCount;
        private readonly int _largeStaticObstaclesCount;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IDescriptionCounter<IInfectedChestDescription>> _infectedChests;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IProceduralLocationCharacterDescription> _zoneACharacters;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IProceduralLocationCharacterDescription> _zoneBCharacters;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IProceduralLocationCharacterDescription> _characters;
        private readonly IEntityDescription _spawnerEntity;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IDescriptionCounter<ISpawnerDescription>> _spawners;
        private readonly IEntityDescription _radiationBackgroundPointEntity;
        private readonly IRadiationBackgroundDescription _radiationBackground;
        private readonly IProceduralLocationsThemeDescription _theme;
        private readonly float _startX;
        private readonly float _startY;
        private readonly float _endX;
        private readonly float _endY;
        private readonly Vector2D _size;
        private readonly AARect2D _leavingBorders;
        private readonly IRandomDescription _random;
        private readonly IList<float> _lootPartyBonuses;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<ICharacterDescription> QuickTournamentEliteCharacters;
        private readonly int QuickTournamentEliteCharactersCountMin;
        private readonly int QuickTournamentEliteCharactersCountMax;

        // PORTED_RVA: 0x8b7436c
        public Int2 GridSize => _gridSize;

        // PORTED_RVA: 0x8b74374
        public float CellSize => _cellSize;

        // PORTED_RVA: 0x8b7437c
        public INavigationDescription Navigation => _navigation;

        // PORTED_RVA: 0x8b74384
        public float LeaveBorderSize => _leaveBorderSize;

        // PORTED_RVA: 0x8b7438c
        public float FrontierSize => _frontierSize;

        // PORTED_RVA: 0x8b74394
        public float PlayerSpawnSize => _playerSpawnSize;

        // PORTED_RVA: 0x8b7439c
        public float PlayerSpawnPointSizeDispersion { get; }

        // PORTED_RVA: 0x8b743a4
        public float PlayerSpawnPointFrontierDispersion { get; }

        // PORTED_RVA: 0x8b743ac
        public float PlayerSpawnPointSizeOffset { get; }

        // PORTED_RVA: 0x8b743b4
        public float PlayerSpawnPointFrontierOffset { get; }

        // PORTED_RVA: 0x8b743bc
        public bool PlayerSpawnPointLeft { get; }

        // PORTED_RVA: 0x8b743c4
        public bool PlayerSpawnPointRight { get; }

        // PORTED_RVA: 0x8b743cc
        public bool PlayerSpawnPointBottom { get; }

        // PORTED_RVA: 0x8b743d4
        public bool PlayerSpawnPointTop { get; }

        // PORTED_RVA: 0x8b743dc
        public int GridScalesCount => _gridScalesCount;

        // PORTED_RVA: 0x8b743e4
        public IEnumerable<IClientLocationDecorationPresetGroupDescription> ClientDecorationPresetGroups => _clientDecorationPresetGroups;

        // PORTED_RVA: 0x8b743ec
        public int SmallStaticObstaclesCount => _smallStaticObstaclesCount;

        // PORTED_RVA: 0x8b743f4
        public int MediumStaticObstaclesCount => _mediumStaticObstaclesCount;

        // PORTED_RVA: 0x8b743fc
        public int LargeStaticObstaclesCount => _largeStaticObstaclesCount;

        // PORTED_RVA: 0x8b74404
        public Framework.Legacy.Core.Collection.IReadOnlyCollection<IDescriptionCounter<IInfectedChestDescription>> InfectedChests => _infectedChests;

        // PORTED_RVA: 0x8b7440c
        public Framework.Legacy.Core.Collection.IReadOnlyCollection<IProceduralLocationCharacterDescription> ZoneACharacters => _zoneACharacters;

        // PORTED_RVA: 0x8b74414
        public Framework.Legacy.Core.Collection.IReadOnlyCollection<IProceduralLocationCharacterDescription> ZoneBCharacters => _zoneBCharacters;

        // PORTED_RVA: 0x8b7441c
        public Framework.Legacy.Core.Collection.IReadOnlyCollection<IProceduralLocationCharacterDescription> Characters => _characters;

        // PORTED_RVA: 0x8b74424
        public Framework.Legacy.Core.Collection.IReadOnlyCollection<IDescriptionCounter<ISpawnerDescription>> Spawners => _spawners;

        // PORTED_RVA: 0x8b7442c
        public bool UseBikesSpawnPositions { get; }

        // PORTED_RVA: 0x8b74434
        public IBikesSettingsDescription BikesSettings { get; }

        // PORTED_RVA: 0x8b7443c
        public IProceduralLocationsThemeDescription Theme => _theme;

        // PORTED_RVA: 0x8b74444
        public IRandomDescription Random => _random;

        // PORTED_RVA: 0x8b7444c
        public float StartX => _startX;

        // PORTED_RVA: 0x8b74454
        public float StartY => _startY;

        // PORTED_RVA: 0x8b7445c
        public Vector2D Size => _size;

        // PORTED_RVA: 0x8b71bc8
        public ProceduralLocationDescription(IDescriptionReader reader)
            : base(reader.Id)
        {
            _gridSize = BuildInt2(reader.GetNode("grid_size"));
            _cellSize = reader.GetNode("cell_size").AsFloat();
            _navigation = reader.GetNode("navigation").AsItem<INavigationDescription>("navigations");
            _leaveBorderSize = reader.GetNode("leave_border_size").AsFloat();
            _frontierSize = reader.TryGetNode("frontier_size").AsFloat(0f);
            _playerSpawnSize = reader.TryGetNode("player_spawn_size").AsFloat(0f);
            _playerCharacter = reader.GetNode("player_character").AsItem<ICharacterDescription>("characters");
            PlayerSpawnPointSizeDispersion = reader.TryGetNode("player_spawn_point_size_dispersion").AsFloat(0f);
            PlayerSpawnPointFrontierDispersion = reader.TryGetNode("player_spawn_point_frontier_dispersion").AsFloat(0f);
            PlayerSpawnPointSizeOffset = reader.TryGetNode("player_spawn_point_size_offset").AsFloat(0f);
            PlayerSpawnPointFrontierOffset = reader.TryGetNode("player_spawn_point_frontier_offset").AsFloat(0f);
            PlayerSpawnPointLeft = reader.TryGetNode("player_spawn_point_left").AsBool(true);
            PlayerSpawnPointRight = reader.TryGetNode("player_spawn_point_right").AsBool(true);
            PlayerSpawnPointBottom = reader.TryGetNode("player_spawn_point_bottom").AsBool(true);
            PlayerSpawnPointTop = reader.TryGetNode("player_spawn_point_top").AsBool(true);
            _gridScalesCount = reader.TryGetNode("grid_scales_count").AsInt(1);
            _clientDecorationPresetGroups = reader.TryGetNode("client_decoration_preset_groups").TryAsCollection<IClientLocationDecorationPresetGroupDescription>("client_location_decoration_preset_groups");
            _smallStaticObstaclesCount = reader.TryGetNode("small_static_obstacles_count").AsInt(0);
            _mediumStaticObstaclesCount = reader.TryGetNode("medium_static_obstacles_count").AsInt(0);
            _largeStaticObstaclesCount = reader.TryGetNode("large_static_obstacles_count").AsInt(0);
            _infectedChests = reader.TryGetNode("infected_chests").BuildArray<IDescriptionCounter<IInfectedChestDescription>>();
            _zoneACharacters = reader.TryGetNode("zone_a_characters").BuildArray<IProceduralLocationCharacterDescription>();
            _zoneBCharacters = reader.TryGetNode("zone_b_characters").BuildArray<IProceduralLocationCharacterDescription>();
            _characters = reader.TryGetNode("characters").BuildArray<IProceduralLocationCharacterDescription>();
            _spawnerEntity = reader.TryGetNode("spawner_entity").TryAsItem<IEntityDescription>("entities");
            _spawners = reader.TryGetNode("spawners").BuildArray<IDescriptionCounter<ISpawnerDescription>>();
            _radiationBackgroundPointEntity = reader.TryGetNode("radiation_background_point_entity").TryAsItem<IEntityDescription>("entities");
            _radiationBackground = reader.TryGetNode("radiation_background").TryAsItem<IRadiationBackgroundDescription>("radiation_backgrounds");
            IList<int> eliteCharactersCount = reader.TryGetNode("quick_tournament_elite_characters_count").TryAsIntList();
            QuickTournamentEliteCharacters = reader.TryGetNode("quick_tournament_elite_characters").TryAsCollection<ICharacterDescription>("characters");
            QuickTournamentEliteCharactersCountMin = eliteCharactersCount.Count < 2 ? 0 : eliteCharactersCount[0];
            QuickTournamentEliteCharactersCountMax = eliteCharactersCount.Count < 2 ? 0 : eliteCharactersCount[1];
            UseBikesSpawnPositions = reader.TryGetNode("use_bikes_spawn_positions").AsBool(false);
            BikesSettings = reader.TryGetNode("bikes_settings").TryAsItem<IBikesSettingsDescription>("bikes_settings");
            _theme = reader.GetNode("theme").AsItem<IProceduralLocationsThemeDescription>("procedural_locations_themes");
            _random = reader.GetNode("random").AsItem<IRandomDescription>("randoms");

            float width = _gridSize.x * _cellSize;
            float height = _gridSize.y * _cellSize;
            _startX = width * -0.5f;
            _startY = height * -0.5f;
            _endX = _startX + width;
            _endY = _startY + height;
            _size = new Vector2D(width, height);
            Vector2D halfSize = _size / 2f;
            AARect2D bounds = new AARect2D(-halfSize, halfSize);
            _leavingBorders = new AARect2D(bounds.LeftBottom + _leaveBorderSize, bounds.RightTop - _leaveBorderSize);
            _lootPartyBonuses = reader.TryGetNode("loot_party_bonuses").TryAsFloatList();
        }

        // PORTED_RVA: 0x8b74464
        public bool TryGetLootPartyBonus(int groupSize, out float modifier)
        {
            if (groupSize > 1 && _lootPartyBonuses.Count != 0)
            {
                modifier = _lootPartyBonuses[groupSize - 2];
                return true;
            }

            modifier = 0f;
            return false;
        }

        // PORTED_RVA: 0x8b741d4
        private Int2 BuildInt2(IDescriptionReader reader)
        {
            IList<int> list = reader.AsIntList();
            return new Int2(list[0], list[1]);
        }
    }
}
