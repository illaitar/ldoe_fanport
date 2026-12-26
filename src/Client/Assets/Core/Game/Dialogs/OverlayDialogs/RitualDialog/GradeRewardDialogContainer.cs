// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.GradeRewardDialogContainer
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Craft.Controllers;
using Assets.Core.Game.Dialogs.Midseasons.CellsControllers;
using Assets.Core.Game.UI.State;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    internal sealed class GradeRewardDialogContainer : MonoBehaviour
    {
        [Space]
        [SerializeField]
        private Button _getFreeRewardButton;
        [SerializeField]
        private Button _getGradableRewardButton;
        [Space]
        [SerializeField]
        private Localize _localizeDescription;
        [SerializeField]
        private CustomText _priceAmountText;
        [SerializeField]
        private Image _resourcePriceIcon;
        [Space]
        [SerializeField]
        private List<SimpleCellRewardController> _bottomDefaultRewardCells;
        [SerializeField]
        private List<SimpleCellRewardController> _topDefaultRewardCell;
        [Space]
        [SerializeField]
        private List<SimpleCellRewardController> _topGradeRewardCell;
        [SerializeField]
        private List<SimpleCellRewardController> _bottomGradeRewardCells;
        [Space]
        [SerializeField]
        private LabelNotifyController _fullInventoryFreeNotifyController;
        [SerializeField]
        private LabelNotifyController _fullInventoryGradeNotifyController;
        [Space]
        [SerializeField]
        private StateElementBase _topRewardsState;

        // PORTED_RVA: 0x4f39ae8
        public StateElementBase TopRewardsState => _topRewardsState;

        // PORTED_RVA: 0x4f39af0
        public IList<SimpleCellRewardController> BottomDefaultRewardCells => _bottomDefaultRewardCells;

        // PORTED_RVA: 0x4f39af8
        public IList<SimpleCellRewardController> BottomGradeRewardCells => _bottomGradeRewardCells;

        // PORTED_RVA: 0x4f39b00
        public Button GetFreeRewardButton => _getFreeRewardButton;

        // PORTED_RVA: 0x4f39b08
        public Button GetGradableRewardButton => _getGradableRewardButton;

        // PORTED_RVA: 0x4f39b10
        public Localize LocalizeDescription => _localizeDescription;

        // PORTED_RVA: 0x4f39b18
        public CustomText PriceAmountText => _priceAmountText;

        // PORTED_RVA: 0x4f39b20
        public Image ResourcePriceIcon => _resourcePriceIcon;

        // PORTED_RVA: 0x4f39b28
        public LabelNotifyController FreeNotifyController => _fullInventoryFreeNotifyController;

        // PORTED_RVA: 0x4f39b30
        public LabelNotifyController GradeNotifyController => _fullInventoryGradeNotifyController;

        // PORTED_RVA: 0x4f39b38
        public IList<SimpleCellRewardController> TopDefaultRewardCells => _topDefaultRewardCell;

        // PORTED_RVA: 0x4f39b40
        public IList<SimpleCellRewardController> TopGradeRewardCells => _topGradeRewardCell;

        // PORTED_RVA: 0x4f394a4
        public void DisposeViewItems()
        {
            foreach (SimpleCellRewardController cell in _bottomDefaultRewardCells)
            {
                cell.Dispose();
            }

            foreach (SimpleCellRewardController cell in _bottomGradeRewardCells)
            {
                cell.Dispose();
            }
        }

        // PORTED_RVA: 0x4f39b48
        public GradeRewardDialogContainer()
        {
        }
    }
}
