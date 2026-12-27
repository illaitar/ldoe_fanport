// PORTED_CLASS: Assets.Core.Game.Dialogs.ShipGacha.ShipGachaController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.SlotMachine;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachine;
using Assets.Core.Game.Shop.Controllers.Gacha.DotaGacha.DataProvider;
using Assets.Core.Game.Shop.Views.Packs;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Content;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountContainer;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ShipGacha
{
    public class ShipGachaController : ModalDialogController
    {
        [SerializeField]
        private ShipGachaContainer _container;

        private bool _isInstantShow;
        private IShopDotaGachaControllerProvider _dataProvider;
        private ISyncPriceAction _buyGachasAction;
        private IReward _buyGachasNextButtonReward;
        private IAmount _attemptsPoolAmount;
        private BattleUiController _battleUiController;
        private CameraMover _cameraMover;
        private ShipGachaDescription _viewDescription;
        private string _contentViewId;

        // PORTED_RVA: 0x4e29eb8
        protected override bool IsInstantShow => _isInstantShow;

        // PORTED_RVA: 0x4e29ec0
        protected override void OnShow()
        {
            _isInstantShow = GetParam("force_animation", false);
            _contentViewId = GetParam("content_view", "ship_gacha_dialog");
            InitControllers();
            AddListeners();
            _container.RewardsController.DrawRewards();
            _container.ButtonsController.UpdateView();
            _container.RemainingAttemptsController.UpdateView();
            _container.NpsTextBubble.SetTerm(_dataProvider.GachaViewDescription.Description);
            UpdateBackgroundGo(true);
            UpdateRewardsProbabilityState();
            SetUiVisible(false, !_isInstantShow);
            _cameraMover.MoveCameraToPosition(
                _viewDescription.CameraPosition,
                _viewDescription.CameraMiddlePosition,
                _viewDescription.CameraRotation,
                null,
                _isInstantShow);
        }

        // PORTED_RVA: 0x4e2a89c
        private void UpdateBackgroundGo(bool active)
        {
            if (_container.BackgroundGO != null)
            {
                _container.BackgroundGO.SetSafeActive(active);
            }
        }

        // PORTED_RVA: 0x4e2ac4c
        private void SetUiVisible(bool isVisible, bool withoutAnimation = false)
        {
            float time = 0f;
            if (!withoutAnimation)
            {
                time = isVisible
                    ? _cameraMover.ReturnDuration + 0.1f
                    : _cameraMover.MoveDuration - 0.1f;
            }

            _battleUiController.EnableUiAnimate(isVisible, time);
        }

        // PORTED_RVA: 0x4e2a174
        private void InitControllers()
        {
            ContentView contentView = _manager.References.ContentViews[_contentViewId];
            _viewDescription = new ShipGachaDescription(contentView.ParamsNode);
            _battleUiController = UiController as BattleUiController;
            BattleController battleController = (BattleController)SceneController;
            MoveCameraCurvesSo curves = _manager.LoadManager.GetLoader(LoaderType.Other).Get<MoveCameraCurvesSo>(_viewDescription.CurvesForMoveAddressable);
            _cameraMover = new CameraMover(battleController.CameraSystemController, curves);
            if (_manager.References.ShopPacks.TryGetValue(_viewDescription.ShopPackId, out ShopPackViewDescriptionBase pack))
            {
                _dataProvider = new ShopDotaGachaControllerProvider(_manager, ((ShopPackExternalItemViewDescription)pack).ItemId);
            }

            _buyGachasAction = _manager.References.SyncActions[_viewDescription.BuyGachasSyncActionId];
            _buyGachasNextButtonReward = _manager.References.Rewards[_viewDescription.BuyGachasNextButtonRewardId].Reward;
            _attemptsPoolAmount = _manager.References.Amounts[_viewDescription.AttemptsPoolAmountId].Amount;
            _container.RewardsController.Init(_manager, _dataProvider, _container.Items);
            _container.ButtonsController.Init(_manager, _dataProvider, _buyGachasAction, _buyGachasNextButtonReward, _viewDescription);
            _container.RemainingAttemptsController.Init(_manager, _dataProvider, _attemptsPoolAmount);
        }

        // PORTED_RVA: 0x4e2a6f0
        private void AddListeners()
        {
            _container.RewardsController.OnAnimationCompleted += OnAnimationCompleted;
            _container.ButtonsController.UserNeedMoreCoins += OnUserNeedMoreCoins;
            _container.ButtonsController.NextGachaSelected += OnNextGachaSelected;
            _dataProvider.Attach();
        }

        // PORTED_RVA: 0x4e2a934
        private void UpdateRewardsProbabilityState()
        {
            if (_container.RewardsProbabilityStateElement == null)
            {
                return;
            }

            if (_manager.References.Amounts.TryGetValue(_dataProvider.GachaViewDescription.RewardsProbabilityStateId, out IAmountContainer amountContainer))
            {
                int state = (int)amountContainer.Amount.Generate(_manager.Player, _manager.EntityContext.Arguments);
                _container.RewardsProbabilityStateElement.State = state;
            }
        }

        // PORTED_RVA: 0x4e2afcc
        private void OnAnimationCompleted()
        {
            _container.ButtonsController.OnOpenAnimationCompleted();
        }

        // PORTED_RVA: 0x4e2afec
        private void OnUserNeedMoreCoins()
        {
            Dictionary<string, object> param = new Dictionary<string, object>
            {
                { "category", "money" },
                // PORTED_RVA: 0x4e2b6b8
                { "action", new System.Action(() => OnShopHide(_manager)) }
            };
            _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
            ForceAnimationHide();
        }

        // PORTED_RVA: 0x4e2b1b8
        private void OnShopHide(GameManager manager)
        {
            Dictionary<string, object> param = new Dictionary<string, object>
            {
                { "content_view", "ship_gacha_dialog" },
                { "force_animation", true }
            };
            manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("ship_gacha", param));
        }

        // PORTED_RVA: 0x4e2b188
        private void ForceAnimationHide()
        {
            bool prevFastClose = IsFastClose;
            IsFastClose = true;
            Hide();
            IsFastClose = prevFastClose;
        }

        // PORTED_RVA: 0x4e2b360
        private void OnNextGachaSelected()
        {
            _container.RewardsController.DrawRewards();
        }

        // PORTED_RVA: 0x4e2b384
        private void RemoveListeners()
        {
            _container.RewardsController.OnAnimationCompleted -= OnAnimationCompleted;
            _container.ButtonsController.UserNeedMoreCoins -= OnUserNeedMoreCoins;
            _container.ButtonsController.NextGachaSelected -= OnNextGachaSelected;
            _dataProvider.Detach();
        }

        // PORTED_RVA: 0x4e2b52c
        protected override void OnHide()
        {
            DisposeControllers();
            RemoveListeners();
            UpdateBackgroundGo(false);
            SetUiVisible(true, IsFastClose);
            _cameraMover.ReturnCameraToOriginalPosition(null, IsFastClose);
        }

        // PORTED_RVA: 0x4e2b5e0
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4e2b57c
        private void DisposeControllers()
        {
            _container.RewardsController.Dispose();
            _container.ButtonsController.Dispose();
            _container.RemainingAttemptsController.Dispose();
        }

        // PORTED_RVA: 0x4e2b5f0
        protected override void OnDispose()
        {
            DisposeControllers();
            RemoveListeners();
            _cameraMover.Stop();
        }

        // PORTED_RVA: 0x4e2b61c
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4e2b6b0
        public ShipGachaController()
        {
        }
    }
}
