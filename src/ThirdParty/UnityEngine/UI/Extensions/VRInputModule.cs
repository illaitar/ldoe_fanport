// PORTED_CLASS: UnityEngine.UI.Extensions.VRInputModule
using UnityEngine.EventSystems;

namespace UnityEngine.UI.Extensions
{
    [AddComponentMenu("Event/VR Input Module")]
    public class VRInputModule : BaseInputModule
    {
        public static GameObject targetObject;
        private static VRInputModule _singleton;
#pragma warning disable 0169
        private int counter;
#pragma warning restore 0169
        private static bool mouseClicked;
        public static Vector3 cursorPosition;

        // PORTED_RVA: 0x95816cc
        protected override void Awake()
        {
            _singleton = this;
        }

        // PORTED_RVA: 0x958171c
        public override void Process()
        {
            if (targetObject == null)
            {
                mouseClicked = false;
            }
        }

        // PORTED_RVA: 0x958112c
        public static void PointerSubmit(GameObject obj)
        {
            targetObject = obj;
            mouseClicked = true;
            if (mouseClicked)
            {
                BaseEventData baseEventData = new BaseEventData(_singleton.eventSystem);
                baseEventData.selectedObject = targetObject;
                ExecuteEvents.Execute(targetObject, baseEventData, ExecuteEvents.submitHandler);
                MonoBehaviour.print("clicked " + targetObject.name);
                mouseClicked = false;
            }
        }

        // PORTED_RVA: 0x9581518
        public static void PointerExit(GameObject obj)
        {
            MonoBehaviour.print("PointerExit " + obj.name);
            PointerEventData eventData = new PointerEventData(_singleton.eventSystem);
            ExecuteEvents.Execute(obj, eventData, ExecuteEvents.pointerExitHandler);
            ExecuteEvents.Execute(obj, eventData, ExecuteEvents.deselectHandler);
        }

        // PORTED_RVA: 0x958131c
        public static void PointerEnter(GameObject obj)
        {
            MonoBehaviour.print("PointerEnter " + obj.name);
            PointerEventData pointerEventData = new PointerEventData(_singleton.eventSystem);
            pointerEventData.pointerEnter = obj;
            RaycastResult pointerCurrentRaycast = new RaycastResult
            {
                worldPosition = cursorPosition
            };
            pointerEventData.pointerCurrentRaycast = pointerCurrentRaycast;
            ExecuteEvents.Execute(obj, pointerEventData, ExecuteEvents.pointerEnterHandler);
        }

        // PORTED_RVA: 0x95817a8
        public VRInputModule()
        {
        }
    }
}
