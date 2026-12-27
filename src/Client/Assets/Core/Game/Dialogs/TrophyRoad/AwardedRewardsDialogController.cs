// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.AwardedRewardsDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.TrophyRoad
{
    public class AwardedRewardsDialogController : ModalDialogController
    {
        [SerializeField]
        private AwardedRewardsDialogContainer _container;
        private List<RewardCell> _rewardCells;
        private const string RewardCellPrefabAddressable = "prefab_GeneralItemCell";
        private Awaiter<ValueTuple<bool, object>> _resultAwaiter = new Awaiter<ValueTuple<bool, object>>();

        // PORTED_RVA: 0x4ded0d4
        protected override string AppearAnimation => "BattlePassRewardOpen";

        // PORTED_RVA: 0x4ded114
        protected override string HideAnimation => "BattlePassRewardClose";

        // PORTED_RVA: 0x4ded154
        protected override void OnInit()
        {
            base.OnInit();
            _rewardCells = new List<RewardCell>();
        }

        // PORTED_RVA: 0x4ded1dc
        protected override void OnShow()
        {
            base.OnShow();
            _resultAwaiter = new Awaiter<ValueTuple<bool, object>>();
            IReadOnlyList<SingleRewardInfo> rewards = GetParam<IReadOnlyList<SingleRewardInfo>>("rewards");
            string rewardCellPrefabAddressable = GetParam("reward_cell_prefab_addressable", string.Empty);
            BundleLoader loader = _manager.LoadManager.GetLoader(LoaderType.Other);
            RewardCell rewardCellPrefab = loader.GetComponent<RewardCell>(
                string.IsNullOrEmpty(rewardCellPrefabAddressable) ? RewardCellPrefabAddressable : rewardCellPrefabAddressable);
            _container.HeaderCaption.Term = GetParam("header_caption", "shop_battle_pass_seasons_rewards_name_dialog");
            _container.InboxTip.Term = GetParam("inbox_tip", "location_gacha_awarded_message");
            DrawRewards(rewards, rewardCellPrefab);
            _manager.SoundManager.PlaySound("sounds_ui_rewards_take_all");
        }

        // PORTED_RVA: 0x4ded474
        private void DrawRewards(IReadOnlyList<SingleRewardInfo> rewards, RewardCell rewardCellPrefab)
        {
            _container.RewardsState.State = RewardsDrawer.GetRewardsGridState(rewards.Count);
            foreach (SingleRewardInfo reward in rewards)
            {
                RewardCell cell = UnityEngine.Object.Instantiate(rewardCellPrefab, _container.RewardsRoot);
                cell.Init(_manager, reward);
                cell.Draw();
                _rewardCells.Add(cell);
            }
        }

        // PORTED_RVA: 0x4ded8d8
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4ded8e0
        private void InnerDispose()
        {
            foreach (RewardCell cell in _rewardCells)
            {
                cell.Dispose();
            }
        }

        // PORTED_RVA: 0x4deda14
        protected override void OnHide()
        {
            base.OnHide();
            _resultAwaiter.Complete((true, Unit.unit));
            InnerDispose();
        }

        // PORTED_RVA: 0x4dedaf0
        protected override IAwaiter<ValueTuple<bool, object>> GetResult()
        {
            return _resultAwaiter;
        }

        // PORTED_RVA: 0x4dedaf8
        public override void Dispose()
        {
            base.Dispose();
            InnerDispose();
        }

        // PORTED_RVA: 0x4dedb14
        public AwardedRewardsDialogController()
        {
        }
    }
}
