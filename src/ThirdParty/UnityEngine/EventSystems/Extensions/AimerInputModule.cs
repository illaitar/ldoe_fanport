// PORTED_CLASS: UnityEngine.EventSystems.Extensions.AimerInputModule
namespace UnityEngine.EventSystems.Extensions
{
    [RequireComponent(typeof(EventSystem))]
    [AddComponentMenu("Event/Extensions/Aimer Input Module")]
    public class AimerInputModule : PointerInputModule
    {
        public string activateAxis = "Submit";
        public Vector2 aimerOffset = new Vector2(0f, 0f);
        public static GameObject objectUnderAimer;

        // PORTED_RVA: 0x9550574
        protected AimerInputModule()
        {
        }

        // PORTED_RVA: 0x95505d0
        public override void ActivateModule()
        {
            StandaloneInputModule module = GetComponent<StandaloneInputModule>();
            if (module != null && module.enabled)
            {
                Debug.LogError("Aimer Input Module is incompatible with the StandAloneInputSystem, please remove it from the Event System in this scene or disable it when this module is in use");
            }
        }

        // PORTED_RVA: 0x95506cc
        public override void Process()
        {
            bool pressed = Input.GetButtonDown(activateAxis);
            bool released = Input.GetButtonUp(activateAxis);
            PointerEventData pointer = GetAimerPointerEventData();
            ProcessInteraction(pointer, pressed, released);
            if (!released)
            {
                ProcessMove(pointer);
            }
            else
            {
                RemovePointerData(pointer);
            }
        }

        // PORTED_RVA: 0x9550e58
        protected virtual PointerEventData GetAimerPointerEventData()
        {
            GetPointerData(-2, out PointerEventData data, true);
            data.Reset();
            data.position = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f) + aimerOffset;
            eventSystem.RaycastAll(data, m_RaycastResultCache);
            data.pointerCurrentRaycast = FindFirstRaycast(m_RaycastResultCache);
            m_RaycastResultCache.Clear();
            return data;
        }

        // PORTED_RVA: 0x955076c
        private void ProcessInteraction(PointerEventData pointer, bool pressed, bool released)
        {
            GameObject currentGo = pointer.pointerCurrentRaycast.gameObject;
            objectUnderAimer = ExecuteEvents.GetEventHandler<ISubmitHandler>(currentGo);
            if (pressed)
            {
                pointer.eligibleForClick = true;
                pointer.delta = Vector2.zero;
                pointer.pressPosition = pointer.position;
                pointer.pointerPressRaycast = pointer.pointerCurrentRaycast;
                GameObject newPressed = ExecuteEvents.ExecuteHierarchy(currentGo, pointer, ExecuteEvents.submitHandler);
                if (newPressed == null)
                {
                    newPressed = ExecuteEvents.ExecuteHierarchy(currentGo, pointer, ExecuteEvents.pointerDownHandler);
                    if (newPressed == null)
                    {
                        newPressed = ExecuteEvents.GetEventHandler<IPointerClickHandler>(currentGo);
                    }
                }
                else
                {
                    pointer.eligibleForClick = false;
                }
                if (newPressed != pointer.pointerPress)
                {
                    pointer.pointerPress = newPressed;
                    pointer.rawPointerPress = currentGo;
                    pointer.clickCount = 0;
                }
                pointer.pointerDrag = ExecuteEvents.GetEventHandler<IDragHandler>(currentGo);
                if (pointer.pointerDrag != null)
                {
                    ExecuteEvents.Execute(pointer.pointerDrag, pointer, ExecuteEvents.beginDragHandler);
                }
            }
            if (released)
            {
                ExecuteEvents.Execute(pointer.pointerPress, pointer, ExecuteEvents.pointerUpHandler);
                GameObject clickHandler = ExecuteEvents.GetEventHandler<IPointerClickHandler>(currentGo);
                if (pointer.pointerPress == clickHandler && pointer.eligibleForClick)
                {
                    float time = Time.unscaledTime;
                    if (time - pointer.clickTime < 0.3f)
                    {
                        pointer.clickCount++;
                    }
                    else
                    {
                        pointer.clickCount = 1;
                    }
                    pointer.clickTime = time;
                    ExecuteEvents.Execute(pointer.pointerPress, pointer, ExecuteEvents.pointerClickHandler);
                }
                else if (pointer.pointerDrag != null)
                {
                    ExecuteEvents.ExecuteHierarchy(currentGo, pointer, ExecuteEvents.dropHandler);
                }
                pointer.eligibleForClick = false;
                pointer.pointerPress = null;
                pointer.rawPointerPress = null;
                if (pointer.pointerDrag != null)
                {
                    ExecuteEvents.Execute(pointer.pointerDrag, pointer, ExecuteEvents.endDragHandler);
                }
                pointer.pointerDrag = null;
            }
        }

        // PORTED_RVA: 0x9550f88
        public override void DeactivateModule()
        {
            base.DeactivateModule();
            ClearSelection();
        }
    }
}
