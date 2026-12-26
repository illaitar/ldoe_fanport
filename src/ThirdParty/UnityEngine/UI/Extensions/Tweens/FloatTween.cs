// PORTED_CLASS: UnityEngine.UI.Extensions.Tweens.FloatTween
using UnityEngine.Events;

namespace UnityEngine.UI.Extensions.Tweens
{
    public struct FloatTween : ITweenValue
    {
        public class FloatTweenCallback : UnityEvent<float>
        {
            // PORTED_RVA: 0x9581924
            public FloatTweenCallback()
            {
            }
        }

        public class FloatFinishCallback : UnityEvent
        {
            // PORTED_RVA: 0x95819f0
            public FloatFinishCallback()
            {
            }
        }

        private float m_StartFloat;
        private float m_TargetFloat;
        private float m_Duration;
        private bool m_IgnoreTimeScale;
        private FloatTweenCallback m_Target;
        private FloatFinishCallback m_Finish;

        // PORTED_RVA: 0x95817b0
        // PORTED_RVA: 0x95817b8
        public float startFloat
        {
            get
            {
                return m_StartFloat;
            }
            set
            {
                m_StartFloat = value;
            }
        }

        // PORTED_RVA: 0x95817c0
        // PORTED_RVA: 0x95817c8
        public float targetFloat
        {
            get
            {
                return m_TargetFloat;
            }
            set
            {
                m_TargetFloat = value;
            }
        }

        // PORTED_RVA: 0x95817d0
        // PORTED_RVA: 0x95817d8
        public float duration
        {
            get
            {
                return m_Duration;
            }
            set
            {
                m_Duration = value;
            }
        }

        // PORTED_RVA: 0x95817e0
        // PORTED_RVA: 0x95817e8
        public bool ignoreTimeScale
        {
            get
            {
                return m_IgnoreTimeScale;
            }
            set
            {
                m_IgnoreTimeScale = value;
            }
        }

        // PORTED_RVA: 0x95817f0
        public void TweenValue(float floatPercentage)
        {
            if (ValidTarget())
            {
                float value = Mathf.Lerp(m_StartFloat, m_TargetFloat, floatPercentage);
                m_Target.Invoke(value);
            }
        }

        // PORTED_RVA: 0x9581890
        public void AddOnChangedCallback(UnityAction<float> callback)
        {
            if (m_Target == null)
            {
                m_Target = new FloatTweenCallback();
            }
            m_Target.AddListener(callback);
        }

        // PORTED_RVA: 0x958196c
        public void AddOnFinishCallback(UnityAction callback)
        {
            if (m_Finish == null)
            {
                m_Finish = new FloatFinishCallback();
            }
            m_Finish.AddListener(callback);
        }

        // PORTED_RVA: 0x95819f8
        public bool GetIgnoreTimescale()
        {
            return m_IgnoreTimeScale;
        }

        // PORTED_RVA: 0x9581a00
        public float GetDuration()
        {
            return m_Duration;
        }

        // PORTED_RVA: 0x9581880
        public bool ValidTarget()
        {
            return m_Target != null;
        }

        // PORTED_RVA: 0x9581a08
        public void Finished()
        {
            if (m_Finish != null)
            {
                m_Finish.Invoke();
            }
        }
    }
}
