// PORTED_CLASS: Assets.Core.Game.Dialogs.Generator.Containers.GeneratorDialogButtonContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Generator.Containers
{
    public class GeneratorDialogButtonContainer : MonoBehaviour
    {
        public Button Button;
        public GameObject ButtonObject;
        public Image Image;
        public Sprite DisableImage;
        public Sprite EnableImage;
        public CustomText Text;
        public Color EnableColor;
        public Color DisableColor;
        public Animator Animator;

        // PORTED_RVA: 0x51776c4
        public GeneratorDialogButtonContainer()
        {
        }
    }
}
