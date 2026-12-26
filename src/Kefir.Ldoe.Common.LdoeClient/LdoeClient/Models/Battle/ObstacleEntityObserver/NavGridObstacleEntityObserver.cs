// PORTED_CLASS: LdoeClient.Models.Battle.ObstacleEntityObserver.NavGridObstacleEntityObserver
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Fields.Base;
using LdoeClient.Utils;
using Models.Model.GridObstacleDescription;
using Models.NavigationGrid.NavGridColorsData;

namespace LdoeClient.Models.Battle.ObstacleEntityObserver
{
    public class NavGridObstacleEntityObserver : IObstacleEntityObserver, IListener
    {
        private readonly INavGridModel _navGridModel;
        private readonly INavGridObstacleEntityModel _entityModel;
        private int _currentCell;
        private IGridObstacleDescription _currentObstacle;
        private bool _isObstacleAdded;

        // PORTED_RVA: 0x8a3082c
        public NavGridObstacleEntityObserver(INavGridModel navGridModel, INavGridObstacleEntityModel entityModel)
        {
            _navGridModel = navGridModel;
            _entityModel = entityModel;
        }

        // PORTED_RVA: 0x8a30870
        private void OnCellChanged(string entityid, int oldvalue, int newvalue)
        {
            Update();
        }

        // PORTED_RVA: 0x8a30fc0
        private void OnObstacleChanged(IGridObstacleDescription arg1, IGridObstacleDescription arg2)
        {
            Update();
        }

        // PORTED_RVA: 0x8a30fc4
        private void OnNavGridInited()
        {
            Update();
        }

        // PORTED_RVA: 0x8a30fc8
        private void OnNavGridCleared()
        {
            _isObstacleAdded = false;
        }

        // PORTED_RVA: 0x8a30874
        private void Update()
        {
            RemoveObstacle();
            _currentCell = _entityModel.NavModel.CellField.Value;
            _currentObstacle = _entityModel.ObstacleField.SelectedObstacle.Value;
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
                "NavGridObstacleEntityObserver: invalid cellIndex {0} for entity {1} (descriptionId: {2}), NavGrid exists: {3}",
                _currentCell,
                _entityModel.Id,
                _entityModel.Description?.Id,
                _navGridModel.NavGridForModels != null);
        }

        // PORTED_RVA: 0x8a30fd0
        private void RemoveObstacle()
        {
            if (_isObstacleAdded)
            {
                _navGridModel.RemoveObstacle(_currentCell, _currentObstacle, ObstacleLayer.Static);
                _isObstacleAdded = false;
            }
        }

        // PORTED_RVA: 0x8a310a0
        public void AddListener()
        {
            _entityModel.NavModel.CellField.ValueChanged += OnCellChanged;
            _entityModel.ObstacleField.Changed += OnObstacleChanged;
            _navGridModel.Inited += OnNavGridInited;
            _navGridModel.Cleared += OnNavGridCleared;
        }

        // PORTED_RVA: 0x8a31514
        public void RemoveListener()
        {
            _entityModel.NavModel.CellField.ValueChanged -= OnCellChanged;
            _entityModel.ObstacleField.Changed -= OnObstacleChanged;
            _navGridModel.Inited -= OnNavGridInited;
            _navGridModel.Cleared -= OnNavGridCleared;
        }

        // PORTED_RVA: 0x8a31994
        public void Init()
        {
            Update();
        }

        // PORTED_RVA: 0x8a31998
        public void Dispose()
        {
            RemoveObstacle();
        }
    }
}
