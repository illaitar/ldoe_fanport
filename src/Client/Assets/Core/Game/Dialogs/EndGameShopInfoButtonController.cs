// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopInfoButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopInfoButtonController : IController
    {
        private readonly GameManager _manager;
        private readonly NewEndGameShopDialogContainer _view;

        // PORTED_RVA: 0x4d638a8
        public EndGameShopInfoButtonController(GameManager manager, NewEndGameShopDialogContainer view)
        {
            _manager = manager;
            _view = view;
        }

        // PORTED_RVA: 0x4d63bac
        public void Activate()
        {
            if (_view.InfoButton != null)
            {
                _view.InfoButton.clicked += OnClicked;
            }
        }

        // PORTED_RVA: 0x4d63d0c
        public void Deactivate()
        {
            if (_view.InfoButton != null)
            {
                _view.InfoButton.clicked -= OnClicked;
            }
        }

        // PORTED_RVA: 0x4d63dc0
        private void OnClicked()
        {
            Dictionary<string, object> dialogParams = new Dictionary<string, object>();
            dialogParams.Add("content_view", "end_game_shop_tutorial");
            dialogParams.Add("analytics_category", "endgame_shop");
            _manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("tutorial_dialog", dialogParams));
        }
    }
}
