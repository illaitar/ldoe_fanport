// PORTED_CLASS: Assets.Core.Game.Dialogs.Cats.Crossbreeding.CurtainPanelShowModel
using Assets.Core.Game.Dialogs.Cats.Playpen;
using Assets.Core.Game.Dialogs.Inventory.CatHouse;

namespace Assets.Core.Game.Dialogs.Cats.Crossbreeding
{
    // PORTED_RVA: 0x5293930
    // PORTED_RVA: 0x52939e0
    // PORTED_RVA: 0x5293ac8
    // PORTED_RVA: 0x5293c88
    // PORTED_RVA: 0x5293cc4
    // PORTED_RVA: 0x5293ce4
    // PORTED_RVA: 0x5293e8c
    // PORTED_RVA: 0x5293f14
    // PORTED_RVA: 0x52940cc
    // PORTED_RVA: 0x5294124
    public record CurtainPanelShowModel
    {
        // PORTED_RVA: 0x5293990, 0x5293998
        public IconState IconState { get; set; }

        // PORTED_RVA: 0x52939a0, 0x52939a8
        public string LabelTerm { get; set; }

        // PORTED_RVA: 0x52939b0, 0x52939b8
        public int CurrentSelected { get; set; }

        // PORTED_RVA: 0x52939c0, 0x52939c8
        public CatListFilter Filter { get; set; }

        // PORTED_RVA: 0x52939d0, 0x52939d8
        public int PositionState { get; set; }

        // PORTED_RVA: 0x528eef4
        public CurtainPanelShowModel(
            IconState IconState,
            string LabelTerm,
            int CurrentSelected = -1,
            CatListFilter Filter = null,
            int PositionState = 0)
        {
            this.IconState = IconState;
            this.LabelTerm = LabelTerm;
            this.CurrentSelected = CurrentSelected;
            this.Filter = Filter;
            this.PositionState = PositionState;
        }

        // PORTED_RVA: 0x5294188
        public void Deconstruct(
            out IconState IconState,
            out string LabelTerm,
            out int CurrentSelected,
            out CatListFilter Filter,
            out int PositionState)
        {
            IconState = this.IconState;
            LabelTerm = this.LabelTerm;
            CurrentSelected = this.CurrentSelected;
            Filter = this.Filter;
            PositionState = this.PositionState;
        }
    }
}
