// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableStatusChecker`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public abstract class EnableStatusChecker<T> : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.IEnableStatusChecker where T : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableStatusDescription
    {
        protected global::Assets.Core.Manager.GameManager Manager;
        private bool _enabled;

        // PORTED_RVA: 0x867f214
        public event global::System.Action<bool, global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.IEnableStatusChecker> OnStatusChanged;

        public T Description
        {
            // PORTED_RVA: 0x867f374
            get;
            // PORTED_RVA: 0x867f37c
            private set;
        }

        public bool Enabled
        {
            // PORTED_RVA: 0x867f384
            get => _enabled;
            // PORTED_RVA: 0x867f38c
            set
            {
                if (_enabled != value)
                {
                    bool oldStatus = _enabled;
                    _enabled = value;
                    OnStatusChanged?.Invoke(oldStatus, this);
                }
            }
        }

        // PORTED_RVA: 0x867f3c8
        protected EnableStatusChecker()
        {
        }

        // PORTED_RVA: 0x867f3d0
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableStatusDescription enableStatusDescription)
        {
            Manager = manager;
            Description = (T)enableStatusDescription;
            OnInit();
        }

        protected abstract void OnInit();
        public abstract void Dispose();
        public abstract void CheckStatus();

        // PORTED_RVA: 0x867f45c
        public global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableStatusDescription GetDescription()
        {
            return Description;
        }
    }
}
