// PORTED_CLASS: LdoeClient.Models.Battle.ObstacleEntityObserver.BuilderObstacleEntityObserver
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Builder;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Utils;
using Models.Maths;
using Models.Model.BuilderFurnitureState;
using Models.Model.GridObstacleDescription;
using Models.NavigationGrid.NavGridColorsData;

namespace LdoeClient.Models.Battle.ObstacleEntityObserver
{
    public class BuilderObstacleEntityObserver : IObstacleEntityObserver, IListener
    {
        private readonly INavGridModel _navGridModel;
        private readonly IFurnitureEntityModel _entityModel;
        private readonly IBuilderGridModel _builderGridModel;
        private int _currentCell;
        private IGridObstacleDescription _currentObstacle;
        private bool _isObstacleAdded;

        // PORTED_RVA: 0x8a2f334
        public BuilderObstacleEntityObserver(
            INavGridModel navGridModel,
            IFurnitureEntityModel entityModel,
            IBuilderGridModel builderGridModel)
        {
            _navGridModel = navGridModel;
            _entityModel = entityModel;
            _builderGridModel = builderGridModel;
        }

        // PORTED_RVA: 0x8a2f394
        private void OnBuilderPositionChanged(IBuilderComponentModel model)
        {
            Update();
        }

        // PORTED_RVA: 0x8a2fb04
        private void OnBuilderStateChanged(IBuilderComponentModel model)
        {
            Update();
        }

        // PORTED_RVA: 0x8a2fb08
        private void OnNavGridInited()
        {
            Update();
        }

        // PORTED_RVA: 0x8a2fb0c
        private void OnNavGridCleared()
        {
            _isObstacleAdded = false;
        }

        // PORTED_RVA: 0x8a2f398
        private void Update()
        {
            RemoveObstacle();
            if (_navGridModel.NavGridForModels == null)
            {
                return;
            }

            IBuilderFurnitureStateDescription stateDescription =
                _entityModel.BuilderComponentModel.Description.States[_entityModel.BuilderComponentModel.State];
            _currentCell = CalculateCurrentCellIndex();
            _currentObstacle = stateDescription.Obstacle;
            if (_currentObstacle == null)
            {
                return;
            }

            if (_navGridModel.IsValidCellIndex(_currentCell))
            {
                _navGridModel.AddObstacle(_currentCell, _currentObstacle, ObstacleLayer.Static);
                _isObstacleAdded = true;
                return;
            }

            ClientLogger.LogWarningFormat(
                "BuilderObstacleEntityObserver: invalid cellIndex {0} for entity {1} (descriptionId: {2})",
                _currentCell,
                _entityModel.Id,
                _entityModel.Description?.Id);
        }

        // PORTED_RVA: 0x8a2fb14
        private void RemoveObstacle()
        {
            if (_isObstacleAdded)
            {
                _navGridModel.RemoveObstacle(_currentCell, _currentObstacle, ObstacleLayer.Static);
                _isObstacleAdded = false;
            }
        }

        // PORTED_RVA: 0x8a2fbe4
        private int CalculateCurrentCellIndex()
        {
            float startX = _builderGridModel.StartX;
            float startY = _builderGridModel.StartY;
            float cellSize = _builderGridModel.CellSize;
            Int2 position = _entityModel.BuilderComponentModel.Position;
            float x = startX + cellSize * (float)position.x + _navGridModel.CellSize * 0.5f;
            float y = startY + cellSize * (float)position.y + _navGridModel.CellSize * 0.5f;
            return _navGridModel.NavGridForModels.GetCellIndexByPosition(x, y, string.Empty);
        }

        // PORTED_RVA: 0x8a30074
        public void AddListener()
        {
            _entityModel.BuilderComponentModel.PositionChanged += OnBuilderPositionChanged;
            _entityModel.BuilderComponentModel.StateChanged += OnBuilderStateChanged;
            _navGridModel.Inited += OnNavGridInited;
            _navGridModel.Cleared += OnNavGridCleared;
        }

        // PORTED_RVA: 0x8a30448
        public void RemoveListener()
        {
            _entityModel.BuilderComponentModel.PositionChanged -= OnBuilderPositionChanged;
            _entityModel.BuilderComponentModel.StateChanged -= OnBuilderStateChanged;
            _navGridModel.Inited -= OnNavGridInited;
            _navGridModel.Cleared -= OnNavGridCleared;
        }

        // PORTED_RVA: 0x8a30824
        public void Init()
        {
            Update();
        }

        // PORTED_RVA: 0x8a30828
        public void Dispose()
        {
            RemoveObstacle();
        }
    }
}
