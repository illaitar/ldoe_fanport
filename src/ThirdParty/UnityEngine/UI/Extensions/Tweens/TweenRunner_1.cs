// PORTED_CLASS: UnityEngine.UI.Extensions.Tweens.TweenRunner`1
using System.Collections;

namespace UnityEngine.UI.Extensions.Tweens
{
    internal class TweenRunner<T> where T : struct, ITweenValue
    {
        protected MonoBehaviour m_CoroutineContainer;
        protected IEnumerator m_Tween;

        // PORTED_RVA: 0x7c8ee70
        // PORTED_RVA: 0x838d42c
        // PORTED_RVA: 0x838d454
        // PORTED_RVA: 0x838d458
        // PORTED_RVA: 0x838d574
        // PORTED_RVA: 0x838d57c
        // PORTED_RVA: 0x838d5b0
        private static IEnumerator Start(T tweenInfo)
        {
            if (!tweenInfo.ValidTarget())
            {
                yield break;
            }
            float elapsedTime = 0f;
            while (elapsedTime < tweenInfo.duration)
            {
                elapsedTime += tweenInfo.ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime;
                float percentage = Mathf.Clamp01(elapsedTime / tweenInfo.duration);
                tweenInfo.TweenValue(percentage);
                yield return null;
            }
            tweenInfo.TweenValue(1f);
            tweenInfo.Finished();
        }

        // PORTED_RVA: 0x7c8ef18
        public void Init(MonoBehaviour coroutineContainer)
        {
            m_CoroutineContainer = coroutineContainer;
        }

        // PORTED_RVA: 0x7c8ef20
        public void StartTween(T info)
        {
            if (m_CoroutineContainer == null)
            {
                Debug.LogWarning("Coroutine container not configured... did you forget to call Init?");
                return;
            }
            if (m_Tween != null)
            {
                m_CoroutineContainer.StopCoroutine(m_Tween);
                m_Tween = null;
            }
            if (!m_CoroutineContainer.gameObject.activeInHierarchy)
            {
                info.TweenValue(1f);
                return;
            }
            m_Tween = Start(info);
            m_CoroutineContainer.StartCoroutine(m_Tween);
        }

        // PORTED_RVA: 0x7c8f0a8
        public TweenRunner()
        {
        }
    }
}
