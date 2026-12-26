// PORTED_CLASS: Assets.Core.Game.Dialogs.NewBlueprints.NewBlueprintsView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Dialogs;
using Extensions;

namespace Assets.Core.Game.Dialogs.NewBlueprints
{
    public class NewBlueprintsView
    {
        // PORTED_RVA: 0x4faec9c
        public string Name { get; }

        // PORTED_RVA: 0x4faeca4
        public string PreviousShownLevelResourceId { get; }

        // PORTED_RVA: 0x4faecac
        public string LastPointsText { get; }

        // PORTED_RVA: 0x4faecb4
        public string GoToResearchesButtonTitle { get; }

        // PORTED_RVA: 0x4faecbc
        public string MoreRecipesText { get; }

        // PORTED_RVA: 0x4faecc4
        public string ResearchResourceId { get; }

        // PORTED_RVA: 0x4fadb8c
        public NewBlueprintsView(DialogDescription dialogDescription)
        {
            Name = dialogDescription.Name;
            PreviousShownLevelResourceId = dialogDescription.Params.GetString("previous_shown_level_resource_id", string.Empty);
            LastPointsText = dialogDescription.Params.GetString("last_points_text", string.Empty);
            GoToResearchesButtonTitle = dialogDescription.Params.GetString("got_to_researches_text", string.Empty);
            MoreRecipesText = dialogDescription.Params.GetString("more_recipes_text", string.Empty);
            ResearchResourceId = dialogDescription.Params.GetString("research_resource_id", string.Empty);
        }
    }
}
