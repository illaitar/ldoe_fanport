// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.PetsDialogViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Pets
{
    public class PetsDialogViewDescription : Description
    {
        // PORTED_RVA: 0x4ee97cc, 0x4ee97d4
        public string PetsWalkAroundInventory { get; private set; }

        // PORTED_RVA: 0x4ee97dc, 0x4ee97e4
        public string PetsWithYouInventory { get; private set; }

        // PORTED_RVA: 0x4ee97ec, 0x4ee97f4
        public string DismissCaption { get; private set; }

        // PORTED_RVA: 0x4ee97fc, 0x4ee9804
        public string DismissDescription { get; private set; }

        // PORTED_RVA: 0x4ee980c, 0x4ee9814
        public string DismissConfirm { get; private set; }

        // PORTED_RVA: 0x4ee981c, 0x4ee9824
        public string RankLabel { get; private set; }

        // PORTED_RVA: 0x4ee982c, 0x4ee9834
        public string FoodExpiredMessage { get; private set; }

        // PORTED_RVA: 0x4ee983c, 0x4ee9844
        public string FoodRequirementId { get; private set; }

        // PORTED_RVA: 0x4ee984c, 0x4ee9854
        public List<string> NewPetsTransferActions { get; private set; }

        // PORTED_RVA: 0x4ee985c, 0x4ee9864
        public string AdultPetDialogCaption { get; private set; }

        // PORTED_RVA: 0x4ee986c
        public IList<PetsSortRuleDescription> PetsSortRules { get; }

        // PORTED_RVA: 0x4ee9874
        public bool IsInversedPetsSortByDefault { get; }

        // PORTED_RVA: 0x4ee617c
        public PetsDialogViewDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            PetsWalkAroundInventory = descrNode.GetString("pets_walk_around_inventory", string.Empty);
            PetsWithYouInventory = descrNode.GetString("pets_with_you_inventory", string.Empty);
            DismissCaption = descrNode.GetString("dismiss_caption", string.Empty);
            DismissDescription = descrNode.GetString("dismiss_description", string.Empty);
            DismissConfirm = descrNode.GetString("dismiss_confirm", string.Empty);
            RankLabel = descrNode.GetString("rank_label", string.Empty);
            FoodExpiredMessage = descrNode.GetString("food_expired_message", string.Empty);
            FoodRequirementId = descrNode.GetString("food_requirement_id", string.Empty);
            NewPetsTransferActions = descrNode.GetStringList("new_pets_transfer_actions");
            AdultPetDialogCaption = descrNode.GetString("adult_pet_dialog_caption", string.Empty);
            PetsSortRules = CreateDescriptionList(descrNode.GetNodeList("pets_sort_rules"), node => new PetsSortRuleDescription(node));
            IsInversedPetsSortByDefault = descrNode.GetBool("is_inversed_pets_sort_by_default", false);
        }
    }
}
