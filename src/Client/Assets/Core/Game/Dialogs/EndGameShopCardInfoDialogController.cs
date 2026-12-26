// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopCardInfoDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Client.UI.Common.RewardCustomStats;
using Common.ReactCore;
using Common.ReactCoreExtensions.Controllers;
using UnityEngine;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopCardInfoDialogController : ControllersGroupController
    {
        private static readonly string[] PreviewStateNames = new string[]
        {
            "char",
            "bike",
            "puppy",
            "furniture",
            "weapon",
            "dog-equipment",
            "atv"
        };

        private readonly GameManager _manager;
        private readonly EndGameShopCardInfoDialogModel _model;
        private readonly EndGameShopCardInfoContainer _view;

        // PORTED_RVA: 0x4d566b0
        public EndGameShopCardInfoDialogController(GameManager manager, EndGameShopCardInfoDialogModel model, EndGameShopCardInfoContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x4d56710
        protected override IEnumerable<IController> CreateControllers()
        {
            SingleRewardInfo rewardInfo = _model.Payment.GetRewardInfo().GetInfo().First();
            yield return new LongScreenClassController(_manager.ScreenResolutionScaler, _view, "egs-card-info--long-screen");
            yield return new UiToolkitDialogTweenController(_model, _view.Animations, "open", "hide");
            yield return new UiToolkitFitScaleController(_view.WindowArea, _view.Window, new Vector2(1334f, 554f));
            yield return new EndGameShopCurrencyController(_manager, _model.ShopDescription.CurrencyResource, _view.CurrencyClickArea, _view.CurrencyCount, _view.Currency);
            yield return new RewardCustomStatsController(_manager, _view.Stats, rewardInfo, _model.Slot.Description.Stats, new StatsViewSettings(true, true), _model.ShopDescription.WeaponStatsToDraw);
            yield return new EndGameShopCardInfoViewController(_manager, _model, _view, rewardInfo);
            UiToolkitViewUtils.SetDisplayed(_view.Preview3d, false);
            string rewardId = rewardInfo.Id;
            yield return new UiToolkitRewardPreviewController(
                _manager,
                "prefab_EndGameShopPreviewRigCardInfo",
                _view.RewardPreview,
                _view.PreviewTexture,
                _view.PreviewImageRoot,
                _view.PreviewImage,
                _view.PreviewAmount,
                rewardInfo,
                _model.ShopDescription.RewardsImages,
                "end_game_shop_card_info",
                true,
                _view.Rotator,
                null,
                SetPreviewState,
                state => _view.GetPreviewScale(state, rewardId),
                null,
                _view.PreviewLoading,
                state => _view.GetPreviewPosition(state, rewardId));
        }

        // PORTED_RVA: 0x4d567c4
        private void SetPreviewState(int state)
        {
            for (int i = 0; i < PreviewStateNames.Length; i++)
            {
                _view.RewardPreview?.EnableInClassList("egs-card-info__reward-preview--" + PreviewStateNames[i], i == state);
            }
        }
    }
}
