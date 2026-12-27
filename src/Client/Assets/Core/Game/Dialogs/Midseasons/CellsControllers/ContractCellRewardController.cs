// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.CellsControllers.ContractCellRewardController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Midseasons.CellsControllers
{
    public sealed class ContractCellRewardController : BaseCellRewardItem<ContractCellRewardContainer>
    {
        // PORTED_RVA: 0x4fc5330
        public void UpdateStates(int premiumState, int conditionState)
        {
            if (_container == null)
            {
                return;
            }

            _container.GlowState.State = premiumState;
            _container.ConditionState.State = conditionState;
        }

        // PORTED_RVA: 0x4fc53f8
        public ContractCellRewardController()
        {
        }
    }
}
