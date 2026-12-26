// PORTED_CLASS: Assets.Core.Game.Dialogs.HardMode.HardModeTerminalContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Any.Tween;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.HardMode
{
    public class HardModeTerminalContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        public CanvasGroup CanvasGroup;
        [Space]
        public Button ExitButton;
        public Button CloseButton;
        public Button ConfirmButton;
        [Space]
        public SpriteFeelAnimation BarAnimation;
        [Space]
        public GameObject BarGo;
        public GameObject ExitButtonGo;
        public GameObject ConfirmButtonGo;
        public GameObject StatusPanelGo;
        [Space]
        public Localize CaptionLabel;
        public Localize DescriptionLabel;
        public Localize StatusLabel;
        public Localize ConfirmLabel;
        public Localize ExitLabel;

        // PORTED_RVA: 0x4ffd354
        public HardModeTerminalContainer()
        {
        }
    }
}
