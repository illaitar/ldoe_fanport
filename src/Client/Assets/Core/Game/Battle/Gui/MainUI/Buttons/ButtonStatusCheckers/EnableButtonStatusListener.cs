// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableButtonStatusListener
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers
{
    public class EnableButtonStatusListener : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.EnableStatusListener
    {
        private readonly global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.IEnableStatusChecker> _enableButtonCheckerDescription;
        private int _enableUiCounter;

        public bool UiEnabled
        {
            // PORTED_RVA: 0x4d1653c
            get => _enableUiCounter == _enableButtonCheckerDescription.Count;
        }

        // PORTED_RVA: 0x4d197f8
        protected override void OnInit()
        {
            CheckAll();
        }

        // PORTED_RVA: 0x4d19838
        protected override void StatusCheckerAdded(global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.IEnableStatusChecker checker)
        {
            EnableStatusDescription description = checker.GetDescription();
            if (description.UiBlock)
            {
                _enableButtonCheckerDescription.Add(checker);
                if (checker.Enabled)
                {
                    _enableUiCounter++;
                }
            }
        }

        // PORTED_RVA: 0x4d199d0
        protected override void StatusChanged(bool oldStatus, global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.ButtonStatusCheckers.IEnableStatusChecker checker)
        {
            EnableStatusDescription description = checker.GetDescription();
            if (description.UiBlock)
            {
                if (oldStatus)
                {
                    if (!checker.Enabled)
                    {
                        _enableUiCounter--;
                    }
                }
                else
                {
                    if (checker.Enabled)
                    {
                        _enableUiCounter++;
                    }
                }
            }
        }

        // PORTED_RVA: 0x4d19b60
        protected override void CheckedAll()
        {
            _enableUiCounter = 0;
            for (int i = 0; i < _enableButtonCheckerDescription.Count; i++)
            {
                IEnableStatusChecker checker = _enableButtonCheckerDescription[i];
                EnableStatusDescription description = checker.GetDescription();
                if (checker.Enabled && description.UiBlock)
                {
                    _enableUiCounter++;
                }
            }
        }

        // PORTED_RVA: 0x4d19ce8
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x4d19cec
        public EnableButtonStatusListener()
        {
            _enableButtonCheckerDescription = new List<IEnableStatusChecker>();
        }
    }
}
