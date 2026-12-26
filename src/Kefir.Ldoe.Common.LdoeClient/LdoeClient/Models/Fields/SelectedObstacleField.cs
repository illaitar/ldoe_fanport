// PORTED_CLASS: LdoeClient.Models.Fields.SelectedObstacleField
using System;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.GridObstacleDescription;

namespace LdoeClient.Models.Fields
{
    public class SelectedObstacleField : ISelectedObstacleField, IListener
    {
        private readonly IUpdater<IEntity> _updater;
        private readonly ISelectedModel<IGridObstacleDescription> _selectedObstacle;
        private bool _isDirty;
        private IGridObstacleDescription _oldValue;

        // PORTED_RVA: 0x89adeb4
        // PORTED_RVA: 0x89adf64
        public event Action<IGridObstacleDescription, IGridObstacleDescription> Changed;

        // PORTED_RVA: 0x89ae4c8
        public ISelectedModel<IGridObstacleDescription> SelectedObstacle => _selectedObstacle;

        // PORTED_RVA: 0x89ae014
        public SelectedObstacleField(IUpdater<IEntity> updater, ISelectedModel<IGridObstacleDescription> field)
        {
            _updater = updater;
            _selectedObstacle = field;
        }

        // PORTED_RVA: 0x89ae058
        private void OnSelectedObstacleChanged(ISelectedModel<IGridObstacleDescription> model, IGridObstacleDescription oldValue, IGridObstacleDescription newValue)
        {
            if (!_isDirty)
            {
                _oldValue = oldValue;
            }
            _isDirty = true;
        }

        // PORTED_RVA: 0x89ae088
        public void AddListener()
        {
            _updater.Updated += OnUpdated;
            _selectedObstacle.ValueChanged += OnSelectedObstacleChanged;
        }

        // PORTED_RVA: 0x89ae234
        private void OnUpdated(long ts)
        {
            if (_isDirty)
            {
                _isDirty = false;
                Changed?.Invoke(_oldValue, _selectedObstacle.Value);
            }
        }

        // PORTED_RVA: 0x89ae314
        public void RemoveListener()
        {
            _updater.Updated -= OnUpdated;
            _selectedObstacle.ValueChanged -= OnSelectedObstacleChanged;
        }
    }
}
