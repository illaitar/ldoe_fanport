// PORTED_CLASS: LdoeClient.Models.Battle.SyncLocationModel.PredefinedSyncLocationModel
using Framework.Legacy.Core.Collection;
using Models.Maths;
using Models.Model.BuilderSettings;
using Models.Model.GridObstacleDescription;
using Models.Model.HidingZoneDescription;
using Models.Model.InfectedChestLocationInitializer;
using Models.Model.Location;
using Models.Model.LocationGridObstacleDescription;
using Models.Model.LocationInitializer;
using Models.Model.NavigationDescription;
using Models.Model.SpawnerDataDescription;
using Models.NavigationGrid.NavGrid;
using Models.NavigationGrid.NavGridColorsData;
using Models.NavigationGridObstacleRules;

namespace LdoeClient.Models.Battle.SyncLocationModel
{
    public class PredefinedSyncLocationModel : BaseSyncLocationModel
    {
        private readonly ILocationDescription _locationDescription;
        private readonly int _builderGrade;
        private readonly INavigationGridObstacleRules _navGridRules = new NavigationGridObstacleRules();

        // PORTED_RVA: 0x8a1b16c
        public override Int2 GridSize => _locationDescription.GridSize;

        // PORTED_RVA: 0x8a1b20c
        public override float CellSize => _locationDescription.CellSize;

        // PORTED_RVA: 0x8a1b2b0
        public override INavigationDescription Navigation => _locationDescription.Navigation;

        // PORTED_RVA: 0x8a1b354
        public override float LeaveBorderSize => _locationDescription.LeaveBorderSize;

        // PORTED_RVA: 0x8a1b3f8
        public override Vector2D Size => _locationDescription.Size;

        // PORTED_RVA: 0x8a1b49c
        public override bool IsBuilderAvailable => _locationDescription.BuilderSettings != null;

        // PORTED_RVA: 0x8a1b54c
        public override IBuilderSettingsDescription BuilderSettings => _locationDescription.BuilderSettings;

        // PORTED_RVA: 0x8a1b5f0
        public override IHidingZoneDescription HidingZone => _locationDescription.HidingZone;

        // PORTED_RVA: 0x8a1bc1c
        public IReadOnlyCollection<ISpawnerDataDescription> Spawners => _locationDescription.Spawners;

        // PORTED_RVA: 0x8a1bcc0
        public IReadOnlyCollection<IInfectedChestLocationInitializerDescription> InfectedChests => _locationDescription.InfectedChests;

        // PORTED_RVA: 0x8a1bd64
        public IReadOnlyCollection<ILocationInitializer> Initializers => _locationDescription.Initializers;

        // PORTED_RVA: 0x8a1be08
        public override string Id => _locationDescription.Id;

        // PORTED_RVA: 0x8a02d90
        public PredefinedSyncLocationModel(ILocationDescription locationDescription, int builderGrade)
        {
            _locationDescription = locationDescription;
            _builderGrade = builderGrade;
        }

        // PORTED_RVA: 0x8a1b694
        public override void Initialize(INavGrid navGrid)
        {
            InitializeStaticObstacles(navGrid);
        }

        // PORTED_RVA: 0x8a1b698
        private void InitializeStaticObstacles(INavGrid navGrid)
        {
            for (int i = 0; i < _locationDescription.StaticGridObstacles.Count; i++)
            {
                ILocationGridObstacleDescription obstacle = _locationDescription.StaticGridObstacles[i];
                _navGridRules.AddObstacleByCellPosition(navGrid, obstacle.Obstacle, obstacle.Position.x, obstacle.Position.y, ObstacleLayer.Static);
            }
            if (IsBuilderAvailable)
            {
                IGridObstacleDescription builderObstacle = _locationDescription.BuilderSettings.GetGrade(_builderGrade).BuilderObstacle;
                _navGridRules.AddObstacleByCellPosition(navGrid, builderObstacle, 0, 0, ObstacleLayer.Static);
            }
        }
    }
}
