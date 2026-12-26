// PORTED_CLASS: Client.Game.Dialogs.OverlayDialogs.RewardsListDialog.RewardsListDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;

namespace Client.Game.Dialogs.OverlayDialogs.RewardsListDialog
{
    public class RewardsListDialog : ModalDialogController
    {
        [SerializeField]
        private RewardsListDialogContainer _container;
        private const string _rewardPrefab = "prefab_DropChancesItemCell";
        private List<RewardCell> _rewardControllers;

        // PORTED_RVA: 0x51243f0
        protected override void OnShow()
        {
            _container.Title.text = LocalizationManager.GetTermTranslation(GetParam<string>("title"));
            _container.Description.text = LocalizationManager.GetTermTranslation(GetParam<string>("description"));

            RewardCell prefab = _manager.LoadManager.GetLoader(LoaderType.Other).GetComponent<RewardCell>(_rewardPrefab);
            IEnumerable<SingleRewardInfo> rewardsInfo = GetParam<IEnumerable<SingleRewardInfo>>("rewards_info");

            _rewardControllers = new List<RewardCell>();
            foreach (SingleRewardInfo rewardInfo in rewardsInfo)
            {
                RewardCell cell = Object.Instantiate(prefab, _container.CellsParent);
                cell.Init(_manager, rewardInfo);
                cell.Draw();
                _rewardControllers.Add(cell);
            }
        }

        // PORTED_RVA: 0x51249c4
        protected override void OnNativeReturn()
        {
            CallBackgroundButtonClick();
        }

        // PORTED_RVA: 0x51249cc
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x5124a60
        protected override void OnDispose()
        {
            foreach (RewardCell rewardController in _rewardControllers)
            {
                rewardController.Dispose();
                Object.Destroy(rewardController.gameObject);
            }

            _rewardControllers.Clear();
        }

        // PORTED_RVA: 0x5124c14
        public RewardsListDialog()
        {
        }
    }
}
