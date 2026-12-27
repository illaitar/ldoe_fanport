// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.NewPuppy.ColorSelectorItemContainer
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Pets.NewPuppy
{
    public class ColorSelectorItemContainer : MonoBehaviour
    {
        public GameObject Selection;
        public CustomText Title;
        public Image Icon;
        public Button Button;
        public GameObject CheckBoxMark;
        public Animation ShowAnimation;
        public GameObject RarityMark;

        // PORTED_RVA: 0x4eed90c
        public ColorSelectorItemContainer()
        {
        }
    }
}
