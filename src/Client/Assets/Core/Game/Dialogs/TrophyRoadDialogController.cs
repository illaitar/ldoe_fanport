// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Common.ReactCore;
using Common.ReactCoreExtensions.Controllers;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class TrophyRoadDialogController : ControllersGroupController
    {
        private readonly GameManager _manager;
        private readonly TrophyRoadDialogModel _model;
        private readonly NewTrophyRoadDialogContainer _view;

        // PORTED_RVA: 0x4da8a5c
        public TrophyRoadDialogController(GameManager manager, TrophyRoadDialogModel model, NewTrophyRoadDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x4da8abc
        protected override IEnumerable<IController> CreateControllers()
        {
            yield return new MainUiHideController(_manager);
            yield return new FullFrameModeController(_manager.ModelView.UiFrameModelView);
            yield return new LongScreenClassController(_manager.ScreenResolutionScaler, _view.Root, "tr-dialog--long-screen");
            yield return new TrophyRoadContentScaleController(_model, _view.ContentBand, _view.ContentViewport);
            yield return new TrophyRoadChapterExpandController(_model, _view);
            yield return new TrophyRoadChapterAlignController(_model, _view);
            yield return new TrophyRoadChaptersController(_manager, _model, _view);
            yield return new TrophyRoadButtonsController(_manager, _view);
            yield return new UiElementRegistrationController(_manager.ModelView.UiToolkitElements, "tutorial_take_all_trophy_road_button", _view.ClaimAllButton);
            yield return new TrophyRoadTabsController(_manager, _model, _view);
            yield return new TrophyRoadTabSelectionController(_manager, _model);
            yield return new TrophyRoadInitialSectionController(_manager, _model);
            yield return new TrophyRoadOpenAnalyticsController(_manager, _model.DialogDescription.Id);
        }
    }
}
