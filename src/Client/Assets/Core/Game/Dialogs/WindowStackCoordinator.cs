// PORTED_CLASS: Assets.Core.Game.Dialogs.WindowStackCoordinator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Dialogs;

namespace Assets.Core.Game.Dialogs
{
    public sealed class WindowStackCoordinator
    {
        private readonly List<IModalWindow> _openedDialogs = new List<IModalWindow>();
        private readonly HashSet<IModalWindow> _visuallySuspendedDialogs = new HashSet<IModalWindow>();

        // PORTED_RVA: 0x4d532e8
        public IReadOnlyList<IModalWindow> OpenedDialogs => _openedDialogs;

        // PORTED_RVA: 0x4d532f0
        public int Count => _openedDialogs.Count;

        // PORTED_RVA: 0x4d53338
        public bool BlocksDpad => _openedDialogs.Any(dialog => dialog.BlockingDpad);

        // PORTED_RVA: 0x4d53434
        public bool Add(IModalWindow dialog)
        {
            if (dialog == null || _openedDialogs.Contains(dialog))
            {
                return false;
            }

            _openedDialogs.Add(dialog);
            SynchronizeVisualState();
            return true;
        }

        // PORTED_RVA: 0x4d537e4
        public bool Remove(IModalWindow dialog)
        {
            if (dialog == null || !_openedDialogs.Remove(dialog))
            {
                return false;
            }

            _visuallySuspendedDialogs.Remove(dialog);
            SynchronizeVisualState();
            return true;
        }

        // PORTED_RVA: 0x4d53884
        public bool Contains(IModalWindow dialog)
        {
            return _openedDialogs.Contains(dialog);
        }

        // PORTED_RVA: 0x4d538dc
        public bool IsTop(IModalWindow dialog)
        {
            if (_openedDialogs.Count == 0)
            {
                return false;
            }

            return _openedDialogs[_openedDialogs.Count - 1] == dialog;
        }

        // PORTED_RVA: 0x4d5395c
        public bool TryHandleNativeReturn()
        {
            IModalWindow last = _openedDialogs.LastOrDefault();
            if (last != null && !last.IsAnimate && !last.IsNativeCloseDisabled)
            {
                last.NativeReturn();
            }

            return last != null;
        }

        // PORTED_RVA: 0x4d53ae8
        public void Clear()
        {
            _openedDialogs.Clear();
            _visuallySuspendedDialogs.Clear();
        }

        // PORTED_RVA: 0x4d53524
        private void SynchronizeVisualState()
        {
            if (_openedDialogs.Count == 0)
            {
                return;
            }

            WindowUiTechnology topTechnology = _openedDialogs[_openedDialogs.Count - 1].UiTechnology;
            int topGroupStart = _openedDialogs.Count - 1;
            while (topGroupStart > 0 && _openedDialogs[topGroupStart - 1].UiTechnology == topTechnology)
            {
                topGroupStart--;
            }

            for (int i = 0; i < _openedDialogs.Count; i++)
            {
                IModalWindow dialog = _openedDialogs[i];
                if (!dialog.IsShow)
                {
                    _visuallySuspendedDialogs.Remove(dialog);
                }
                else if (i < topGroupStart)
                {
                    if (_visuallySuspendedDialogs.Add(dialog))
                    {
                        SuspendVisual(dialog);
                    }
                }
                else if (_visuallySuspendedDialogs.Remove(dialog))
                {
                    ResumeVisual(dialog);
                }
            }
        }

        // PORTED_RVA: 0x4d53b70
        private static void SuspendVisual(IModalWindow dialog)
        {
            if (dialog is IWindowVisualStateController controller)
            {
                controller.SuspendVisual();
                return;
            }

            dialog.SetVisualActive(false);
        }

        // PORTED_RVA: 0x4d53c9c
        private static void ResumeVisual(IModalWindow dialog)
        {
            if (dialog is IWindowVisualStateController controller)
            {
                controller.ResumeVisual();
                return;
            }

            dialog.SetVisualActive(true);
        }

        // PORTED_RVA: 0x4d53dcc
        public WindowStackCoordinator()
        {
        }
    }
}
