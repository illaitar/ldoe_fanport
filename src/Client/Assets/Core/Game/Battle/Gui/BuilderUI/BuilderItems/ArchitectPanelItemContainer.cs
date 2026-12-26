// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems.ArchitectPanelItemContainer
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.BuilderItems
{
    public class ArchitectPanelItemContainer : MonoBehaviour, IStackPricesContainer
    {
        [Space]
        public GameObject RootGo;
        [Space]
        public GameObject CostPanelGo;
        [SerializeField]
        private List<ArchitectPriceContainer> _prices;
        [Space]
        public Image Icon;
        public Localize Name;
        [Space]
        public Button Button;
        [Space]
        public StateGroup SelectItemState;

        // PORTED_RVA: 0x4cb5454
        public IList<ArchitectPriceContainer> Prices => _prices;

        // PORTED_RVA: 0x4cb545c
        public ArchitectPanelItemContainer()
        {
        }
    }
}
