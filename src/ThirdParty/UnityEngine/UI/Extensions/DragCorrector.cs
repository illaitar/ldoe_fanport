// PORTED_CLASS: UnityEngine.UI.Extensions.DragCorrector
using UnityEngine.EventSystems;

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(EventSystem))]
    [AddComponentMenu("UI/Extensions/DragCorrector")]
    public class DragCorrector : MonoBehaviour
    {
        public int baseTH = 6;

        public int basePPI = 210;

        public int dragTH;

        // PORTED_RVA: 0x957959c
        private void Start()
        {
            dragTH = baseTH * (int)Screen.dpi / basePPI;
            EventSystem component = GetComponent<EventSystem>();
            if ((bool)component)
            {
                component.pixelDragThreshold = dragTH;
            }
        }

        // PORTED_RVA: 0x9579670
        public DragCorrector()
        {
        }
    }
}
