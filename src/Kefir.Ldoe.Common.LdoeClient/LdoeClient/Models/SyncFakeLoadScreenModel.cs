// PORTED_CLASS: LdoeClient.Models.SyncFakeLoadScreenModel
using System;
using Framework.Legacy.Core.Now;
using LdoeClient.Models.Battle;

namespace LdoeClient.Models
{
    public class SyncFakeLoadScreenModel : ISyncFakeLoadScreenModel
    {
        private readonly INow _now;
        private readonly ITickModel _tickModel;
        private double _lastShowTs;

        // PORTED_RVA: 0x894b188
        // PORTED_RVA: 0x894b224
        public event Action ScreenShowStarted;

        // PORTED_RVA: 0x894b2c0
        // PORTED_RVA: 0x894b35c
        public event Action ScreenHideStarted;

        // PORTED_RVA: 0x894b3f8
        // PORTED_RVA: 0x894b400
        public bool ShowInProgress { get; private set; }

        // PORTED_RVA: 0x894b408
        public SyncFakeLoadScreenModel(INow now, ITickModel tickModel)
        {
            _now = now;
            _tickModel = tickModel;
        }

        // PORTED_RVA: 0x894b44c
        private void Update()
        {
            if (_lastShowTs + 2000.0 < _now.Get)
            {
                ShowInProgress = false;
                RemoveListener();
                ScreenHideStarted?.Invoke();
            }
        }

        // PORTED_RVA: 0x894b634
        public void ShowScreen()
        {
            if (!ShowInProgress)
            {
                ShowInProgress = true;
                AddListener();
                _lastShowTs = _now.Get;
                ScreenShowStarted?.Invoke();
            }
        }

        // PORTED_RVA: 0x894b714
        public void AddListener()
        {
            if (ShowInProgress)
            {
                _tickModel.Tick += Update;
            }
        }

        // PORTED_RVA: 0x894b540
        public void RemoveListener()
        {
            _tickModel.Tick -= Update;
        }
    }
}
