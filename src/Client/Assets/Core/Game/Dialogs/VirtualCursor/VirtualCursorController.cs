// PORTED_CLASS: Assets.Core.Game.Dialogs.VirtualCursor.VirtualCursorController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using UnityEngine;

namespace Assets.Core.Game.Dialogs.VirtualCursor
{
    public class VirtualCursorController : MonoBehaviour
    {
        public VirtualCursorContainer Container;

        // PORTED_RVA: 0x4dc7558
        private void Awake()
        {
            if (Container != null && Container.CursorImage != null)
            {
                Container.CursorImage.SetActive(false);
            }

            gameObject.SetActive(false);
        }

        // PORTED_RVA: 0x4dc761c
        public VirtualCursorController()
        {
        }
    }
}
