// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.InvestigationItemViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard
{
    public abstract class InvestigationItemViewDescription : Description
    {
        // PORTED_RVA: 0x4f8ba24
        public int CardViewState { get; }

        // PORTED_RVA: 0x4f8ba2c
        public int BoardItemViewState { get; }

        // PORTED_RVA: 0x4f8ba34
        public int ChristmasViewState { get; }

        // PORTED_RVA: 0x4f8ba3c
        public int FractionViewState { get; }

        // PORTED_RVA: 0x4f8ba44
        public string DescriptionTerm { get; }

        // PORTED_RVA: 0x4f8ba4c
        public string NameTerm { get; }

        // PORTED_RVA: 0x4f8ba54
        public string BoardNameTerm { get; }

        // PORTED_RVA: 0x4f8ba5c
        public string SelfSelectionSound { get; }

        // PORTED_RVA: 0x4f8ba64
        protected InvestigationItemViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CardViewState = descrNode.GetInt("card_view_state", 0);
            BoardItemViewState = descrNode.GetInt("board_item_view_state", 0);
            ChristmasViewState = descrNode.GetInt("christmas_view_state", 0);
            FractionViewState = descrNode.GetInt("fraction_view_state", 0);
            BoardNameTerm = descrNode.GetString("board_name_term", string.Empty);
            NameTerm = descrNode.GetString("name_term", string.Empty);
            DescriptionTerm = descrNode.GetString("description_term", string.Empty);
            SelfSelectionSound = descrNode.GetString("self_selection_sound", string.Empty);
        }
    }
}
