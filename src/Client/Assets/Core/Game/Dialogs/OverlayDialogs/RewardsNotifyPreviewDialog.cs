// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RewardsNotifyPreviewDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any.Addressable;
using Assets.Core.Factory;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Models.Content;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class RewardsNotifyPreviewDialog : OkNotifyDialog
    {
        [SerializeField]
        private RewardsNotifyPreviewContainer _container;

        private RewardCell _rewardCellPrefab;
        private readonly List<RewardCell> _rewardCells = new List<RewardCell>();
        private RewardsNotifyPreviewDescription _description;

        // PORTED_RVA: 0x4f185f4
        protected override void OnInit()
        {
            base.OnInit();
            _rewardCellPrefab = _manager.LoadManager.GetLoader(LoaderType.Other).GetComponent<RewardCell>("prefab_GeneralItemCell");
            _container.CloseButton.onClick.AddListener(OnConfirmButtonClick);
        }

        // PORTED_RVA: 0x4f186f0
        protected override void OnShow()
        {
            base.OnShow();
            string contentView = GetParam<string>("content_view");
            ContentView cv = _manager.References.ContentViews["reward_notify_preview"];
            _description = new RewardsNotifyPreviewDescription(cv.ParamsNode.GetNode(contentView));
            _container.Caption.text = LocalizationManager.GetTermTranslation(_description.Caption);
            _container.Description.text = LocalizationManager.GetTermTranslation(_description.Description);
            DrawRewards();
        }

        // PORTED_RVA: 0x4f188f4
        private void DrawRewards()
        {
            foreach (RewardCell cell in _container.Rewards)
            {
                cell.Hide();
            }

            IRewardInfo rewardInfo = FactoryManager.Factory.Build<IRewardInfo>(_description.Reward.Type, _manager, _description.Reward);
            List<SingleRewardInfo> infos = rewardInfo.GetInfo().ToList();

            for (int i = 0; i < infos.Count && i < _container.Rewards.Count; i++)
            {
                RewardCell cell = _container.Rewards[i];
                cell.Init(_manager, infos[i]);
                cell.Draw();
                _rewardCells.Add(cell);
            }

            for (int i = _container.Rewards.Count; i < infos.Count; i++)
            {
                RewardCell cell = Object.Instantiate(_rewardCellPrefab, _container.RewardsRoot);
                cell.Init(_manager, infos[i]);
                cell.Draw();
                _rewardCells.Add(cell);
            }

            _container.RewardsRoot.anchoredPosition = Vector2.zero;
        }

        // PORTED_RVA: 0x4f18f00
        private void InnerDispose()
        {
            foreach (RewardCell cell in _rewardCells)
            {
                cell.Dispose();
            }
        }

        // PORTED_RVA: 0x4f19034
        protected override void OnHide()
        {
            base.OnHide();
            InnerDispose();
        }

        // PORTED_RVA: 0x4f19050
        protected override void OnDispose()
        {
            base.OnDispose();
            _container.CloseButton.onClick.RemoveListener(OnConfirmButtonClick);
            InnerDispose();
        }

        // PORTED_RVA: 0x4f190ec
        public RewardsNotifyPreviewDialog()
        {
        }
    }
}
