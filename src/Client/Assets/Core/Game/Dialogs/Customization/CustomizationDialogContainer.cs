// PORTED_CLASS: Assets.Core.Game.Dialogs.Customization.CustomizationDialogContainer
using Assets.Core.Game.Battle.Character;
using Assets.Core.UI.Common.RawImageModel;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Customization
{
    public class CustomizationDialogContainer : MonoBehaviour
    {
        [Space]
        public Canvas Canvas;
        public GameObject Root;
        public Transform CharacterRoot;
        public RawImageModelContainer CharacterRenderer;

        [Space]
        public Button MaleGenderButton;
        public Image MaleGenderSelectionImage;
        public Button FemaleGenderButton;
        public Image FemaleGenderSelectionImage;

        [Space]
        public CustomizationStatController SkinColor;
        public CustomizationStatController HairColor;
        public CustomizationStatController HairStyle;
        public CustomizationStatController BeardStyle;

        [Space]
        public GameObject CancelButtonGo;

        [Space]
        public Button CancelButton;
        public Button ConfirmButton;

        [Space]
        public Button RemameButton;
        public CustomText NameLabel;

        [Space]
        public CharacterGenerationController CharacterGeneration;

        // PORTED_RVA: 0x520f8d4
        public CustomizationDialogContainer()
        {
        }
    }
}
