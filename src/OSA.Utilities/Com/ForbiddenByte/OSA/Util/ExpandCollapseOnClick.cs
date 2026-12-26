// PORTED_CLASS: Com.ForbiddenByte.OSA.Util.ExpandCollapseOnClick
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.Util
{
    public class ExpandCollapseOnClick : global::UnityEngine.MonoBehaviour
    {
        public enum NonExpandedSizeSource
        {
            WAIT_FOR_EXTERNAL = 0,
            SELF_HEIGHT = 1,
            SELF_WIDTH = 2,
            PREDEFINED = 3,
        }

        public interface ISizeChangesHandler
        {
            bool HandleSizeChangeRequest(global::UnityEngine.RectTransform rt, float newSize);
            void OnExpandedStateChanged(global::UnityEngine.RectTransform rt, bool expanded);
        }

        [global::System.Serializable]
        public class UnityFloatEvent : global::UnityEngine.Events.UnityEvent<float>
        {
            // PORTED_RVA: 0x903af00
            public UnityFloatEvent()
            {
            }
        }

        [global::UnityEngine.TooltipAttribute("will be taken from this object, if not specified")]
        public global::UnityEngine.UI.Button button;
        public float expandFactor = 2f;
        public float animDuration = 0.2f;
        public global::Com.ForbiddenByte.OSA.Util.ExpandCollapseOnClick.NonExpandedSizeSource nonExpandedSizeSource;
        [global::UnityEngine.TooltipAttribute("Used in conjunction with NonExpandedSizeSource.PREDEFINED")]
        public float nonExpandedSizePredefined;
        public bool useUnscaledTime = true;
        [global::UnityEngine.HideInInspector]
        public float nonExpandedSize = -1f;
        [global::UnityEngine.HideInInspector]
        public bool expanded;
        [global::UnityEngine.TooltipAttribute("Returns a value between 0 and 1, 1 meaning end of the progress")]
        public global::Com.ForbiddenByte.OSA.Util.ExpandCollapseOnClick.UnityFloatEvent onExpandAmountChanged;
        [global::UnityEngine.TooltipAttribute("Returns a value between nonExpandedSize and nonExpandedSize * expandFactor")]
        public global::Com.ForbiddenByte.OSA.Util.ExpandCollapseOnClick.UnityFloatEvent onExpandSizeChanged;
        private float startSize;
        private float endSize;
        private float animStart;
        private bool animating;
        private global::UnityEngine.RectTransform rectTransform;
        public global::Com.ForbiddenByte.OSA.Util.ExpandCollapseOnClick.ISizeChangesHandler sizeChangesHandler;

        // PORTED_RVA: 0x903a9cc
        public global::Com.ForbiddenByte.OSA.Util.ExpandCollapseOnClick.UnityFloatEvent onExpandAmounChanged
        {
            get => onExpandAmountChanged;
        }

        // PORTED_RVA: 0x903a9d4
        private float Time
        {
            get => useUnscaledTime ? global::UnityEngine.Time.unscaledTime : global::UnityEngine.Time.time;
        }

        // PORTED_RVA: 0x903a9ec
        private void Awake()
        {
            rectTransform = transform as global::UnityEngine.RectTransform;
            if (button == null)
                button = GetComponent<global::UnityEngine.UI.Button>();
            if (button)
                button.onClick.AddListener(OnClicked);
        }

        // PORTED_RVA: 0x903ab88
        private void Start()
        {
            switch (nonExpandedSizeSource)
            {
                case global::Com.ForbiddenByte.OSA.Util.ExpandCollapseOnClick.NonExpandedSizeSource.SELF_HEIGHT:
                    nonExpandedSize = rectTransform.rect.height;
                    break;
                case global::Com.ForbiddenByte.OSA.Util.ExpandCollapseOnClick.NonExpandedSizeSource.SELF_WIDTH:
                    nonExpandedSize = rectTransform.rect.width;
                    break;
                case global::Com.ForbiddenByte.OSA.Util.ExpandCollapseOnClick.NonExpandedSizeSource.PREDEFINED:
                    nonExpandedSize = nonExpandedSizePredefined;
                    break;
            }
        }

        // PORTED_RVA: 0x903ac3c
        public void OnClicked()
        {
            if (animating)
                return;

            if (nonExpandedSize < 0f)
                return;

            animating = true;
            animStart = Time;
            if (expanded)
            {
                startSize = nonExpandedSize * expandFactor;
                endSize = nonExpandedSize;
            }
            else
            {
                startSize = nonExpandedSize;
                endSize = nonExpandedSize * expandFactor;
            }
        }

        // PORTED_RVA: 0x903acb4
        private void Update()
        {
            if (!animating)
                return;

            float t01 = (Time - animStart) / animDuration;
            if (t01 >= 1f)
            {
                t01 = 1f;
                animating = false;
            }
            else
            {
                t01 = global::UnityEngine.Mathf.Sqrt(t01);
            }

            float size = global::UnityEngine.Mathf.Lerp(startSize, endSize, t01);
            if (sizeChangesHandler == null)
            {
                if (t01 == 0f)
                    expanded = !expanded;
            }
            else
            {
                if (!sizeChangesHandler.HandleSizeChangeRequest(rectTransform, size))
                    animating = false;

                if (!animating)
                {
                    expanded = !expanded;
                    sizeChangesHandler.OnExpandedStateChanged(rectTransform, expanded);
                }
            }

            if (onExpandAmountChanged != null)
                onExpandAmountChanged.Invoke(t01);
            if (onExpandSizeChanged != null)
                onExpandSizeChanged.Invoke(size);
        }

        // PORTED_RVA: 0x903aedc
        public ExpandCollapseOnClick()
        {
        }
    }
}
