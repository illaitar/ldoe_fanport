// PORTED_CLASS: UnityEngine.UI.Extensions.AccordionElement
using UnityEngine.UI.Extensions.Tweens;

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(RectTransform), typeof(LayoutElement))]
    [AddComponentMenu("UI/Extensions/Accordion/Accordion Element")]
    public class AccordionElement : Toggle
    {
        [SerializeField]
        private float m_MinHeight = 18f;

        private Accordion m_Accordion;

        private RectTransform m_RectTransform;

        private LayoutElement m_LayoutElement;

        private readonly TweenRunner<FloatTween> m_FloatTweenRunner;

        // PORTED_RVA: 0x9552428
        protected AccordionElement()
        {
            if (m_FloatTweenRunner == null)
            {
                m_FloatTweenRunner = new TweenRunner<FloatTween>();
            }
            m_FloatTweenRunner.Init(this);
        }

        // PORTED_RVA: 0x95524dc
        protected override void Awake()
        {
            base.Awake();
            transition = Transition.None;
            toggleTransition = ToggleTransition.None;
            m_Accordion = gameObject.GetComponentInParent<Accordion>();
            m_RectTransform = transform as RectTransform;
            m_LayoutElement = gameObject.GetComponent<LayoutElement>();
            onValueChanged.AddListener(OnValueChanged);
        }

        // PORTED_RVA: 0x9552678
        public void OnValueChanged(bool state)
        {
            if (m_LayoutElement == null)
            {
                return;
            }
            Accordion.Transition transition = (m_Accordion != null) ? m_Accordion.transition : Accordion.Transition.Instant;
            if (transition == Accordion.Transition.Instant)
            {
                if (state)
                {
                    m_LayoutElement.preferredHeight = -1f;
                }
                else
                {
                    m_LayoutElement.preferredHeight = m_MinHeight;
                }
            }
            else if (transition == Accordion.Transition.Tween)
            {
                if (state)
                {
                    StartTween(m_MinHeight, GetExpandedHeight());
                }
                else
                {
                    StartTween(m_RectTransform.rect.height, m_MinHeight);
                }
            }
        }

        // PORTED_RVA: 0x95527e8
        protected float GetExpandedHeight()
        {
            if (m_LayoutElement == null)
            {
                return m_MinHeight;
            }
            float preferredHeight = m_LayoutElement.preferredHeight;
            m_LayoutElement.preferredHeight = -1f;
            float preferredHeight2 = LayoutUtility.GetPreferredHeight(m_RectTransform);
            m_LayoutElement.preferredHeight = preferredHeight;
            return preferredHeight2;
        }

        // PORTED_RVA: 0x95528cc
        protected void StartTween(float startFloat, float targetFloat)
        {
            float duration = (m_Accordion != null) ? m_Accordion.transitionDuration : 0.3f;
            FloatTween info = new FloatTween
            {
                duration = duration,
                startFloat = startFloat,
                targetFloat = targetFloat
            };
            info.AddOnChangedCallback(SetHeight);
            info.ignoreTimeScale = true;
            m_FloatTweenRunner.StartTween(info);
        }

        // PORTED_RVA: 0x9552a10
        protected void SetHeight(float height)
        {
            if (!(m_LayoutElement == null))
            {
                m_LayoutElement.preferredHeight = height;
            }
        }
    }
}
