// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Components.AlarmComponentModel
using System;
using LdoeClient.Models.Fields;

namespace LdoeClient.Models.Battle.Entities.Components
{
    public class AlarmComponentModel
    {
        private readonly ILongField _alarm;

        // PORTED_RVA: 0x8a503d8
        public event Action Activated;

        // PORTED_RVA: 0x8a50538
        public bool IsActive
        {
            get
            {
                return _alarm.Value > 0;
            }
        }

        // PORTED_RVA: 0x8a505e8
        public long StartTs
        {
            get
            {
                return _alarm.Value;
            }
        }

        // PORTED_RVA: 0x8a38a44
        public AlarmComponentModel(ILongField alarm)
        {
            _alarm = alarm;
        }

        // PORTED_RVA: 0x8a50510
        private void OnValueChanged(string entityId, long oldValue, long newValue)
        {
            if (oldValue == 0 && newValue > 0 && Activated != null)
            {
                Activated();
            }
        }

        // PORTED_RVA: 0x8a38d60
        public void AddListeners()
        {
            _alarm.AddListener();
            _alarm.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x8a390c8
        public void RemoveListeners()
        {
            _alarm.RemoveListener();
            _alarm.ValueChanged -= OnValueChanged;
        }
    }
}
