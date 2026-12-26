// PORTED_CLASS: LdoeClient.Models.Battle.NavGridModel
#pragma warning disable 0414
using System;
using LdoeClient.Models.Battle.SyncLocationModel;
using LdoeClient.Utils;
using Models.Maths;
using Models.Model.GridObstacleDescription;
using Models.Model.NavigationDescription;
using Models.NavigationGrid.NavGrid;
using Models.NavigationGrid.NavGridColorsData;
using Models.NavigationGrid.NavGridMovement;
using Models.NavigationGrid.NavGridRaycaster;
using Models.NavigationGrid.NavGridRules;
using Models.NavigationGrid.NavGridSettings;
using Models.NavigationGridObstacleRules;

namespace LdoeClient.Models.Battle
{
    public class NavGridModel : INavGridModel
    {
        private readonly IBattleEntities _battleEntities;
        private INavGrid _navGrid;
        private INavGridMovement _navGridMovement;
        private INavGridRaycaster _raycaster;
        private readonly INavigationGridObstacleRules _navigationGridObstacleRules = new NavigationGridObstacleRules();
        private JPSNavGridPathfinderCheats _jpsNavGridPathfinder;

        // PORTED_RVA: 0x8a13118
        // PORTED_RVA: 0x8a131b4
        public event NavGridModelHandler Inited;

        // PORTED_RVA: 0x8a13250
        // PORTED_RVA: 0x8a132ec
        public event Action Cleared;

        // PORTED_RVA: 0x8a13410
        public int Width => _navGrid.Width;

        // PORTED_RVA: 0x8a134b0
        public int Height => _navGrid.Height;

        // PORTED_RVA: 0x8a13554
        public float CellSize => _navGrid.CellSize;

        // PORTED_RVA: 0x8a135f8
        public float StartX => _navGrid.StartX;

        // PORTED_RVA: 0x8a1369c
        public float StartY => _navGrid.StartY;

        // PORTED_RVA: 0x8a13740
        public INavGridMovement NavGridMovement => _navGridMovement;

        // PORTED_RVA: 0x8a13748
        public INavGridRaycaster Raycaster => _raycaster;

        // PORTED_RVA: 0x8a143f8
        public INavGrid NavGridForModels => _navGrid;

        // PORTED_RVA: 0x8a13388
        public NavGridModel(IBattleEntities battleEntities)
        {
            _battleEntities = battleEntities;
        }

        // PORTED_RVA: 0x8a13750
        public void Init()
        {
            if (_navGrid != null)
            {
                return;
            }

            ISyncLocationModel syncLocationModel = _battleEntities.ServerEntities.WorldModel.SyncLocationModel;
            if (syncLocationModel != null)
            {
                INavigationDescription navigation = syncLocationModel.Navigation;
                int width = syncLocationModel.GridSize.x;
                int height = syncLocationModel.GridSize.y;
                float cellSize = syncLocationModel.CellSize;
                int velocityIterationsCount = navigation.VelocityIterationsCount;
                int raycastMaxIterationsCount = navigation.RaycastMaxIterationsCount;
                Vector2D size = new Vector2D(width, height) * cellSize;
                float startX = size.x * -0.5f;
                float startY = size.y * -0.5f;
                NavGridSettings settings = new NavGridSettings(width, height, cellSize, startX, startY);
                FourTrianglesCellNavGridRules rules = new FourTrianglesCellNavGridRules(width, height, cellSize, startX, startY);
                NavGridColorsData colorsData = new NavGridColorsData(width, height, 4);
                _navGrid = new NavGrid(settings, rules, colorsData);
                syncLocationModel.Initialize(_navGrid);
                NavGridRaycaster raycaster = new NavGridRaycaster(_navGrid, raycastMaxIterationsCount);
                _navGridMovement = new PlayerNavGridMovement(raycaster, velocityIterationsCount);
                _jpsNavGridPathfinder = new JPSNavGridPathfinderCheats(_navGrid);
                _raycaster = new LiteNavGridRaycaster(_navGrid, raycastMaxIterationsCount);
            }

            Inited?.Invoke();
        }

        // PORTED_RVA: 0x8a13e4c
        public void Clear()
        {
            if (_navGrid != null)
            {
                _navGrid = null;
                _navGridMovement = null;
                Cleared?.Invoke();
            }
        }

        // PORTED_RVA: 0x8a13e9c
        public void Move(
            Vector2D position,
            int cellIndex,
            byte nodeIndex,
            Vector2D offset,
            out Vector2D newPosition,
            out int newCellIndex,
            out byte newNodeIndex)
        {
            if (_navGridMovement == null)
            {
                newPosition = position;
                newCellIndex = cellIndex;
                newNodeIndex = nodeIndex;
                return;
            }

            _navGridMovement.Move(position, cellIndex, nodeIndex, offset, out newPosition, out newCellIndex, out newNodeIndex);
        }

        // PORTED_RVA: 0x8a13fc8
        public bool IsCellColored(int cellIndex)
        {
            return _navGrid.IsCellColored(cellIndex, ObstacleLayer.All);
        }

        // PORTED_RVA: 0x8a14078
        public bool IsNodeColored(int cellIndex, byte nodeIndex)
        {
            return _navGrid.IsNodeColored(cellIndex, nodeIndex, ObstacleLayer.All);
        }

        // PORTED_RVA: 0x8a14138
        public bool IsValidCellIndex(int cellIndex)
        {
            return cellIndex >= 0 && _navGrid != null && cellIndex < _navGrid.Height * _navGrid.Width;
        }

        // PORTED_RVA: 0x8a14264
        public void AddObstacle(int cellIndex, IGridObstacleDescription gridObstacleDescription, ObstacleLayer layer)
        {
            _navigationGridObstacleRules.AddObstacleByCellIndex(_navGrid, gridObstacleDescription, cellIndex, layer);
        }

        // PORTED_RVA: 0x8a1432c
        public void RemoveObstacle(int cellIndex, IGridObstacleDescription gridObstacleDescription, ObstacleLayer layer)
        {
            _navigationGridObstacleRules.RemoveObstacleByCellIndex(_navGrid, gridObstacleDescription, cellIndex, layer);
        }
    }
}
