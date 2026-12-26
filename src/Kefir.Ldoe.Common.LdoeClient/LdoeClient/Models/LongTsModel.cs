// PORTED_CLASS: LdoeClient.Models.LongTsModel
using System;
using Framework.Legacy.Ecs.Timers;
using LdoeClient.Models.Fields.Base;

namespace LdoeClient.Models
{
    public class LongTsModel : BaseLongTsModel
    {
        private readonly IField<long> _longModel;
        private readonly ITimers _timers;
        private IDisposable _timer;

        // PORTED_RVA: 0x8947200
        public override bool IsElapsed => _longModel != null && _longModel.Value <= _timers.Now;

        // PORTED_RVA: 0x894734c
        public override long Value => _longModel != null ? _longModel.Value : 0L;

        // PORTED_RVA: 0x8946be8
        public LongTsModel(IField<long> longModel, ITimers timers)
        {
            _longModel = longModel;
            _timers = timers;
        }

        // PORTED_RVA: 0x8946c2c
        private void OnValueChanged(string entityId, long oldValue, long newValue)
        {
            if (oldValue == newValue)
            {
                return;
            }

            StopTimer();
            StartTimer();
            CallValueChanged(oldValue, newValue);
        }

        // PORTED_RVA: 0x8946d2c
        private void StartTimer()
        {
            if (!IsElapsed)
            {
                _timer = _timers.StartTimer(_longModel.Value, OnElapsed);
            }
        }

        // PORTED_RVA: 0x8946edc
        private void OnElapsed()
        {
            _timer = null;
            CallElapsed();
        }

        // PORTED_RVA: 0x8946c74
        private void StopTimer()
        {
            if (_timer != null)
            {
                _timer.Dispose();
                _timer = null;
            }
        }

        // PORTED_RVA: 0x8946f00
        public override void AddListeners()
        {
            if (_longModel == null)
            {
                return;
            }

            _longModel.AddListener();
            StartTimer();
            _longModel.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x894707c
        public override void RemoveListeners()
        {
            if (_longModel == null)
            {
                return;
            }

            _longModel.RemoveListener();
            StopTimer();
            _longModel.ValueChanged -= OnValueChanged;
        }

        // PORTED_RVA: 0x8947330
        public override void ExternalCallElapsed()
        {
            StopTimer();
            CallElapsed();
        }
    }
}
