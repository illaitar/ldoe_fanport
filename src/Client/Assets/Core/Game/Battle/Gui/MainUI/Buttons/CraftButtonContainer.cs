// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.CraftButtonContainer
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public class CraftButtonContainer : PushButtonContainer
    {
        public Image Background;
        public Image Icon;
        public GameObject PointsGo;
        public CustomText PointsCountLabel;

        // PORTED_RVA: 0x4d05d04
        public CraftButtonContainer()
        {
        }
    }
}
