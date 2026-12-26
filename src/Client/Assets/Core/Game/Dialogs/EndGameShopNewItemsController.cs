// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopNewItemsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.Store.EndGame;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopNewItemsController : IController
    {
        private readonly EndGameShopDialogModel _model;

        // PORTED_RVA: 0x4d63674
        public EndGameShopNewItemsController(EndGameShopDialogModel model)
        {
            _model = model;
        }

        // PORTED_RVA: 0x4d673b0
        public void Activate()
        {
            _model.NewItems.BeginVisit();
            foreach ((string itemKey, string categoryId) in EndGameShopNewItemsTracker.EnumerateItems(_model.ShopDescription))
            {
                bool isSoldOut = _model.Shop.GetSlot(itemKey).IsSoldOut;
                _model.NewItems.RegisterCurrentItem(itemKey, categoryId, isSoldOut);
            }
        }

        // PORTED_RVA: 0x4d676ec
        public void Deactivate()
        {
            _model.NewItems.CommitVisitedCategories();
        }
    }
}
