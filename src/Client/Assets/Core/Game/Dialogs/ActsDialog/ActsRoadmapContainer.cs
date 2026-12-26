// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.ActsRoadmapContainer
using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog
{
    public sealed class ActsRoadmapContainer : ExpandingActsItemContainer
    {
        [SerializeField]
        private Localize _titleText;
        [SerializeField]
        private Localize _smallTitle;
        [Space]
        [SerializeField]
        private List<RoadmapItemContainer> _itemContainers;
        [Space]
        [SerializeField]
        private RoadmapTooltipContainer _tooltipContainer;
        [SerializeField]
        private CanvasGroup _canvasGroup;

        // PORTED_RVA: 0x52d9788
        public List<RoadmapItemContainer> ItemContainers => _itemContainers;

        // PORTED_RVA: 0x52d9790
        public RoadmapTooltipContainer TooltipContainer => _tooltipContainer;

        // PORTED_RVA: 0x52d9798
        public Localize TitleText => _titleText;

        // PORTED_RVA: 0x52d97a0
        public Localize SmallTitleText => _smallTitle;

        // PORTED_RVA: 0x52d97a8
        public void SetMapInteractable(bool value)
        {
            _canvasGroup.interactable = value;
        }

        // PORTED_RVA: 0x52d97c4
        public ActsRoadmapContainer()
        {
        }
    }
}
