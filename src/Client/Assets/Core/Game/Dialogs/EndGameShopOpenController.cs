// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopOpenController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Manager;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopOpenController : IController
    {
        private readonly GameManager _manager;
        private readonly EndGameShopDialogModel _model;

        // PORTED_RVA: 0x4d63630
        public EndGameShopOpenController(GameManager manager, EndGameShopDialogModel model)
        {
            _manager = manager;
            _model = model;
        }

        // PORTED_RVA: 0x4d67710
        public void Activate()
        {
            _model.Shop.TryToRedeliver(_manager);
            _manager.AnalyticsManager.CustomTrack(true, true, "endgame_shop", "shop_open", "window_open", 1, "end_game_shop_dialog");
            _model.ShopDescription.OpenDialogReward.Award(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4d678c0
        public void Deactivate()
        {
            _manager.ModelView.TooltipModelView.HideTooltip();
        }
    }
}
