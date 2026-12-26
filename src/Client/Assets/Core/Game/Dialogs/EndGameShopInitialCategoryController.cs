// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopInitialCategoryController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Linq;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopInitialCategoryController : IController
    {
        private readonly EndGameShopDialogModel _model;

        // PORTED_RVA: 0x4d6394c
        public EndGameShopInitialCategoryController(EndGameShopDialogModel model)
        {
            _model = model;
        }

        // PORTED_RVA: 0x4d63f5c
        public void Activate()
        {
            _model.CategorySelection.Item = _model.ShopDescription.Categories.Values.FirstOrDefault();
        }

        // PORTED_RVA: 0x4d64004
        public void Deactivate()
        {
        }
    }
}
