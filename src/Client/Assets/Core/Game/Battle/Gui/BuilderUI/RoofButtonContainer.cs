// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.RoofButtonContainer
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.BuilderUI
{
    public class RoofButtonContainer : MonoBehaviour
    {
        [Space]
        public GameObject RootGo;
        public RectTransform RootTransform;

        [Space]
        public Image StateIcon;
        public Sprite VisibleSprite;
        public Sprite InvisibleSprite;

        // PORTED_RVA: 0x4caa490
        public RoofButtonContainer()
        {
        }
    }
}
