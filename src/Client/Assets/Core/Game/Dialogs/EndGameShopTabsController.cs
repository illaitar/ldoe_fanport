// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopTabsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager;
using Common.ReactCore;
using Common.ReactCoreExtensions.Controllers;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopTabsController : ControllersGroupController
    {
        private readonly GameManager _manager;
        private readonly EndGameShopDialogModel _model;
        private readonly NewEndGameShopDialogContainer _view;

        // PORTED_RVA: 0x4d638ec
        public EndGameShopTabsController(
            GameManager manager,
            EndGameShopDialogModel model,
            NewEndGameShopDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x4d6de20
        protected override IEnumerable<IController> CreateControllers()
        {
            if (_view.TabTemplate == null || _view.BottomPanel == null)
            {
                yield break;
            }

            foreach (EndGameShopCategoryDescription category in _model.ShopDescription.Categories.Values)
            {
                yield return new EndGameShopTabController(_manager, _model, category, GetTabView(), _view.TabStock);
            }
        }

        // PORTED_RVA: 0x4d6ded4
        private EndGameShopTabContainer GetTabView()
        {
            if (_view.TabStock.Count == 0)
            {
                return UiToolkitViewUtils.Clone<EndGameShopTabContainer>(_view.TabTemplate, _view.BottomPanel);
            }

            EndGameShopTabContainer tabView = _view.TabStock.Pop();
            _view.BottomPanel.Add(tabView);
            return tabView;
        }
    }
}
