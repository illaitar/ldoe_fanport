// PORTED_CLASS: Assets.Core.Game.Dialogs.PcVersion.PcSettingsMenuContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any.Tween;
using Assets.Core.Game.UI.State;
using Core.Game.Input.View;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.PcVersion
{
    public class PcSettingsMenuContainer : MonoBehaviour
    {
        [Space]
        public Button OpenMainSettingsButton;
        public Button OpenControlsSettingsButton;
        [Space]
        public StateGameObject MainSettingsSelection;
        public StateGameObject ControlsSettingsSelection;
        [Space]
        public AlphaAnimation MainSettingsAlphaAnimation;
        public AlphaAnimation ControlsSettingsAlphaAnimation;
        public StateCanvasGroupInteractable MainSettingsState;
        public StateCanvasGroupInteractable ControlsSettingsState;
        public AlphaAnimation SettingsMenuAlphaAnimation;
        [Space]
        public PcMainSettingsContainer MainSettingsContainer;
        public PcControlsPanelContainer ControlsSettingsContainer;
        [Space]
        public StateCanvasGroupInteractable SettingsMenuInteractableState;
        public CanvasGroup SettingsMenuCanvasGroup;

        // PORTED_RVA: 0x4f01cd8
        public PcSettingsMenuContainer()
        {
        }
    }
}
