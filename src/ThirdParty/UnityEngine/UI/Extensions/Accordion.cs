// PORTED_CLASS: UnityEngine.UI.Extensions.Accordion

namespace UnityEngine.UI.Extensions
{
    [RequireComponent(typeof(VerticalLayoutGroup), typeof(ContentSizeFitter), typeof(ToggleGroup))]
    [AddComponentMenu("UI/Extensions/Accordion/Accordion Group")]
    public class Accordion : MonoBehaviour
    {
        public enum Transition
        {
            Instant = 0,
            Tween = 1
        }

        [SerializeField]
        private Transition m_Transition;

        [SerializeField]
        private float m_TransitionDuration = 0.3f;

        public Transition transition
        {
            // PORTED_RVA: 0x95523f4
            get => m_Transition;
            // PORTED_RVA: 0x95523fc
            set => m_Transition = value;
        }

        public float transitionDuration
        {
            // PORTED_RVA: 0x9552404
            get => m_TransitionDuration;
            // PORTED_RVA: 0x955240c
            set => m_TransitionDuration = value;
        }

        // PORTED_RVA: 0x9552414
        public Accordion()
        {
        }
    }
}
