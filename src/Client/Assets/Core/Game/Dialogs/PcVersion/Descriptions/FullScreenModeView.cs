// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.Descriptions.FullScreenModeView
using UnityEngine;

namespace Assets.Core.Game.Dialogs.PcVersion.Descriptions
{
    public readonly struct FullScreenModeView
    {
        public string ModeDescription { get; }
        public FullScreenMode Mode { get; }

        // PORTED_RVA: 0x4f03f7c
        public FullScreenModeView(string modeDescription, FullScreenMode mode)
        {
            ModeDescription = modeDescription;
            Mode = mode;
        }
    }
}
