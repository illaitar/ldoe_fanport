// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.Premium.PremiumRewardsListAdapter
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Com.ForbiddenByte.OSA.Core;
using Com.ForbiddenByte.OSA.CustomParams;
using Com.ForbiddenByte.OSA.DataHelpers;

namespace Assets.Core.Game.Dialogs.TrophyRoad.Premium
{
    public class PremiumRewardsListAdapter : OSA<BaseParamsWithPrefab, PremiumRewardsListItemViewHolder>
    {
        private const string _rewardCellPoolKey = "premium_reward_cell";
        private GameManager _manager;
        private SimpleDataHelper<PremiumRewardListItemModel> _data;
        private IList<PremiumRewardListItemModel> _pendingItems;
        private List<PremiumRewardCellPoolItem> _rewardsPool;
        private float _tooltipZOffset;
        private bool _hasPendingItems;

        // PORTED_RVA: 0x4e106b8
        // PORTED_RVA: 0x4e11164
        public event Action ItemsApplied;

        // PORTED_RVA: 0x4e11398
        protected override void OnEnable()
        {
            base.OnEnable();
            ApplyPendingItemsIfPossible();
        }

        // PORTED_RVA: 0x4e109c8
        public bool SetItems(GameManager manager, IList<PremiumRewardListItemModel> items, float tooltipZOffset)
        {
            _manager = manager;
            _tooltipZOffset = tooltipZOffset;
            _pendingItems = items;
            _hasPendingItems = true;
            return ApplyPendingItemsIfPossible();
        }

        // PORTED_RVA: 0x4e11200
        public void Clear()
        {
            _pendingItems = null;
            _hasPendingItems = false;
            foreach (PremiumRewardCellPoolItem item in _rewardsPool)
            {
                _manager.CacheManager.Release(item);
            }

            _rewardsPool.Clear();
        }

        // PORTED_RVA: 0x4e113e8
        private bool ApplyPendingItemsIfPossible()
        {
            if (!_hasPendingItems || !enabled || !gameObject.activeInHierarchy)
            {
                return false;
            }

            if (_data == null)
            {
                _data = new SimpleDataHelper<PremiumRewardListItemModel>(this);
            }

            if (!IsInitialized)
            {
                Init();
            }

            _data.ResetItems(_pendingItems);
            _pendingItems = null;
            _hasPendingItems = false;
            ItemsApplied?.Invoke();
            return true;
        }

        // PORTED_RVA: 0x4e11540
        protected override PremiumRewardsListItemViewHolder CreateViewsHolder(int itemIndex)
        {
            PremiumRewardsListItemViewHolder holder = new PremiumRewardsListItemViewHolder();
            PremiumRewardCellPoolItem poolItem = _manager.CacheManager.Take<PremiumRewardCellPoolItem>(CacheType.Object, _rewardCellPoolKey);
            poolItem.Init(_manager);
            _rewardsPool.Add(poolItem);
            holder.RewardCell = poolItem.RewardCell;
            holder.InitWithExistingRoot(poolItem.RewardCell.RectTransform, _Params.Content, itemIndex, true, true);
            return holder;
        }

        // PORTED_RVA: 0x4e116d0
        protected override void UpdateViewsHolder(PremiumRewardsListItemViewHolder viewHolder)
        {
            PremiumRewardListItemModel item = _data[viewHolder.ItemIndex];
            TrophyRoadPartRewardCell cell = viewHolder.RewardCell;
            if (!cell.InitedController)
            {
                cell.Init(_manager, item.RewardInfo);
            }
            else
            {
                cell.SetRewardInfo(item.RewardInfo);
            }

            cell.Draw();
            cell.SetCellState(item.CellState);
            cell.SetTooltipZOffset(_tooltipZOffset);
        }

        // PORTED_RVA: 0x4e117ac
        protected override void OnBeforeRecycleOrDisableViewsHolder(PremiumRewardsListItemViewHolder viewHolder, int newItemIndex)
        {
            base.OnBeforeRecycleOrDisableViewsHolder(viewHolder, newItemIndex);
        }

        // PORTED_RVA: 0x4e1180c
        public PremiumRewardsListAdapter()
        {
            _rewardsPool = new List<PremiumRewardCellPoolItem>();
        }
    }
}
