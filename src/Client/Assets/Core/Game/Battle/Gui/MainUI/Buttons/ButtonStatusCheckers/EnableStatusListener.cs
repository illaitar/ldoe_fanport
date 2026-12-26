// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableStatusListener
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public abstract class EnableStatusListener
    {
        private global::Assets.Core.Manager.GameManager _manager;
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.IEnableStatusChecker> _checkers;
        private bool _enabled;

        // PORTED_RVA: 0x4d19e10
        public event global::System.Action OnDisable;
        // PORTED_RVA: 0x4d19f48
        public event global::System.Action OnEnable;
        // PORTED_RVA: 0x4d1a080
        public event global::System.Action<bool> OnEnableChanged;

        public bool Enabled
        {
            // PORTED_RVA: 0x4d1a1e0
            get => _enabled;
            // PORTED_RVA: 0x4d1a1e8
            protected set
            {
                if (_enabled != value)
                {
                    _enabled = value;
                    OnEnableChanged?.Invoke(value);
                    if (value)
                    {
                        (OnEnable ?? OnDisable)?.Invoke();
                    }
                }
            }
        }

        // PORTED_RVA: 0x4d1a260
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            _manager = manager;
            OnInit();
        }

        protected abstract void OnInit();

        // PORTED_RVA: 0x4d1a284
        public void AddStatusChecker(global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.IEnableStatusChecker statusCheckerChecker)
        {
            _checkers.Add(statusCheckerChecker);
            statusCheckerChecker.CheckStatus();
            statusCheckerChecker.OnStatusChanged += CheckerStatusChanged;
            StatusCheckerAdded(statusCheckerChecker);
            UpdateStatus();
        }

        // PORTED_RVA: 0x4d1a6b4
        protected virtual void StatusCheckerAdded(global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.IEnableStatusChecker statusCheckerChecker)
        {
        }

        // PORTED_RVA: 0x4d1a6b8
        private void CheckerStatusChanged(bool oldStatus, global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.IEnableStatusChecker checker)
        {
            StatusChanged(oldStatus, checker);
            UpdateStatus();
        }

        // PORTED_RVA: 0x4d1a6d8
        protected virtual void StatusChanged(bool oldStatus, global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.IEnableStatusChecker checker)
        {
        }

        // PORTED_RVA: 0x4d1a464
        private void UpdateStatus()
        {
            bool enabled = true;
            foreach (IEnableStatusChecker checker in _checkers)
            {
                checker.CheckStatus();
                enabled = enabled && checker.Enabled;
            }
            if (enabled != _enabled)
            {
                Enabled = enabled;
            }
        }

        // PORTED_RVA: 0x4d19818
        public void CheckAll()
        {
            CheckedAll();
            UpdateStatus();
        }

        // PORTED_RVA: 0x4d1a6dc
        protected virtual void CheckedAll()
        {
        }

        // PORTED_RVA: 0x4d1a6e0
        public void Dispose()
        {
            foreach (IEnableStatusChecker checker in _checkers)
            {
                checker.OnStatusChanged -= CheckerStatusChanged;
                checker.Dispose();
            }
            _checkers.Clear();
            OnDispose();
        }

        protected abstract void OnDispose();

        // PORTED_RVA: 0x4d19d70
        protected EnableStatusListener()
        {
            _checkers = new List<IEnableStatusChecker>();
        }
    }
}
