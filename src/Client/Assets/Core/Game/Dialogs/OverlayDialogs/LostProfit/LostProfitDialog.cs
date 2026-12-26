// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.LostProfit.LostProfitDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.LostProfit
{
    public sealed class LostProfitDialog : ModalDialogController
    {
        public enum Result
        {
            Closed = 0,
            ClickedTakeUnclaimedRewards = 1,
            ClickedBuyPremium = 2,
        }

        [SerializeField]
        private LostDialogContainer _container;

        private IList<SingleRewardInfo> _freeRewardsInfo;
        private IList<SingleRewardInfo> _premiumRewardsInfo;
        private bool _isPlayerPremium;
        private int _vipPoints;
        private IList<LostProfitRewardCell> _freeRewardCells;
        private IList<LostProfitRewardCell> _premiumRewardCells;
        private Awaiter<(bool, object)> _resultAwaiter;

        // PORTED_RVA: 0x4f80684
        protected override void OnInit()
        {
            base.OnInit();
            _container.ClaimRewardsButton.onClick.AddListener(OnClaimRewardsButtonClick);
            _container.BuyPremiumButton.onClick.AddListener(OnBuyPremiumClick);
        }

        // PORTED_RVA: 0x4f80788
        protected override void OnSetupParams()
        {
            _resultAwaiter = new Awaiter<(bool, object)>();
            _freeRewardsInfo = GetParam<IList<SingleRewardInfo>>("free_level_reward_infos");
            _premiumRewardsInfo = GetParam<IList<SingleRewardInfo>>("premium_level_reward_infos");
            _isPlayerPremium = GetParam<bool>("is_player_premium");
            _vipPoints = GetParam<int>("vip_points");
        }

        // PORTED_RVA: 0x4f80928
        private void OnBuyPremiumClick()
        {
            _resultAwaiter.Complete((true, Result.ClickedBuyPremium));
            Hide();
        }

        // PORTED_RVA: 0x4f809f4
        protected override void OnShow()
        {
            base.OnShow();
            string title = _description.Params.GetString("title", string.Empty);
            GameObject rewardCellPrefab = _manager.LoadManager.GetLoader(LoaderType.Other).Get<GameObject>("prefab_LostProfitRewardCell");
            _container.SetTitle(title);
            _container.SetClaimWaitActive(false);
            _container.SetVipPoints(_vipPoints);
            DrawFreeRewards(rewardCellPrefab);
            DrawPremiumRewards(rewardCellPrefab);
        }

        // PORTED_RVA: 0x4f80d44
        protected override void OnHide()
        {
            base.OnHide();
            if (!_resultAwaiter.IsCompleted)
            {
                _resultAwaiter.Complete((false, Result.Closed));
            }

            DisposeRewards();
        }

        // PORTED_RVA: 0x4f80e24
        private void OnClaimRewardsButtonClick()
        {
            _container.SetClaimWaitActive(true);
            _resultAwaiter.Complete((true, Result.ClickedTakeUnclaimedRewards));
            Hide();
        }

        // PORTED_RVA: 0x4f80c50
        private void DrawPremiumRewards(GameObject rewardCellPrefab)
        {
            _premiumRewardCells = DrawRewards(_container.PremiumRewardsRootTransform, _premiumRewardsInfo, rewardCellPrefab, true);
            _container.SetPremiumRewardsScroll(_premiumRewardsInfo.Count > 6);
        }

        // PORTED_RVA: 0x4f80b5c
        private void DrawFreeRewards(GameObject rewardCellPrefab)
        {
            _freeRewardCells = DrawRewards(_container.FreeRewardsRootTransform, _freeRewardsInfo, rewardCellPrefab, false);
            _container.SetFreeRewardsScroll(_freeRewardsInfo.Count > 6);
        }

        // PORTED_RVA: 0x4f80f04
        private IList<LostProfitRewardCell> DrawRewards(Transform rewardsRootTransform, IList<SingleRewardInfo> rewardsInfo, GameObject rewardCellPrefab, bool isPremium)
        {
            return RewardsDrawer.CreateAndDrawRewards<LostProfitRewardCell>(
                _manager,
                rewardsInfo,
                rewardsRootTransform,
                new Right<string, GameObject>(rewardCellPrefab),
                (rewardCell, _) =>
                {
                    rewardCell.SetPremiumState(isPremium);
                    rewardCell.SetLockState(isPremium, _isPlayerPremium, false);
                });
        }

        // PORTED_RVA: 0x4f80e20
        private void InnerDispose()
        {
        }

        // PORTED_RVA: 0x4f81064
        private void DisposeRewards()
        {
            if (_freeRewardCells != null)
            {
                foreach (LostProfitRewardCell cell in _freeRewardCells)
                {
                    cell.Dispose();
                    Object.Destroy(cell.gameObject);
                }

                _freeRewardCells.Clear();
            }

            if (_premiumRewardCells != null)
            {
                foreach (LostProfitRewardCell cell in _premiumRewardCells)
                {
                    cell.Dispose();
                    Object.Destroy(cell.gameObject);
                }

                _premiumRewardCells.Clear();
            }
        }

        // PORTED_RVA: 0x4f81690
        protected override void OnNativeReturn()
        {
            if (IsShow)
            {
                Hide();
            }
        }

        // PORTED_RVA: 0x4f81698
        public override void Dispose()
        {
            base.Dispose();
            _container.ClaimRewardsButton.onClick.RemoveListener(OnClaimRewardsButtonClick);
            _container.BuyPremiumButton.onClick.RemoveListener(OnBuyPremiumClick);
            DisposeRewards();
        }

        // PORTED_RVA: 0x4f817a4
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return _resultAwaiter;
        }
    }
}
