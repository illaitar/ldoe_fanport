// PORTED_CLASS: Assets.Core.Game.Dialogs.FullFrameModeController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager.ModelViews;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class FullFrameModeController : IController
    {
        private readonly UiFrameModelView _uiFrame;
        private bool _ownsFrameMode;

        // PORTED_RVA: 0x4d3fbf8
        public FullFrameModeController(UiFrameModelView uiFrame)
        {
            _uiFrame = uiFrame;
        }

        // PORTED_RVA: 0x4d3fc28
        public void Activate()
        {
            if (_uiFrame.FullFrameMode)
            {
                return;
            }

            _ownsFrameMode = true;
            _uiFrame.SetFrameMode(true, true);
        }

        // PORTED_RVA: 0x4d3fc60
        public void Deactivate()
        {
            if (!_ownsFrameMode)
            {
                return;
            }

            _ownsFrameMode = false;
            _uiFrame.ResetFrameMode();
        }
    }
}
