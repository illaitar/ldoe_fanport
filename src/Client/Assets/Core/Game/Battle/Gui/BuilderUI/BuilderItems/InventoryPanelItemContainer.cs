// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.InventoryPanelItemContainer
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems
{
    public class InventoryPanelItemContainer : MonoBehaviour
    {
        [Space]
        public GameObject RootGo;
        [Space]
        public Image Icon;
        public Image Background;
        public CustomText Count;
        [Space]
        public Button Button;

        // PORTED_RVA: 0x4cb9cb8
        public InventoryPanelItemContainer()
        {
        }
    }
}
