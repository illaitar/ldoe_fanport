// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.BattlePassChooseOneRewardCell
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;

namespace Assets.Core.Game.Shop.RewardInfo
{
    [RequireComponent(typeof(BattlePassChooseOneRewardCellContainer))]
    public class BattlePassChooseOneRewardCell : RewardCell
    {
        private BattlePassChooseOneRewardCellContainer _battlePassChooseOneContainer;

        // PORTED_RVA: 0x48c42c4
        // PORTED_RVA: 0x48c42cc
        public int Index { get; private set; }

        // PORTED_RVA: 0x48c42d4
        protected override void OnInit()
        {
            base.OnInit();
            _battlePassChooseOneContainer = _container as BattlePassChooseOneRewardCellContainer;
        }

        // PORTED_RVA: 0x48c439c
        public void Setup(int index)
        {
            Index = index;
        }

        // PORTED_RVA: 0x48c43a4
        public void SetSelected(bool isSelected)
        {
            _battlePassChooseOneContainer.SelectionState.State = isSelected ? 1 : 0;
        }

        // PORTED_RVA: 0x48c43d0
        public BattlePassChooseOneRewardCell()
        {
        }
    }
}
