// PORTED_CLASS: UnityEngine.EventSystems.GamePadInputModule
namespace UnityEngine.EventSystems
{
    [AddComponentMenu("Event/Extensions/GamePad Input Module")]
    public class GamePadInputModule : BaseInputModule
    {
        private float m_PrevActionTime;
        private Vector2 m_LastMoveVector;
        private int m_ConsecutiveMoveCount;
        [SerializeField]
        private string m_HorizontalAxis = "Horizontal";
        [SerializeField]
        private string m_VerticalAxis = "Vertical";
        [SerializeField]
        private string m_SubmitButton = "Submit";
        [SerializeField]
        private string m_CancelButton = "Cancel";
        [SerializeField]
        private float m_InputActionsPerSecond = 10f;
        [SerializeField]
        private float m_RepeatDelay = 0.1f;

        // PORTED_RVA: 0x954fc38
        // PORTED_RVA: 0x954fc40
        public float inputActionsPerSecond
        {
            get
            {
                return m_InputActionsPerSecond;
            }
            set
            {
                m_InputActionsPerSecond = value;
            }
        }

        // PORTED_RVA: 0x954fc48
        // PORTED_RVA: 0x954fc50
        public float repeatDelay
        {
            get
            {
                return m_RepeatDelay;
            }
            set
            {
                m_RepeatDelay = value;
            }
        }

        // PORTED_RVA: 0x954fc58
        // PORTED_RVA: 0x954fc60
        public string horizontalAxis
        {
            get
            {
                return m_HorizontalAxis;
            }
            set
            {
                m_HorizontalAxis = value;
            }
        }

        // PORTED_RVA: 0x954fc68
        // PORTED_RVA: 0x954fc70
        public string verticalAxis
        {
            get
            {
                return m_VerticalAxis;
            }
            set
            {
                m_VerticalAxis = value;
            }
        }

        // PORTED_RVA: 0x954fc78
        // PORTED_RVA: 0x954fc80
        public string submitButton
        {
            get
            {
                return m_SubmitButton;
            }
            set
            {
                m_SubmitButton = value;
            }
        }

        // PORTED_RVA: 0x954fc88
        // PORTED_RVA: 0x954fc90
        public string cancelButton
        {
            get
            {
                return m_CancelButton;
            }
            set
            {
                m_CancelButton = value;
            }
        }

        // PORTED_RVA: 0x954fb58
        protected GamePadInputModule()
        {
        }

        // PORTED_RVA: 0x954fc98
        public override bool ShouldActivateModule()
        {
            if (!base.ShouldActivateModule())
            {
                return false;
            }
            bool activate = false;
            activate |= Input.GetButtonDown(m_SubmitButton);
            activate |= Input.GetButtonDown(m_CancelButton);
            activate |= !Mathf.Approximately(Input.GetAxisRaw(m_HorizontalAxis), 0f);
            activate |= !Mathf.Approximately(Input.GetAxisRaw(m_VerticalAxis), 0f);
            return true;
        }

        // PORTED_RVA: 0x954fd30
        public override void ActivateModule()
        {
            StandaloneInputModule module = GetComponent<StandaloneInputModule>();
            if ((bool)module && module.enabled)
            {
                Debug.LogError("StandAloneInputSystem should not be used with the GamePadInputModule, please remove it from the Event System in this scene or disable it when this module is in use");
            }
            base.ActivateModule();
            GameObject toSelect = eventSystem.currentSelectedGameObject;
            if (toSelect == null)
            {
                toSelect = eventSystem.firstSelectedGameObject;
            }
            eventSystem.SetSelectedGameObject(toSelect, GetBaseEventData());
        }

        // PORTED_RVA: 0x954fe8c
        public override void DeactivateModule()
        {
        }

        // PORTED_RVA: 0x954fe94
        public override void Process()
        {
            bool usedEvent = SendUpdateEventToSelectedObject();
            if (eventSystem.sendNavigationEvents)
            {
                if (!usedEvent)
                {
                    usedEvent |= SendMoveEventToSelectedObject();
                }
                if (!usedEvent)
                {
                    SendSubmitEventToSelectedObject();
                }
            }
        }

        // PORTED_RVA: 0x95502cc
        protected bool SendSubmitEventToSelectedObject()
        {
            if (eventSystem.currentSelectedGameObject == null)
            {
                return false;
            }
            BaseEventData data = GetBaseEventData();
            if (Input.GetButtonDown(m_SubmitButton))
            {
                ExecuteEvents.Execute(eventSystem.currentSelectedGameObject, data, ExecuteEvents.submitHandler);
            }
            if (Input.GetButtonDown(m_CancelButton))
            {
                ExecuteEvents.Execute(eventSystem.currentSelectedGameObject, data, ExecuteEvents.cancelHandler);
            }
            return data.used;
        }

        // PORTED_RVA: 0x95504bc
        private Vector2 GetRawMoveVector()
        {
            Vector2 move = Vector2.zero;
            move.x = Input.GetAxisRaw(m_HorizontalAxis);
            move.y = Input.GetAxisRaw(m_VerticalAxis);
            if (Input.GetButtonDown(m_HorizontalAxis))
            {
                if (move.x < 0f)
                {
                    move.x = -1f;
                }
                if (move.x > 0f)
                {
                    move.x = 1f;
                }
            }
            if (Input.GetButtonDown(m_VerticalAxis))
            {
                if (move.y < 0f)
                {
                    move.y = -1f;
                }
                if (move.y > 0f)
                {
                    move.y = 1f;
                }
            }
            return move;
        }

        // PORTED_RVA: 0x9550028
        protected bool SendMoveEventToSelectedObject()
        {
            float time = Time.unscaledTime;
            Vector2 movement = GetRawMoveVector();
            if (Mathf.Approximately(movement.x, 0f) && Mathf.Approximately(movement.y, 0f))
            {
                m_ConsecutiveMoveCount = 0;
                return false;
            }
            bool allow = Input.GetButtonDown(m_HorizontalAxis) || Input.GetButtonDown(m_VerticalAxis);
            bool similarDir = Vector2.Dot(movement, m_LastMoveVector) > 0f;
            if (!allow)
            {
                if (similarDir && m_ConsecutiveMoveCount == 1)
                {
                    allow = time > m_PrevActionTime + m_RepeatDelay;
                }
                else
                {
                    allow = time > m_PrevActionTime + 1f / m_InputActionsPerSecond;
                }
            }
            if (!allow)
            {
                return false;
            }
            AxisEventData axisEventData = GetAxisEventData(movement.x, movement.y, 0.6f);
            ExecuteEvents.Execute(eventSystem.currentSelectedGameObject, axisEventData, ExecuteEvents.moveHandler);
            if (!similarDir)
            {
                m_ConsecutiveMoveCount = 0;
            }
            m_ConsecutiveMoveCount++;
            m_PrevActionTime = time;
            m_LastMoveVector = movement;
            return axisEventData.used;
        }

        // PORTED_RVA: 0x954fee0
        protected bool SendUpdateEventToSelectedObject()
        {
            if (eventSystem.currentSelectedGameObject == null)
            {
                return false;
            }
            BaseEventData data = GetBaseEventData();
            ExecuteEvents.Execute(eventSystem.currentSelectedGameObject, data, ExecuteEvents.updateSelectedHandler);
            return data.used;
        }
    }
}
