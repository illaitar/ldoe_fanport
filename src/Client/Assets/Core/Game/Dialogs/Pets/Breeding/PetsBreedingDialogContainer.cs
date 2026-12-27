// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.Breeding.PetsBreedingDialogContainer
using Assets.Core.Game.Battle.Gui.InventoryUI;
using Assets.Core.Game.UI.State;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Pets.Breeding
{
    public class PetsBreedingDialogContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;

        [Space]
        public Button CloseButton;
        public ButtonContainer BreedingButton;

        [Space]
        public PetsBreedingGenderListController MaleList;
        public PetsBreedingGenderListController FemaleList;

        [Space]
        public PetsBreedingPreviewController MalePreview;
        public PetsBreedingPreviewController FemalePreview;

        // PORTED_RVA: 0x4efd2a8, 0x4efd2b0
        [field: SerializeField]
        public StateElementBase DropChanceState { get; private set; }

        // PORTED_RVA: 0x4efd2b8, 0x4efd2c0
        [field: SerializeField]
        public Button DropChanceInfoButton { get; private set; }

        // PORTED_RVA: 0x4efd2c8
        public PetsBreedingDialogContainer()
        {
        }
    }
}
