// PORTED_CLASS: Assets.Core.Game.Shop.RewardInfo.ActsDialogRewardCell
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Shop.RewardInfo
{
    public sealed class ActsDialogRewardCell : RewardCell
    {
        private ActsDialogRewardCellContainer _actsDialogContainer;

        // PORTED_RVA: 0x48c3e74
        protected override void OnInit()
        {
            _actsDialogContainer = _container as ActsDialogRewardCellContainer;
        }

        // PORTED_RVA: 0x48c3f30
        public void SetStatusState(int state)
        {
            if (_actsDialogContainer != null && _actsDialogContainer.RewardStatusState != null)
            {
                _actsDialogContainer.RewardStatusState.State = state;
            }
        }

        // PORTED_RVA: 0x48c3f58
        public ActsDialogRewardCell()
        {
        }
    }
}
