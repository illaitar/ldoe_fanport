// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RateUs.RateUsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager.ModelViews;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RateUs
{
    public class RateUsDialog : YesNowNotifyDialog
    {
        public List<RateUsStarController> Stars;
        private readonly Selection<RateUsStarController> _selection = new Selection<RateUsStarController>();

        // PORTED_RVA: 0x4f6e4fc
        protected override void OnInit()
        {
            base.OnInit();
            BackgroundButton.interactable = false;
        }

        // PORTED_RVA: 0x4f6e528
        protected override void OnShow()
        {
            base.OnShow();
            _manager.Player.Resources["rate_us_shown"].SetAmount(1d);
            for (int i = 0; i < Stars.Count; i++)
            {
                Stars[i].Init(i + 1, _selection);
            }

            _selection.Selected += OnSelected;
            _selection.Item = null;
        }

        // PORTED_RVA: 0x4f6e854
        private void OnSelected(Selection<RateUsStarController> self, RateUsStarController olditem, RateUsStarController newitem)
        {
            ConfirmButton.interactable = newitem != null;
        }

        // PORTED_RVA: 0x4f6e8d8
        protected override async void OnConfirmButtonClick()
        {
            base.OnConfirmButtonClick();
            int starsCount = _selection.Item != null ? _selection.Item.Id : 0;
            if (starsCount > 4)
            {
                await StoreAppLauncher.OpenAppInStoreAsync(StoreAppLauncher.GetAppUrl(StoreAppLauncher.UrlType.Instant, _manager.ConnectionInfo));
            }
            else
            {
                _manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("open_discord", new Dictionary<string, object>
                {
                    { "stars_count", starsCount }
                }));
            }

            _manager.AnalyticsManager.SendRateUsStars(starsCount);
        }

        // PORTED_RVA: 0x4f6e97c
        protected override void OnHide()
        {
            base.OnHide();
            InnerDispose();
        }

        // PORTED_RVA: 0x4f6e998
        private void InnerDispose()
        {
            StopAllCoroutines();
            if (_selection != null)
            {
                _selection.Selected -= OnSelected;
            }

            foreach (RateUsStarController star in Stars)
            {
                star.Dispose();
            }
        }

        // PORTED_RVA: 0x4f6eb50
        private void OnDisable()
        {
            if (IsShow)
            {
                InnerDispose();
            }
        }

        // PORTED_RVA: 0x4f6eb60
        public RateUsDialog()
        {
        }
    }
}
