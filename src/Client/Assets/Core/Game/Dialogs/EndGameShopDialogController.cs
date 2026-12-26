// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Manager;
using Common.ReactCore;
using Common.ReactCoreExtensions.Controllers;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopDialogController : ControllersGroupController
    {
        private readonly GameManager _manager;
        private readonly EndGameShopDialogModel _model;
        private readonly NewEndGameShopDialogContainer _view;

        // PORTED_RVA: 0x4d62f1c
        public EndGameShopDialogController(GameManager manager, EndGameShopDialogModel model, NewEndGameShopDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x4d62f7c
        protected override IEnumerable<IController> CreateControllers()
        {
            yield return new MainUiHideController(_manager);
            yield return new UiCameraHideController(_manager);
            yield return new FullFrameModeController(_manager.ModelView.UiFrameModelView);
            yield return new LongScreenClassController(_manager.ScreenResolutionScaler, _view.Root, EndGameShopViewNames.LongScreenClass);
            yield return new EndGameShopOpenController(_manager, _model);
            yield return new EndGameShopNewItemsController(_model);
            yield return new EndGameShopCurrencyController(_manager, _model.ShopDescription.CurrencyResource, _view.CurrencyClickArea, _view.CurrencyCount, _view.Currency);
            yield return new EndGameShopInfoButtonController(_manager, _view);
            yield return new EndGameShopCategoryController(_manager, _model, _view);
            yield return new EndGameShopTabsController(_manager, _model, _view);
            yield return new EndGameShopBannersController(_manager, _model, _view);
            yield return new EndGameShopBlocksController(_manager, _model, _view);
            yield return new EndGameShopCardsFitController(_view);
            yield return new EndGameShopInitialCategoryController(_model);
        }
    }
}
