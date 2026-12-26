// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.TerminalCoordinatesContainer
using Assets.Core.Any.Tween;
using Assets.Core.Game.Dialogs.Inventory.HardMode;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class TerminalCoordinatesContainer : MonoBehaviour
    {
        public GameObject Root;
        [SpaceAttribute]
        public Image CellHilight;
        public Image CellIcon;
        public StackDropController StackDropController;
        [SpaceAttribute]
        public CustomText CaptionLabel;
        public Color ColorNoData;
        public Color ColorHasData;
        [SpaceAttribute]
        public GameObject CoordsGo;
        public CustomText StateLabel;
        [SpaceAttribute]
        public GameObject TimerGo;
        public CustomText TimerLabel;
        [SpaceAttribute]
        public CounterAnimation NCounterAnimation;
        public CounterAnimation ECounterAnimation;
        public SpriteFeelAnimation ProgressAnimation;

        // PORTED_RVA: 0x51451e0
        public TerminalCoordinatesContainer()
        {
        }
    }
}
