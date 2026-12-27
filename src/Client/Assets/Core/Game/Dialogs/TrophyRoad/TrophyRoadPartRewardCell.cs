// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoad.TrophyRoadPartRewardCell
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.OverlayDialogs.TrophyRoad;
using Assets.Core.Game.Shop.RewardInfo;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.TrophyRoad
{
    public class TrophyRoadPartRewardCell : RewardCell
    {
        private enum LockIconState
        {
            Empty = 0,
            Lock = 1,
            Check = 2,
        }

        private enum CellActiveState
        {
            Inactive = 0,
            Active = 1,
        }

        private TrophyRoadRewardCellContainer _trophyRoadCellContainer;

        // PORTED_RVA: 0x4df30cc
        public RectTransform RectTransform => CachedTransform as RectTransform;

        // PORTED_RVA: 0x4df312c
        protected override void OnInit()
        {
            _trophyRoadCellContainer = _container as TrophyRoadRewardCellContainer;
        }

        // PORTED_RVA: 0x4df31e8
        public void SetCellState(TrophyRoadRewardCellState state)
        {
            switch (state)
            {
                case TrophyRoadRewardCellState.ClaimAvailable:
                    _trophyRoadCellContainer.CellActiveState.State = (int)CellActiveState.Active;
                    _trophyRoadCellContainer.Lock.State = (int)LockIconState.Empty;
                    break;
                case TrophyRoadRewardCellState.Locked:
                    _trophyRoadCellContainer.CellActiveState.State = (int)CellActiveState.Inactive;
                    _trophyRoadCellContainer.Lock.State = (int)LockIconState.Lock;
                    break;
                default:
                    _trophyRoadCellContainer.CellActiveState.State = (int)CellActiveState.Inactive;
                    _trophyRoadCellContainer.Lock.State = state == TrophyRoadRewardCellState.Claimed
                        ? (int)LockIconState.Check
                        : (int)LockIconState.Empty;
                    break;
            }
        }

        // PORTED_RVA: 0x4df32d0
        public TrophyRoadPartRewardCell()
        {
        }
    }
}
