// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.TransportAxisContainer
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    public class TransportAxisContainer : MonoBehaviour
    {
        public GameObject GameObject;
        public RectTransform Transform;
        public Vector2 Axes;
        public RectTransform ReactionZone;

        [Space]
        public Canvas TargetCanvas;
        public Camera UICamera;

        [Space]
        public string PositiveInput;
        public string NegativeInput;

        // PORTED_RVA: 0x4ceac7c
        public TransportAxisContainer()
        {
        }
    }
}
