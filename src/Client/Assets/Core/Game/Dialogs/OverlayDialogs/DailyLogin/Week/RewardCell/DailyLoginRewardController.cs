// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.Week.RewardCell.DailyLoginRewardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.Week.RewardCell
{
    public class DailyLoginRewardController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.Week.RewardCell.DailyLoginRewardContainer _container;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.DailyLogin.DailyLoginDialogItemDescription _description;
        private bool _isClaimingAnimation;
        private global::Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.DailyLoginModel _model;

        // PORTED_RVA: 0x4f9e590
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.DailyLogin.DailyLoginDialogItemDescription description)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            _model = _manager.Player.DailyLogin;
            _description = description;
            _isClaimingAnimation = false;
            UpdateView();
            _model.RewardClaimed += OnRewardClaimed;
            _model.CheckedDaysIncreased += OnCheckedDaysIncreased;
            _model.PeriodChanged += OnPeriodChanged;
        }

        // PORTED_RVA: 0x4f9e9e4
        private void OnPeriodChanged()
        {
            UpdateState();
        }

        // PORTED_RVA: 0x4f9ece8
        private void OnCheckedDaysIncreased()
        {
            UpdateState();
        }

        // PORTED_RVA: 0x4f9e998
        private void UpdateView()
        {
            UpdateState();
            UpdateRewardCell();
            UpdateDayText();
            _container.SetTypeState(_description.CellTypeState);
        }

        // PORTED_RVA: 0x4f9ef10
        private void UpdateDayText()
        {
            _container.SetDayText(_description.DayAmount.ToString());
        }

        // PORTED_RVA: 0x4f9ecec
        private void UpdateRewardCell()
        {
            global::Assets.Core.Game.Shop.RewardInfo.IRewardInfo rewardInfo = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Game.Shop.RewardInfo.IRewardInfo>(
                _description.Reward.Type,
                new object[] { _manager, _description.Reward });
            global::Assets.Core.Game.Shop.RewardInfo.SingleRewardInfo info = rewardInfo.GetInfo().First();
            _container.RewardCell.Init(_manager, info);
            _container.RewardCell.Draw();
        }

        // PORTED_RVA: 0x4f9e9e8
        private void UpdateState()
        {
            bool adsAvailable = _manager.References.Actions.TryGetValue(_model.ViewDescription.AdsActionId, out global::Assets.Core.Models.Actions.IActionDescription adsAction) &&
                                adsAction.Check(_manager.Player, null);
            bool skipOnlyForAds = _model.CurrentSetList.SkipOnlyForAds;
            int dayAmount = _description.DayAmount;
            int nextDay = _model.CheckedDaysCount + 1;
            if (!skipOnlyForAds && dayAmount == nextDay)
            {
                skipOnlyForAds = _model.HaveAdsSkip();
            }
            if (_description.IsClaimed(_model.ClaimedRewardsCount))
            {
                _container.SetState(3);
                return;
            }
            if (_description.IsActive(_model.CheckedDaysCount))
            {
                _container.SetState(1);
                return;
            }
            if ((adsAvailable || !skipOnlyForAds) && _description.DayAmount <= _model.GetCurrentIntervalNumber())
            {
                _container.SetState(skipOnlyForAds ? 4 : 5);
                _container.SetBuyIconState(dayAmount == nextDay);
                return;
            }
            _container.SetState(0);
        }

        // PORTED_RVA: 0x4f9ef64
        private void InnerStopAnimations()
        {
            if (!InitedController)
            {
                return;
            }
            StopAllCoroutines();
            StopClaimingAnimation();
        }

        // PORTED_RVA: 0x4f9ef8c
        private void StopClaimingAnimation()
        {
            if (_isClaimingAnimation)
            {
                global::Assets.Core.Extensions.AnimationExtension.PlayEndFrame(_container.ClaimAnimation);
                _isClaimingAnimation = false;
            }
        }

        // PORTED_RVA: 0x4f9efc0
        private global::System.Collections.IEnumerator ClaimRewardAnimation()
        {
            global::Assets.Core.Extensions.AnimationExtension.PlayFromStart(_container.ClaimAnimation);
            _isClaimingAnimation = true;
            yield return global::Assets.Core.Extensions.AnimationExtension.WaitForPlaying(_container.ClaimAnimation);
            _isClaimingAnimation = false;
            UpdateState();
        }

        // PORTED_RVA: 0x4f9f054
        private void OnRewardClaimed(global::Assets.Core.Models.DailyLogin.DailyLoginDialogItemDescription rewardDescription)
        {
            if (InitedController && _description == rewardDescription)
            {
                StartCoroutine(ClaimRewardAnimation());
            }
        }

        // PORTED_RVA: 0x4f9f094
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            _model.RewardClaimed -= OnRewardClaimed;
            _model.CheckedDaysIncreased -= OnCheckedDaysIncreased;
            _model.PeriodChanged -= OnPeriodChanged;
            InnerStopAnimations();
            _container.RewardCell.Dispose();
        }

        // PORTED_RVA: 0x4f9f210
        public DailyLoginRewardController()
        {
        }
    }
}
