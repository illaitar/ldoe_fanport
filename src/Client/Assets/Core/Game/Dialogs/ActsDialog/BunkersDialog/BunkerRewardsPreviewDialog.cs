// PORTED_CLASS: Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog.BunkerRewardsPreviewDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Framework.Legacy.Core.Awaiter;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.ActsDialog.BunkersDialog
{
    public class BunkerRewardsPreviewDialog : ModalDialogController
    {
        [SerializeField]
        private Transform _cellsParent;
        [SerializeField]
        private CustomText _title;
        [SerializeField]
        private CustomText _description;
        [SerializeField]
        private CustomText _rareLabel;
        [SerializeField]
        private StateCustomTextColor _rareState;

        private List<RewardCell> _rewardControllers;

        // PORTED_RVA: 0x52f570c
        protected override void OnShow()
        {
            _title.text = GetParam<string>("title");
            _description.text = GetParam<string>("description");
            _rareLabel.text = GetParam<string>("rare_label");
            _rareState.State = GetParam<int>("rare_state");
            IRewardInfo rewardInfo = GetParam<IRewardInfo>("reward_info");
            List<SingleRewardInfo> rewards = global::RewardInfoCalculator.GetInfo(rewardInfo, false).ToList();
            _rewardControllers = new List<RewardCell>(rewards.Count);
            RewardCell prefab = _manager.LoadManager.GetLoader(LoaderType.Other)
                .Get<GameObject>(GetParam<string>("cell_prefab_addressable"))
                .GetComponent<RewardCell>();
            foreach (SingleRewardInfo reward in rewards)
            {
                RewardCell cell = Instantiate(prefab, _cellsParent);
                cell.Init(_manager, reward);
                cell.Draw();
                _rewardControllers.Add(cell);
            }
        }

        // PORTED_RVA: 0x52f5bf0
        private void InnerDispose()
        {
            foreach (RewardCell rewardController in _rewardControllers)
            {
                rewardController.Dispose();
                Destroy(rewardController.gameObject);
            }
            _rewardControllers.Clear();
        }

        // PORTED_RVA: 0x52f5da4
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x52f5db4
        protected override void OnDispose()
        {
            base.OnDispose();
            InnerDispose();
        }

        // PORTED_RVA: 0x52f5dd0
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x52f5e64
        public BunkerRewardsPreviewDialog()
        {
        }
    }
}
