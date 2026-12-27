// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.PcPauseMenuDialogContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PcVersion
{
    public class PcPauseMenuDialogContainer : MonoBehaviour
    {
        public StateCanvasGroupInteractable PauseMenuState;
        public AlphaAnimation PauseMenuAnimation;
        public Button ContinueButton;
        public Button ExitGameButton;
        public Button OpenSettingsButton;
        public PcSettingsMenuContainer SettingsMenuContainer;

        // PORTED_RVA: 0x4f01cd0
        public PcPauseMenuDialogContainer()
        {
        }
    }
}
