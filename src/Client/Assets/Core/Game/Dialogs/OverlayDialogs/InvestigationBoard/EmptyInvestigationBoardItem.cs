// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.EmptyInvestigationBoardItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard
{
    public class EmptyInvestigationBoardItem : IInvestigationBoardItem
    {
        public InvestigationBoardItemContainer ItemContainer { get; protected set; }

        // PORTED_RVA: 0x4f84e9c
        public EmptyInvestigationBoardItem(InvestigationBoardItemContainer itemContainer)
        {
            ItemContainer = itemContainer;
        }

        // PORTED_RVA: 0x4f84ecc
        public void UpdateSelection(IInvestigationBoardItem currentSelection)
        {
            ItemContainer.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4f84eec
        public void SetupView()
        {
            ItemContainer.Root.SetSafeActive(false);
        }
    }
}
