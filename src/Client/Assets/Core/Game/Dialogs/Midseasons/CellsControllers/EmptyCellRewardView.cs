// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.CellsControllers.EmptyCellRewardView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Extensions;

namespace Assets.Core.Game.Dialogs.Midseasons.CellsControllers
{
    public sealed class EmptyCellRewardView : BaseRewardCellView<CellRewardItemContainer>
    {
        // PORTED_RVA: 0x4fc5440
        public EmptyCellRewardView(GameManager manager, CellRewardItemContainer container) : base(manager, container)
        {
        }

        // PORTED_RVA: 0x4fc54a0
        protected override void OnDraw()
        {
            _container.Root.SetSafeActive(false);
        }
    }
}
