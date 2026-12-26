// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.InfoPanelContainer
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.BuilderUI
{
    public class InfoPanelContainer : MonoBehaviour
    {
        [Space]
        public GameObject RootGo;

        [Space]
        public CustomText LevelText;
        public CustomText LimitText;

        // PORTED_RVA: 0x4ca9b9c
        public InfoPanelContainer()
        {
        }
    }
}
