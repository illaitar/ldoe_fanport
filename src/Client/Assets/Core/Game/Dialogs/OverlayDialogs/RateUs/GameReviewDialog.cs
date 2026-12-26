// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RateUs.GameReviewDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RateUs
{
    public class GameReviewDialog : YesNowNotifyDialog
    {
        public List<GameReviewItemController> Items;
        private readonly Selection<GameReviewItemController> _selection = new Selection<GameReviewItemController>();

        // PORTED_RVA: 0x4f6dd94
        protected override void OnInit()
        {
            base.OnInit();
            BackgroundButton.interactable = false;
        }

        // PORTED_RVA: 0x4f6ddc0
        protected override void OnShow()
        {
            base.OnShow();
            for (int i = 0; i < Items.Count; i++)
            {
                Items[i].Init(i + 1, _selection);
            }

            _selection.Selected += OnSelected;
            _selection.Item = null;
        }

        // PORTED_RVA: 0x4f6dfcc
        private void OnSelected(Selection<GameReviewItemController> self, GameReviewItemController olditem, GameReviewItemController newitem)
        {
            ConfirmButton.interactable = newitem != null;
        }

        // PORTED_RVA: 0x4f6e050
        protected override void OnHide()
        {
            base.OnHide();
            _manager.AnalyticsManager.SendRateUsQuestions(_selection.Item != null ? _selection.Item.Id : 0);
            InnerDispose();
        }

        // PORTED_RVA: 0x4f6e118
        private void InnerDispose()
        {
            if (_selection != null)
            {
                _selection.Selected -= OnSelected;
            }

            foreach (GameReviewItemController item in Items)
            {
                item.Dispose();
            }
        }

        // PORTED_RVA: 0x4f6e2c4
        private void OnDisable()
        {
            if (IsShow)
            {
                InnerDispose();
            }
        }

        // PORTED_RVA: 0x4f6e2d4
        public GameReviewDialog()
        {
        }
    }
}
