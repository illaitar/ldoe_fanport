// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.Breeding.PetsBreedingDialogDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Pets.Breeding
{
    public class PetsBreedingDialogDescription : Description
    {
        // PORTED_RVA: 0x4efd2d0
        public string ShowDropChancesInfoStateId { get; }

        // PORTED_RVA: 0x4efd2d8
        public string DogBreedingCellPrefab { get; }

        // PORTED_RVA: 0x4efad94
        public PetsBreedingDialogDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            ShowDropChancesInfoStateId = descrNode.GetString("show_drop_chances_info_state_id", "gacha_rewards_probability_state");
            DogBreedingCellPrefab = descrNode.GetString("dog_breeding_cell_prefab", "prefab_DogBreedingCell");
        }
    }
}
