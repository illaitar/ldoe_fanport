// PORTED_CLASS: LdoeClient.Models.Battle.HealthHistoryModel
using System.Collections.Generic;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Fields;
using Models.Model.CharacterDescription;
using Models.Model.HealthHistory;
using Models.Model.HealthHistoryItem;

namespace LdoeClient.Models.Battle
{
    public class HealthHistoryModel : HealthModel, IHealthHistoryModel, IHealthModel
    {
        private readonly IHealthHistory _healthHistory;
        private readonly string _entityId;
        private long _lastHealthHistoryTs;

        // PORTED_RVA: 0x8a10214
        // PORTED_RVA: 0x8a102b0
        public event SyncHealthHistoryHandler HealthHistoryChanged;

        // PORTED_RVA: 0x8a10500
        public long HealthChangesLastTs => _healthHistory.Ts;

        // PORTED_RVA: 0x8a047dc
        public HealthHistoryModel(
            IEntity entity,
            ICharacterDescription characterDescription,
            IResourceField health,
            IHealthHistory healthHistory)
            : base(entity, characterDescription, health)
        {
            _healthHistory = healthHistory;
            _entityId = entity.Id;
        }

        // PORTED_RVA: 0x8a103ac
        private void OnHealthHistoryChanged(IEnumerable<IHealthHistoryItem> history)
        {
            if (_lastHealthHistoryTs != _healthHistory.Ts)
            {
                _lastHealthHistoryTs = _healthHistory.Ts;
                HealthHistoryChanged?.Invoke(history, _entityId);
            }
        }

        // PORTED_RVA: 0x8a06338
        public override void AddListeners()
        {
            base.AddListeners();
            _healthHistory.HistoryChanged += OnHealthHistoryChanged;
        }

        // PORTED_RVA: 0x8a06734
        public override void RemoveListeners()
        {
            _healthHistory.HistoryChanged -= OnHealthHistoryChanged;
            base.RemoveListeners();
        }
    }
}
