// PORTED_CLASS: LdoeClient.Models.Battle.Stalls.StallItemUnlockTsModel
using System;
using Framework.Legacy.Ecs.Timers;
using Models.Model.StallDescription;
using Models.Model.StallItem;

namespace LdoeClient.Models.Battle.Stalls
{
    public class StallItemUnlockTsModel : BaseLongTsModel
    {
        private readonly IStallItem _stallItem;
        private readonly IStallDescription _stallDescription;
        private readonly ITimers _timers;
        private IDisposable _timer;

        // PORTED_RVA: 0x8a239dc
        public override bool IsElapsed => Value <= _timers.Now;

        // PORTED_RVA: 0x8a23ab8
        public override long Value => _stallItem == null ? 0L : _stallItem.Ts + _stallDescription.ItemLockPeriod;

        // PORTED_RVA: 0x8a23654
        public StallItemUnlockTsModel(IStallItem stallItem, IStallDescription stallDescription, ITimers timers)
        {
            _stallItem = stallItem;
            _stallDescription = stallDescription;
            _timers = timers;
        }

        // PORTED_RVA: 0x8a236b4
        private void StartTimer()
        {
            if (!IsElapsed)
            {
                _timer = _timers.StartTimer(_stallItem.Ts + _stallDescription.ItemLockPeriod, OnElapsed);
            }
        }

        // PORTED_RVA: 0x8a238e0
        private void OnElapsed()
        {
            _timer = null;
            CallElapsed();
        }

        // PORTED_RVA: 0x8a23904
        private void StopTimer()
        {
            if (_timer != null)
            {
                _timer.Dispose();
                _timer = null;
            }
        }

        // PORTED_RVA: 0x8a239bc
        public override void AddListeners()
        {
            if (_stallItem != null)
            {
                StartTimer();
            }
        }

        // PORTED_RVA: 0x8a239cc
        public override void RemoveListeners()
        {
            if (_stallItem != null)
            {
                StopTimer();
            }
        }

        // PORTED_RVA: 0x8a23a9c
        public override void ExternalCallElapsed()
        {
            StopTimer();
            CallElapsed();
        }
    }
}
