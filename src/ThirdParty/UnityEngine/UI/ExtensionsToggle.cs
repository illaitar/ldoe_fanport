// PORTED_CLASS: UnityEngine.UI.ExtensionsToggle
using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
    [AddComponentMenu("UI/Extensions/Extensions Toggle", 31)]
    [RequireComponent(typeof(RectTransform))]
    public class ExtensionsToggle : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, ICanvasElement
    {
        public enum ToggleTransition
        {
            None = 0,
            Fade = 1,
        }

        [Serializable]
        public class ToggleEvent : UnityEvent<bool>
        {
            // PORTED_RVA: 0x95512b0
            public ToggleEvent()
            {
            }
        }

        public ToggleTransition toggleTransition = ToggleTransition.Fade;
        public Graphic graphic;
        [SerializeField]
        private ExtensionsToggleGroup m_Group;
        public ToggleEvent onValueChanged = new ToggleEvent();
        [Tooltip("Is the toggle currently on or off?")]
        [SerializeField]
        private bool m_IsOn;

        // PORTED_RVA: 0x9550fa8
        // PORTED_RVA: 0x9550fb0
        public ExtensionsToggleGroup group
        {
            get
            {
                return m_Group;
            }
            set
            {
                m_Group = value;
                SetToggleGroup(m_Group, true);
                PlayEffect(true);
            }
        }

        // PORTED_RVA: 0x9551828
        // PORTED_RVA: 0x9551830
        public bool isOn
        {
            get
            {
                return m_IsOn;
            }
            set
            {
                Set(value);
            }
        }

        // PORTED_RVA: 0x9551b2c
        Transform ICanvasElement.transform
        {
            get
            {
                return transform;
            }
        }

        // PORTED_RVA: 0x9551214
        protected ExtensionsToggle()
        {
        }

        // PORTED_RVA: 0x95512f8
        public virtual void Rebuild(CanvasUpdate executing)
        {
        }

        // PORTED_RVA: 0x95512fc
        public virtual void LayoutComplete()
        {
        }

        // PORTED_RVA: 0x9551300
        public virtual void GraphicUpdateComplete()
        {
        }

        // PORTED_RVA: 0x9551304
        protected override void OnEnable()
        {
            base.OnEnable();
            SetToggleGroup(m_Group, false);
            PlayEffect(true);
        }

        // PORTED_RVA: 0x9551334
        protected override void OnDisable()
        {
            SetToggleGroup(null, false);
            base.OnDisable();
        }

        // PORTED_RVA: 0x9551358
        protected override void OnDidApplyAnimationProperties()
        {
            if (graphic != null)
            {
                bool oldValue = !Mathf.Approximately(graphic.canvasRenderer.GetColor().a, 0f);
                if (m_IsOn != oldValue)
                {
                    m_IsOn = oldValue;
                    Set(!oldValue);
                }
            }
            base.OnDidApplyAnimationProperties();
        }

        // PORTED_RVA: 0x9550fe4
        private void SetToggleGroup(ExtensionsToggleGroup newGroup, bool setMemberValue)
        {
            ExtensionsToggleGroup oldGroup = m_Group;
            if (m_Group != null)
            {
                m_Group.UnregisterToggle(this);
            }
            if (setMemberValue)
            {
                m_Group = newGroup;
            }
            if (m_Group != null && IsActive())
            {
                m_Group.RegisterToggle(this);
            }
            if (newGroup != null && newGroup != oldGroup && isOn && IsActive())
            {
                m_Group.NotifyToggleOn(this);
            }
        }

        // PORTED_RVA: 0x9551480
        private void Set(bool value)
        {
            Set(value, true);
        }

        // PORTED_RVA: 0x9551838
        private void Set(bool value, bool sendCallback)
        {
            if (m_IsOn == value)
            {
                return;
            }
            m_IsOn = value;
            if (m_Group != null && IsActive())
            {
                if (m_IsOn || (!m_Group.AnyTogglesOn() && !m_Group.allowSwitchOff))
                {
                    m_IsOn = true;
                    m_Group.NotifyToggleOn(this);
                }
            }
            PlayEffect(toggleTransition == ToggleTransition.None);
            if (sendCallback)
            {
                onValueChanged.Invoke(m_IsOn);
            }
        }

        // PORTED_RVA: 0x9551150
        private void PlayEffect(bool instant)
        {
            if (!(graphic == null))
            {
                graphic.CrossFadeAlpha(m_IsOn ? 1f : 0f, instant ? 0f : 0.1f, true);
            }
        }

        // PORTED_RVA: 0x9551ab0
        protected override void Start()
        {
            PlayEffect(true);
        }

        // PORTED_RVA: 0x9551ab8
        private void InternalToggle()
        {
            if (IsActive() && IsInteractable())
            {
                isOn = !isOn;
            }
        }

        // PORTED_RVA: 0x9551b0c
        public virtual void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                InternalToggle();
            }
        }

        // PORTED_RVA: 0x9551b28
        public virtual void OnSubmit(BaseEventData eventData)
        {
            InternalToggle();
        }
    }
}
