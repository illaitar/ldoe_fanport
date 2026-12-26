// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.BuildPanelItemContainer
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems
{
    public class BuildPanelItemContainer : MonoBehaviour
    {
        [Space]
        public GameObject RootGo;
        [Space]
        public GameObject CostPanelGo;
        public Image ResourceIcon;
        public CustomText ResourceAmount;
        [Space]
        public Image Icon;
        public Image Background;
        [Space]
        public Button Button;

        // PORTED_RVA: 0x4cb709c
        public BuildPanelItemContainer()
        {
        }
    }
}
