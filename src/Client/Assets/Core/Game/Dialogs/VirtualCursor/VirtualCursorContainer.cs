// PORTED_CLASS: Assets.Core.Game.Dialogs.VirtualCursor.VirtualCursorContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;

namespace Assets.Core.Game.Dialogs.VirtualCursor
{
    public class VirtualCursorContainer : MonoBehaviour
    {
        public GameObject CursorImage;
        public RectTransform Transform;
        public Camera SceneCamera;

        // PORTED_RVA: 0x4dc7550
        public VirtualCursorContainer()
        {
        }
    }
}
